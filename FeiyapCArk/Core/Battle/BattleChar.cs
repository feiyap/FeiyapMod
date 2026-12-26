using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Battle;

public class PassiveChar
{
    public BattleChar BChar { get; internal set; } = null!;
    public Stat PlusStat;
    public PerStat PlusPerStat;
    public bool OnePassive = true;
    public virtual void Init() { }
    public virtual void FixedUpdate() { }
}

public class EquipBase
{
    public EquipData Data { get; internal set; } = new();
    public BattleChar BChar { get; internal set; } = null!;
    public Stat PlusStat;
    public PerStat PlusPerStat;
    public virtual void Init() { }
}

public class RelicBase
{
    public RelicData Data { get; internal set; } = new();
    public BattleSystem? Battle { get; internal set; }
    public Stat TeamPlusStat;
    public virtual void Init() { }
}

public class EnemyAI
{
    public BattleEnemy BChar { get; internal set; } = null!;
    public BattleSystem Battle => BChar.Battle;

    public virtual void Init() { }

    public virtual Skill? SkillSelect(int actionCount)
    {
        if (BChar.SkillPool.Count == 0) return null;
        int idx = Battle.Rng.Next(BChar.SkillPool.Count);
        return BChar.SkillPool[idx].CloneSkill();
    }

    public virtual int SpeedChange(Skill skill, int actionCount, int originSpeed) => originSpeed;

    public virtual List<BattleChar> TargetSelect(Skill skill)
    {
        var aliveAllies = Battle.AllyTeam.AliveChars;
        var aliveEnemies = Battle.EnemyTeam.AliveChars;
        string t = skill.TargetType;

        if (t == "self") return new List<BattleChar> { BChar };
        if (t == "all_ally") return new List<BattleChar>(aliveEnemies);
        if (t == "all_enemy" || t == "all_onetarget") return new List<BattleChar>(aliveAllies);
        if (t == "all") return aliveAllies.Concat(aliveEnemies).ToList();

        if (aliveAllies.Count == 0) return new List<BattleChar>();

        // Taunt check (unless skill ignores taunt)
        if (!skill.EffectiveIgnoreTaunt)
        {
            var taunters = aliveAllies.Where(a => a.Buffs.Any(b => b is B_Taunt || b.BuffData.Key.Contains("Taunt", StringComparison.OrdinalIgnoreCase))).ToList();
            if (taunters.Count > 0)
                return new List<BattleChar> { taunters[Battle.Rng.Next(taunters.Count)] };
        }

        // Aggro-weighted random selection
        int totalWeight = 0;
        var weights = new List<int>(aliveAllies.Count);
        foreach (var a in aliveAllies)
        {
            int w = Math.Max(10, 100 + a.GetStat.AggroPer);
            weights.Add(w);
            totalWeight += w;
        }
        int roll = Battle.Rng.Next(totalWeight);
        int acc = 0;
        for (int i = 0; i < aliveAllies.Count; i++)
        {
            acc += weights[i];
            if (roll < acc) return new List<BattleChar> { aliveAllies[i] };
        }
        return new List<BattleChar> { aliveAllies[0] };
    }
}

public class BattleChar
{
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsAlly { get; protected set; }
    public bool IsDummy { get; set; }
    public bool IsDead { get; protected set; }

    public BattleSystem Battle { get; internal set; } = null!;
    public BattleTeam MyTeam { get; internal set; } = null!;

    public Stat OriginStat;
    public int PlusMaxHPBonus;

    private int _hp;
    public int HP
    {
        get => _hp;
        set
        {
            int prev = _hp;
            int max = MaxHP;
            int clamped = Math.Min(value, max);
            if (!IsAlly) clamped = Math.Max(0, clamped);
            _hp = clamped;

            if (_hp != prev && Battle != null)
            {
                bool healed = _hp > prev;
                foreach (var hook in Battle.IReturnAll<IP_HPChange>())
                    hook.HPChange(this, healed);
            }

            if (_hp <= 0 && !IsDead)
            {
                foreach (var hook in IReturn<IP_HPZero>())
                    hook.HPZero();

                if (_hp <= 0)
                {
                    if (IsAlly) AllyDeadCheck();
                    else Dead();
                }
            }
            else if (IsAlly && _hp > 0)
            {
                AllyDeadCheck();
            }
        }
    }

    private int _recovery;
    public int Recovery
    {
        get => _recovery;
        set => _recovery = Math.Clamp(value, 0, MaxHP);
    }

    public List<Buff> Buffs { get; } = new();
    public List<EquipBase> Equips { get; } = new();
    public PassiveChar? Passive { get; set; }
    public List<object> BattleValues { get; } = new();

    public int MaxHP
    {
        get
        {
            int raw = GetStat.MaxHP;
            int per = GetPerStat.MaxHP;
            if (per != 0) raw += (int)BattleMath.PerToNum(raw, per);
            return Math.Max(1, raw);
        }
    }

    public int BarrierHP => Buffs.Where(b => !b.DestroyBuff && b.BarrierHP > 0).Sum(b => b.BarrierHP);

    public Stat GetStat
    {
        get
        {
            Stat s = OriginStat;
            s.MaxHP += PlusMaxHPBonus;
            if (Passive != null) s += Passive.PlusStat;
            foreach (var eq in Equips) s += eq.PlusStat;
            if (Battle != null && IsAlly)
            {
                foreach (var r in Battle.Relics) s += r.TeamPlusStat;
            }
            foreach (var b in Buffs)
            {
                if (!b.DestroyBuff)
                    s += b.PlusStat * Math.Max(1, b.StackNum);
            }
            return s;
        }
    }

    public PerStat GetPerStat
    {
        get
        {
            PerStat p = default;
            if (Passive != null) p += Passive.PlusPerStat;
            foreach (var eq in Equips) p += eq.PlusPerStat;
            foreach (var b in Buffs)
            {
                if (!b.DestroyBuff)
                    p += b.PlusPerStat * Math.Max(1, b.StackNum);
            }
            return p;
        }
    }

    public T? GetBattleValue<T>() where T : class => BattleValues.OfType<T>().FirstOrDefault();

    public T GetOrCreateBattleValue<T>() where T : class, new()
    {
        var existing = GetBattleValue<T>();
        if (existing != null) return existing;
        var created = new T();
        BattleValues.Add(created);
        return created;
    }

    public bool BuffFind(string key, bool includeHidden = false) =>
        Buffs.Any(b => !b.DestroyBuff && (includeHidden || !b.IsHide) && b.BuffData.Key.Equals(key, StringComparison.OrdinalIgnoreCase));

    public Buff? BuffReturn(string key, bool includeHidden = true) =>
        Buffs.FirstOrDefault(b => !b.DestroyBuff && (includeHidden || !b.IsHide) && b.BuffData.Key.Equals(key, StringComparison.OrdinalIgnoreCase));

    public List<Buff> GetBuffs(GetBuffType type, bool onlyRemovable = false, bool includeHidden = false)
    {
        var result = new List<Buff>();
        foreach (var b in Buffs)
        {
            if (b.DestroyBuff) continue;
            if (!includeHidden && b.IsHide) continue;
            if (onlyRemovable && b.CantDisable) continue;

            bool match = type switch
            {
                GetBuffType.All => true,
                GetBuffType.Buff => !b.BuffData.Debuff,
                GetBuffType.AllDebuff => b.BuffData.Debuff,
                GetBuffType.CC => b.BuffData.Debuff && b.BuffData.BuffTag.Equals("CrowdControl", StringComparison.OrdinalIgnoreCase),
                GetBuffType.Debuff => b.BuffData.Debuff && b.BuffData.BuffTag.Equals("Debuff", StringComparison.OrdinalIgnoreCase),
                GetBuffType.DOT => b.BuffData.Debuff && b.BuffData.BuffTag.Equals("DOT", StringComparison.OrdinalIgnoreCase),
                _ => true
            };
            if (match) result.Add(b);
        }
        return result;
    }

    public Buff? BuffAdd(string key, BattleChar? useState, bool hide = false, int plusTagPer = 0, bool debuffNonUser = false, int remainTime = -1)
    {
        if (IsDead || string.IsNullOrWhiteSpace(key) || key.Equals("null", StringComparison.OrdinalIgnoreCase))
            return null;

        var data = ModDatabase.Instance.GetBuff(key);
        if (data == null)
        {
            Battle?.Log($"[警告] 未找到 Buff 定义: {key}");
            return null;
        }

        BattleChar source = useState ?? this;

        // Debuff block & resistance check
        if (data.Debuff && !string.IsNullOrEmpty(data.BuffTag))
        {
            if (BuffFind("Boss_B_Tenshi_Phase_2"))
            {
                Battle?.Emit(new BattleEvent(BattleEventType.TextPopup, this, "全人类之绯想天·免疫减益"));
                return null;
            }
            var blocker = BuffReturn("B_Blockdebuff");
            if (blocker != null)
            {
                blocker.SelfStackDestroy();
                Battle?.Emit(new BattleEvent(BattleEventType.TextPopup, this, "抵御减益"));
                return null;
            }

            float hitChance = data.TagPer + plusTagPer;
            if (data.BuffTag.Equals("CrowdControl", StringComparison.OrdinalIgnoreCase))
                hitChance += (debuffNonUser ? 0 : source.GetStat.HitCC) - GetStat.ResCC;
            else if (data.BuffTag.Equals("Debuff", StringComparison.OrdinalIgnoreCase))
                hitChance += (debuffNonUser ? 0 : source.GetStat.HitDebuff) - GetStat.ResDebuff;
            else if (data.BuffTag.Equals("DOT", StringComparison.OrdinalIgnoreCase))
                hitChance += (debuffNonUser ? 0 : source.GetStat.HitDot) - GetStat.ResDot;

            int roll = Battle?.Rng.Next(100) ?? 0;
            if (roll >= (int)MathF.Round(hitChance))
            {
                Battle?.Emit(new BattleEvent(BattleEventType.TextPopup, this, $"{RichTextHelper.ToPlainText(data.Name)} 抵抗!"));
                return null;
            }
        }

        var existing = BuffReturn(key, includeHidden: true);
        Buff targetBuff;
        StackBuff addedStack;

        if (existing != null)
        {
            existing.AddStack(source, remainTime);
            targetBuff = existing;
            addedStack = existing.StackInfo[^1];
        }
        else
        {
            targetBuff = ContentRegistry.CreateBuff(data.ClassName, key);
            targetBuff.Setup(data, this, source, remainTime);
            if (hide) targetBuff.IsHide = true;
            Buffs.Add(targetBuff);
            targetBuff.Init();
            targetBuff.BuffOne();
            targetBuff.BuffStat();
            addedStack = targetBuff.StackInfo[^1];
        }

        if (Battle != null)
        {
            foreach (var h in Battle.IReturnAll<IP_BuffAdd>())
                h.Buffadded(source, this, targetBuff);
            foreach (var h in Battle.IReturnAll<IP_BuffAddAfter>())
                h.BuffaddedAfter(source, this, targetBuff, addedStack);
            foreach (var h in IReturn<IP_BuffUpdate>())
                h.BuffUpdate(targetBuff);

            if (!targetBuff.IsHide)
                Battle.Emit(new BattleEvent(BattleEventType.BuffAdded, this, RichTextHelper.ToPlainText(data.Name), targetBuff.StackNum));
        }

        return targetBuff;
    }

    public Buff AddBarrier(int amount, BattleChar? source = null, string buffKey = "B_Common_Barrier", int lifeTime = 2)
    {
        var b = BuffAdd(buffKey, source ?? this, remainTime: lifeTime);
        if (b != null)
        {
            b.BarrierHP += Math.Max(0, amount);
            Battle?.Emit(new BattleEvent(BattleEventType.TextPopup, this, $"护盾 +{amount}"));
            return b;
        }
        var fallback = new B_Common_Barrier { BarrierHP = amount };
        fallback.Setup(ModDatabase.Instance.GetBuff("B_Common_Barrier")!, this, source ?? this, lifeTime);
        Buffs.Add(fallback);
        return fallback;
    }

    public void BuffRemove(string key, bool forceRemove = false)
    {
        var b = BuffReturn(key, includeHidden: true);
        if (b == null) return;
        if (!forceRemove && b.CantDisable) return;
        b.SelfDestroy();
    }

    internal void RemoveBuffInternal(Buff buff)
    {
        Buffs.Remove(buff);
        if (!buff.IsHide)
            Battle?.Emit(new BattleEvent(BattleEventType.BuffRemoved, this, RichTextHelper.ToPlainText(buff.BuffData.Name)));
    }

    public int BarriarDamage(int dmg)
    {
        if (dmg <= 0) return 0;

        if (MyTeam != null && MyTeam.PartyBarrierHP > 0)
        {
            int absorbed = Math.Min(dmg, MyTeam.PartyBarrierHP);
            MyTeam.PartyBarrierHP -= absorbed;
            dmg -= absorbed;
            if (dmg <= 0) return 0;
        }

        var barriers = Buffs.Where(b => !b.DestroyBuff && b.BarrierHP > 0).ToList();
        for (int i = barriers.Count - 1; i >= 0 && dmg > 0; i--)
        {
            var b = barriers[i];
            if (b.BarrierHP > dmg)
            {
                b.BarrierHP -= dmg;
                dmg = 0;
            }
            else
            {
                dmg -= b.BarrierHP;
                b.BarrierHP = 0;
                b.SelfDestroy();
            }
        }
        return dmg;
    }

    public virtual int Heal(BattleChar? user, float hel, bool cri, bool force = false)
    {
        if (IsDummy || IsDead) return 0;
        BattleChar source = user ?? this;

        int healNum = (int)MathF.Round(hel + BattleMath.PerToNum(hel, GetStat.HealTaken));
        if (healNum < 0) healNum = 0;
        if (cri)
            healNum = (int)MathF.Round(healNum * (1.5f + source.GetStat.PlusCriHeal * 0.01f));
        if (GetStat.CantHeal)
            healNum = 0;

        if (healNum > 0)
        {
            if (!GetStat.CantOverHealing && force)
                Recovery = Math.Min(MaxHP, Recovery + healNum);

            int overHeal = Math.Max(0, HP + healNum - Recovery);
            if (!force && overHeal > 0 && IsAlly && !GetStat.CantOverHealing && (Battle == null || Battle.TurnNum < Battle.FogTurn))
            {
                int bonusRec = (int)Math.Ceiling(overHeal * 0.30f);
                Recovery = Math.Min(MaxHP, Recovery + bonusRec);
            }
            int targetHp = IsAlly ? Math.Min(Recovery, HP + healNum) : Math.Min(MaxHP, HP + healNum);
            if (!GetStat.CantOverHealing && force && IsAlly)
                targetHp = Math.Min(MaxHP, HP + healNum);

            int actualGain = Math.Max(0, targetHp - HP);
            HP = targetHp;

            Battle?.Emit(new BattleEvent(BattleEventType.Healed, this, cri ? $"暴击治疗 +{healNum}" : $"+{healNum}", healNum, cri, false, source));

            if (Battle != null)
            {
                foreach (var h in IReturn<IP_Healed>())
                    h.Healed(source, this, healNum, cri, overHeal);
            }
        }
        return healNum;
    }

    public virtual int Damage(BattleChar? user, int dmg, bool cri, bool pain = false, bool noEffect = false, int plusPenetration = 0, bool ignoreHealingPro = false)
    {
        if (IsDummy || IsDead || GetStat.Invincibility) return 0;
        BattleChar source = user ?? this;

        dmg += (int)MathF.Round(BattleMath.PerToNum(dmg, GetStat.DmgTaken));

        if (Battle != null)
        {
            foreach (var h in Battle.IReturnAll<IP_DamageCriCheck>())
                h.DamageCriCheck(this, source, dmg, ref cri, pain, noEffect);
        }

        if (cri)
            dmg = (int)MathF.Round(dmg * (1.5f + (source.GetStat.PlusCriDmg + GetStat.CriGetDmg) * 0.01f));

        if (dmg <= 0) dmg = 1;
        bool resist = false;

        if (!pain)
        {
            int pen = Math.Min(100, plusPenetration + (int)MathF.Round(source.GetStat.Penetration));
            if (GetStat.Def > 0f)
            {
                float effDef = BattleMath.PerToNum(GetStat.Def, 100 - pen);
                dmg = (int)MathF.Round(BattleMath.PerToNum(dmg, 100f - effDef));
            }
            else if (GetStat.Def < 0f)
            {
                dmg = (int)MathF.Round(BattleMath.PerToNum(dmg, 100f - GetStat.Def));
            }
            if (dmg <= 0) dmg = 1;
        }

        int plusSum = 0;
        foreach (var h in IReturn<IP_DamageTakeChange_sumoperation>())
        {
            int p = 0;
            h.DamageTakeChange_sumoperation(this, source, dmg, cri, ref p, pain, noEffect);
            plusSum += p;
        }
        if (!pain) dmg += plusSum;

        foreach (var h in IReturn<IP_DamageTakeChange>())
            dmg = h.DamageTakeChange(this, source, dmg, cri, pain, noEffect);

        if (pain) dmg += plusSum;

        foreach (var h in source.IReturn<IP_DealDamage>())
            h.DealDamage(this, dmg, cri, pain);

        foreach (var h in IReturn<IP_DamageTake>())
            h.DamageTake(source, dmg, cri, ref resist, pain, noEffect, this);

        if (resist || GetStat.Invincibility || dmg <= 0)
        {
            Battle?.Emit(new BattleEvent(BattleEventType.TextPopup, this, "格挡/免疫"));
            return 0;
        }

        if (!pain)
        {
            OnlyDamage(dmg, source.GetStat.Weak, ignoreHealingPro);
        }
        else
        {
            if (IsAlly && BuffFind("B_Neardeath"))
            {
                Dead();
                return dmg;
            }
            HP -= dmg;
        }

        Battle?.Emit(new BattleEvent(BattleEventType.DamageDealt, this,
            pain ? $"痛苦 -{dmg}" : (cri ? $"暴击 -{dmg}!" : $"-{dmg}"), dmg, cri, pain, source));
        return dmg;
    }

    public void OnlyDamage(int dmg, bool weak = false, bool ignoreHealPro = false)
    {
        if (IsDummy || IsDead || GetStat.Invincibility) return;
        dmg = BarriarDamage(dmg);
        if (dmg <= 0) return;

        if (IsAlly)
        {
            bool strength = GetStat.Strength;
            if (ignoreHealPro)
            {
                Recovery = Math.Max(0, HP);
            }
            else if (strength || weak)
            {
                if (BuffFind("B_Neardeath"))
                    Recovery = Math.Max(0, HP);
            }
            else
            {
                Recovery = Math.Max(0, HP);
            }
        }

        HP -= dmg;
    }

    public void AllyDeadCheck()
    {
        if (!IsAlly || IsDead) return;
        if (Recovery <= 0)
        {
            Dead();
            return;
        }
        if (_hp <= 0)
        {
            if (!BuffFind("B_Neardeath"))
            {
                BuffAdd("B_Neardeath", this);
                Battle?.Log($"{Name} 进入了濒死状态！");
            }
        }
        else if (BuffFind("B_Neardeath"))
        {
            BuffRemove("B_Neardeath", forceRemove: true);
        }
    }

    public virtual void Dead()
    {
        if (IsDead) return;
        if (GetStat.DeadImmune > 0) return;
        IsDead = true;
        _hp = 0;

        foreach (var h in IReturn<IP_Dead>())
            h.Dead();

        if (Battle != null)
        {
            foreach (var h in Battle.IReturnAll<IP_SomeOneDead>())
                h.SomeOneDead(this);

            Battle.Log($"{Name} 倒下了！");
            Battle.Emit(new BattleEvent(BattleEventType.UnitDied, this, Name));
        }
    }

    public List<T> IReturn<T>(Skill? useSkill = null) where T : class
    {
        var list = new List<T>();
        if (Passive is T pt) list.Add(pt);
        foreach (var eq in Equips)
            if (eq is T et) list.Add(et);
        foreach (var b in Buffs.ToList())
            if (!b.DestroyBuff && b is T bt) list.Add(bt);
        if (useSkill != null)
        {
            foreach (var ext in useSkill.AllExtendeds)
                if (ext is T st) list.Add(st);
        }
        if (IsAlly && Battle != null)
        {
            foreach (var r in Battle.Relics)
                if (r is T rt) list.Add(rt);
        }
        return list;
    }
}

public sealed class BattleAlly : BattleChar
{
    public CharacterData CharData { get; }
    public int Level { get; }
    public int Overload { get; set; }
    public Skill? BasicSkill { get; set; }
    public bool BasicSkillUsedThisTurn { get; set; }
    public int BasicSkillCooldown { get; set; }
    public List<Skill> InitialDeckSkills { get; } = new();

    public BattleAlly(CharacterData data, int level)
    {
        CharData = data;
        Level = Math.Clamp(level, 1, 6);
        Key = data.Key;
        Name = data.Name;
        IsAlly = true;

        OriginStat = new Stat
        {
            MaxHP = (int)MathF.Round(data.MaxHP.AtLevel(Level)),
            Atk = data.Atk.AtLevel(Level),
            Def = data.Def.AtLevel(Level),
            Cri = data.Cri.AtLevel(Level),
            Dod = data.Dodge.AtLevel(Level),
            Reg = data.Reg.AtLevel(Level),
            Hit = data.Hit.AtLevel(Level),
            ResCC = data.ResCC.AtLevel(Level),
            ResDebuff = data.ResDebuff.AtLevel(Level),
            ResDot = data.ResDot.AtLevel(Level),
            HitCC = data.HitCC.AtLevel(Level),
            HitDebuff = data.HitDebuff.AtLevel(Level),
            HitDot = data.HitDot.AtLevel(Level),
        };
    }

    public void InitializeFullHP()
    {
        Recovery = MaxHP;
        HP = MaxHP;
    }
}

public sealed class BattleEnemy : BattleChar
{
    public EnemyData EnemyData { get; }
    public EnemyAI AI { get; set; }
    public List<Skill> SkillPool { get; } = new();
    public List<int> ActionSpeeds { get; } = new();
    public bool IsBoss => EnemyData.Boss;
    public int ActionCountThisTurn { get; set; }

    public BattleEnemy(EnemyData data)
    {
        EnemyData = data;
        Key = data.Key;
        Name = data.Name;
        IsAlly = false;

        OriginStat = new Stat
        {
            MaxHP = data.MaxHP,
            Atk = data.Atk,
            Def = data.Def,
            Dod = data.Dodge,
            Cri = data.Cri,
            Reg = data.Reg,
            Hit = data.Hit,
            ResCC = data.ResCC,
            ResDebuff = data.ResDebuff,
            ResDot = data.ResDot,
            Spd = data.Spd,
        };

        AI = ContentRegistry.CreateEnemyAI(data.AI);
        AI.BChar = this;
    }

    public void InitializeFullHP()
    {
        Recovery = MaxHP;
        HP = MaxHP;
    }
}

public sealed class PartyMemberBuild
{
    public string CharacterKey { get; set; } = "";
    public int Level { get; set; } = 5;
    public List<string> SkillKeys { get; set; } = new();
    public string FixedSkillKey { get; set; } = "";
    public List<string> EquipKeys { get; set; } = new();
}

public sealed class BattleSetupConfig
{
    public List<PartyMemberBuild> Party { get; set; } = new();
    public List<string> LucySkillKeys { get; set; } = new();
    public List<string> RelicKeys { get; set; } = new();
    public string EnemyQueueKey { get; set; } = "Queue_Boss_Tenshi";
    public int StartingMaxAP { get; set; } = 5;
    public int Seed { get; set; } = 0;
}
