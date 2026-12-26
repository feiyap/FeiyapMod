using FeiyapCArk.Core.Data;

namespace FeiyapCArk.Core.Battle;

public enum BattleEventType
{
    BattleStarted,
    TurnStarted,
    SkillUsed,
    DamageDealt,
    Healed,
    Dodged,
    BuffAdded,
    BuffRemoved,
    UnitDied,
    EnemyIntentQueued,
    PhaseChanged,
    TextPopup,
    BgmChanged,
    ChoiceRequested,
    Log,
    BattleEnded
}

public sealed record BattleEvent(
    BattleEventType Type,
    BattleChar? Target = null,
    string Message = "",
    int Value = 0,
    bool IsCrit = false,
    bool IsPain = false,
    BattleChar? Source = null,
    string? SkillKey = null
);

public sealed class SkillChoiceRequest
{
    public string Title { get; }
    public List<Skill> Options { get; }
    public bool CanCancel { get; }
    private readonly Action<Skill?> _callback;

    public SkillChoiceRequest(string title, List<Skill> options, Action<Skill?> callback, bool canCancel = true)
    {
        Title = title;
        Options = options;
        _callback = callback;
        CanCancel = canCancel;
    }

    internal void Resolve(Skill? selected) => _callback(selected);
}

public static class ContentRegistry
{
    private static readonly Dictionary<string, Func<SkillExtended>> _skillExtendeds = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Func<Buff>> _buffs = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Func<PassiveChar>> _passives = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Func<EnemyAI>> _enemyAIs = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Func<EquipBase>> _equips = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, Func<RelicBase>> _relics = new(StringComparer.OrdinalIgnoreCase);

    static ContentRegistry()
    {
        RegisterBuff("B_Taunt", () => new B_Taunt());
        RegisterBuff("B_Common_Stun", () => new B_Common_Stun());
        RegisterBuff("B_Common_Barrier", () => new B_Common_Barrier());
    }

    public static void RegisterSkillExtended(string name, Func<SkillExtended> factory)
    {
        _skillExtendeds[name] = factory;
        int dot = name.LastIndexOf('.');
        if (dot >= 0) _skillExtendeds[name[(dot + 1)..]] = factory;
    }

    public static void RegisterBuff(string name, Func<Buff> factory)
    {
        _buffs[name] = factory;
        int dot = name.LastIndexOf('.');
        if (dot >= 0) _buffs[name[(dot + 1)..]] = factory;
    }

    public static void RegisterPassive(string name, Func<PassiveChar> factory)
    {
        _passives[name] = factory;
        int dot = name.LastIndexOf('.');
        if (dot >= 0) _passives[name[(dot + 1)..]] = factory;
    }

    public static void RegisterEnemyAI(string name, Func<EnemyAI> factory)
    {
        _enemyAIs[name] = factory;
        int dot = name.LastIndexOf('.');
        if (dot >= 0) _enemyAIs[name[(dot + 1)..]] = factory;
    }

    public static void RegisterEquip(string name, Func<EquipBase> factory)
    {
        _equips[name] = factory;
        int dot = name.LastIndexOf('.');
        if (dot >= 0) _equips[name[(dot + 1)..]] = factory;
    }

    public static void RegisterRelic(string name, Func<RelicBase> factory)
    {
        _relics[name] = factory;
        int dot = name.LastIndexOf('.');
        if (dot >= 0) _relics[name[(dot + 1)..]] = factory;
    }

    public static SkillExtended? CreateSkillExtended(string className)
    {
        if (string.IsNullOrWhiteSpace(className)) return null;
        if (_skillExtendeds.TryGetValue(className, out var f)) return f();
        int dot = className.LastIndexOf('.');
        if (dot >= 0 && _skillExtendeds.TryGetValue(className[(dot + 1)..], out f)) return f();
        return null;
    }

    public static Buff CreateBuff(string className, string key)
    {
        if (!string.IsNullOrWhiteSpace(className) && _buffs.TryGetValue(className, out var f)) return f();
        if (!string.IsNullOrWhiteSpace(className))
        {
            int dot = className.LastIndexOf('.');
            if (dot >= 0 && _buffs.TryGetValue(className[(dot + 1)..], out f)) return f();
        }
        if (_buffs.TryGetValue(key, out f)) return f();
        return new Buff();
    }

    public static PassiveChar? CreatePassive(string className)
    {
        if (string.IsNullOrWhiteSpace(className)) return null;
        if (_passives.TryGetValue(className, out var f)) return f();
        int dot = className.LastIndexOf('.');
        if (dot >= 0 && _passives.TryGetValue(className[(dot + 1)..], out f)) return f();
        return null;
    }

    public static EnemyAI CreateEnemyAI(string className)
    {
        if (!string.IsNullOrWhiteSpace(className) && _enemyAIs.TryGetValue(className, out var f)) return f();
        if (!string.IsNullOrWhiteSpace(className))
        {
            int dot = className.LastIndexOf('.');
            if (dot >= 0 && _enemyAIs.TryGetValue(className[(dot + 1)..], out f)) return f();
        }
        return new EnemyAI();
    }

    public static EquipBase? CreateEquip(string className, string key)
    {
        if (!string.IsNullOrWhiteSpace(className) && _equips.TryGetValue(className, out var f)) return f();
        if (_equips.TryGetValue(key, out f)) return f();
        return null;
    }

    public static RelicBase? CreateRelic(string className, string key)
    {
        if (!string.IsNullOrWhiteSpace(className) && _relics.TryGetValue(className, out var f)) return f();
        if (_relics.TryGetValue(key, out f)) return f();
        return null;
    }
}

public enum BattleOutcome
{
    Ongoing,
    Victory,
    Defeat
}

public sealed class BattleSystem
{
    public static BattleSystem? Instance { get; private set; }

    public Random Rng { get; }
    public BattleTeam AllyTeam { get; }
    public BattleTeam EnemyTeam { get; }

    public List<BattleAlly> AllyList => AllyTeam.Chars.OfType<BattleAlly>().ToList();
    public List<BattleEnemy> EnemyList => EnemyTeam.Chars.OfType<BattleEnemy>().ToList();
    public List<RelicBase> Relics { get; } = new();

    public List<CastingSkill> CastSkills { get; } = new();
    public List<CastingSkill> EnemyCastSkills { get; } = new();

    public int TurnNum { get; private set; }
    public int FogTurn { get; set; } = 10;
    public int TurnSkillUseCount { get; private set; }
    public bool IsPlayerTurn { get; private set; }
    public BattleOutcome Outcome { get; private set; } = BattleOutcome.Ongoing;

    public void AdvanceTurnCounter(int delta = 1)
    {
        TurnNum += delta;
        Log($"时间加速！当前回合推进至第 {TurnNum} 回合（黑雾剩余 {Math.Max(0, FogTurn - TurnNum)} 回合）。");
    }

    public void RefreshDynamicStates()
    {
        foreach (var ch in AllyTeam.Chars.Concat(EnemyTeam.Chars))
        {
            if (ch.IsDead) continue;
            ch.Passive?.FixedUpdate();
            foreach (var b in ch.Buffs.ToList())
                if (!b.DestroyBuff) b.FixedUpdate();
        }
        foreach (var sk in AllyTeam.Skills.ToList())
            foreach (var ext in sk.AllExtendeds.ToList())
                ext.FixedUpdate();
    }

    private readonly Queue<SkillChoiceRequest> _choiceQueue = new();
    public SkillChoiceRequest? PendingChoice => _choiceQueue.Count > 0 ? _choiceQueue.Peek() : null;
    public List<string> BattleLogs { get; } = new();
    public event Action<BattleEvent>? OnEvent;

    public string CurrentBgmKey { get; private set; } = "";

    public BattleSystem(int seed = 0)
    {
        Rng = seed == 0 ? new Random() : new Random(seed);
        AllyTeam = new BattleTeam(true, this);
        EnemyTeam = new BattleTeam(false, this);
        Instance = this;
    }

    public void Emit(BattleEvent ev) => OnEvent?.Invoke(ev);

    public void Log(string msg)
    {
        string line = $"[T{TurnNum}] {msg}";
        BattleLogs.Add(line);
        Emit(new BattleEvent(BattleEventType.Log, null, line));
    }

    public void RequestSkillChoice(string title, List<Skill> options, Action<Skill?> callback, bool canCancel = true)
    {
        if (options.Count == 0)
        {
            callback(null);
            return;
        }
        bool wasEmpty = _choiceQueue.Count == 0;
        _choiceQueue.Enqueue(new SkillChoiceRequest(title, options, selected =>
        {
            if (_choiceQueue.Count > 0) _choiceQueue.Dequeue();
            callback(selected);
            RefreshDynamicStates();
            CheckOutcome();
            if (_choiceQueue.Count > 0)
                Emit(new BattleEvent(BattleEventType.ChoiceRequested, null, _choiceQueue.Peek().Title));
        }, canCancel));
        if (wasEmpty)
            Emit(new BattleEvent(BattleEventType.ChoiceRequested, null, title));
    }

    public void SubmitSkillChoice(int index)
    {
        if (PendingChoice == null) return;
        var req = PendingChoice;
        if (index < 0 || index >= req.Options.Count)
        {
            if (req.CanCancel) req.Resolve(null);
            return;
        }
        req.Resolve(req.Options[index]);
    }

    public void CancelSkillChoice()
    {
        if (PendingChoice == null || !PendingChoice.CanCancel) return;
        PendingChoice.Resolve(null);
    }

    public void SetBgm(string bgmKey)
    {
        CurrentBgmKey = bgmKey;
        Emit(new BattleEvent(BattleEventType.BgmChanged, null, bgmKey));
    }

    public void StartBattle(BattleSetupConfig config)
    {
        var db = ModDatabase.Instance;
        if (!db.IsLoaded)
            throw new InvalidOperationException("ModDatabase must be loaded before starting battle.");

        Instance = this;
        TurnNum = 0;
        Outcome = BattleOutcome.Ongoing;
        AllyTeam.MaxAP = Math.Max(3, config.StartingMaxAP);

        // Relics
        foreach (string rKey in config.RelicKeys)
        {
            if (!db.Relics.TryGetValue(rKey, out var rData)) continue;
            var relic = ContentRegistry.CreateRelic(rData.PassiveClass, rKey) ?? new RelicBase();
            relic.Data = rData;
            relic.Battle = this;
            relic.Init();
            Relics.Add(relic);
        }

        // Allies
        foreach (var member in config.Party)
        {
            if (!db.Characters.TryGetValue(member.CharacterKey, out var cData)) continue;
            var ally = new BattleAlly(cData, member.Level)
            {
                Battle = this,
                MyTeam = AllyTeam
            };

            // Passive
            var passive = ContentRegistry.CreatePassive(cData.PassiveClassName);
            if (passive != null)
            {
                passive.BChar = ally;
                ally.Passive = passive;
                passive.Init();
            }

            // Equips
            foreach (string eqKey in member.EquipKeys)
            {
                if (!db.Equips.TryGetValue(eqKey, out var eqData)) continue;
                var eq = ContentRegistry.CreateEquip(eqData.EquipClass, eqKey) ?? new EquipBase();
                eq.Data = eqData;
                eq.BChar = ally;
                eq.Init();
                ally.Equips.Add(eq);
            }

            ally.InitializeFullHP();
            AllyTeam.Chars.Add(ally);

            // Fixed basic skill
            string fixedKey = !string.IsNullOrWhiteSpace(cData.FixedBasicSkill)
                ? cData.FixedBasicSkill
                : (!string.IsNullOrWhiteSpace(member.FixedSkillKey) ? member.FixedSkillKey : cData.FirstSkill);
            if (!string.IsNullOrWhiteSpace(fixedKey) && db.Skills.ContainsKey(fixedKey))
            {
                var fixedSk = Skill.TempSkill(fixedKey, ally, AllyTeam);
                fixedSk.IsCreatedInBattle = false;
                fixedSk.BasicSkill = true;
                ally.BasicSkill = fixedSk;
            }

            // Deck skills
            foreach (string skKey in member.SkillKeys)
            {
                if (!db.Skills.ContainsKey(skKey)) continue;
                var sk = Skill.TempSkill(skKey, ally, AllyTeam);
                sk.IsCreatedInBattle = false;
                ally.InitialDeckSkills.Add(sk);
                AllyTeam.SkillsDeck.Add(sk);
            }
        }

        // Lucy skills in deck
        var lucyKeys = config.LucySkillKeys.Count > 0
            ? config.LucySkillKeys
            : new List<string> { "S_LucyD_Accelerate", "S_LucyD_Search", "S_LucyD_QuickDraw" };
        foreach (string lk in lucyKeys)
        {
            if (!db.Skills.ContainsKey(lk)) continue;
            var lsk = Skill.TempSkill(lk, AllyTeam.DummyChar, AllyTeam);
            lsk.IsCreatedInBattle = false;
            AllyTeam.SkillsDeck.Add(lsk);
        }

        // Enemies from queue
        if (db.EnemyQueues.TryGetValue(config.EnemyQueueKey, out var queue))
        {
            FogTurn = queue.CustomFogTurn > 0 ? queue.CustomFogTurn : 10;
            foreach (string eKey in queue.Enemies)
                SpawnEnemy(eKey);
            if (queue.CustomBGM && config.EnemyQueueKey.Contains("Tenshi", StringComparison.OrdinalIgnoreCase))
                SetBgm("Boss_Tenshi_BGM");
        }
        else if (db.Enemies.ContainsKey(config.EnemyQueueKey))
        {
            SpawnEnemy(config.EnemyQueueKey);
        }

        AllyTeam.ShuffleDeck();

        foreach (var h in IReturnAll<IP_BattleStart_UIOnBefore>())
            h.BattleStartUIOnBefore(this);
        foreach (var h in IReturnAll<IP_Awake>())
            h.Awake();
        foreach (var h in IReturnAll<IP_BattleStart_Ones>())
            h.BattleStart(this);

        Emit(new BattleEvent(BattleEventType.BattleStarted, null, "战斗开始！"));
        Log("战斗开始！");

        StartPlayerTurn();
    }

    public BattleEnemy? SpawnEnemy(string enemyKey)
    {
        if (!ModDatabase.Instance.Enemies.TryGetValue(enemyKey, out var eData)) return null;
        var enemy = new BattleEnemy(eData)
        {
            Battle = this,
            MyTeam = EnemyTeam
        };
        foreach (string sKey in eData.Skills)
        {
            if (ModDatabase.Instance.Skills.ContainsKey(sKey))
            {
                var sk = Skill.TempSkill(sKey, enemy, EnemyTeam);
                sk.IsCreatedInBattle = false;
                enemy.SkillPool.Add(sk);
            }
        }
        enemy.InitializeFullHP();
        EnemyTeam.Chars.Add(enemy);

        foreach (string pKey in eData.Passives)
            enemy.BuffAdd(pKey, enemy);

        enemy.AI.Init();
        return enemy;
    }

    public void StartPlayerTurn()
    {
        if (Outcome != BattleOutcome.Ongoing) return;
        TurnNum++;
        TurnSkillUseCount = 0;
        IsPlayerTurn = true;

        // Reset AP, Overload, Fixed skills, Exchange charges
        int bonusDraw = AllyList.Where(a => !a.IsDead).Sum(a => a.GetStat.PlusDraw);
        int bonusMpr = AllyList.Where(a => !a.IsDead).Sum(a => a.GetStat.MPR);

        // MaxAP grows from initial up to 7 naturally like Chrono Ark (or stays at config MaxAP)
        int turnMaxAp = Math.Min(10, AllyTeam.MaxAP + (TurnNum >= 2 ? 0 : 0));
        AllyTeam.AP = Math.Max(1, turnMaxAp + bonusMpr);
        AllyTeam.WaitCount = 1 + AllyList.Where(a => !a.IsDead).Sum(a => a.GetStat.PlusDiscard);
        AllyTeam.TurnActionNum = 0;

        foreach (var ally in AllyList)
        {
            ally.Overload = 0;
            ally.BasicSkillUsedThisTurn = false;
            if (ally.BasicSkillCooldown > 0) ally.BasicSkillCooldown--;
        }

        // Draw cards: Turn 1 draws 5 + bonus, later turns draw 2 + bonus (up to hand cap 10, minimum 5 on T1)
        int drawCount = (TurnNum == 1 ? 5 : 2) + bonusDraw;
        AllyTeam.Draw(Math.Max(1, drawCount));

        // Queue enemy intents for this turn
        QueueEnemyActionsForTurn();

        // Trigger IP_PlayerTurn hooks
        foreach (var h in IReturnAll<IP_PlayerTurn>())
            h.Turn();

        RefreshDynamicStates();

        // Execute any cast skills already at speed <= 0
        FlushReadyCastingSkills();

        Log($"=== 第 {TurnNum} 回合开始（法力 {AllyTeam.AP}/{AllyTeam.MaxAP}，黑雾剩余 {Math.Max(0, FogTurn - TurnNum)} 回合） ===");
        Emit(new BattleEvent(BattleEventType.TurnStarted, null, $"第 {TurnNum} 回合", TurnNum));
        CheckOutcome();
    }

    private void QueueEnemyActionsForTurn()
    {
        EnemyCastSkills.Clear();
        foreach (var enemy in EnemyList)
        {
            if (enemy.IsDead || enemy.GetStat.Stun) continue;
            enemy.ActionCountThisTurn = 0;

            int baseActions = 1 + enemy.EnemyData.PlusActCount.Count;
            int baseSpd = Math.Max(1, enemy.GetStat.Spd);

            for (int a = 0; a < baseActions; a++)
            {
                var sk = enemy.AI.SkillSelect(a);
                if (sk == null) continue;
                int rawSpeed = a == 0 ? baseSpd : baseSpd + (a <= enemy.EnemyData.PlusActCount.Count ? enemy.EnemyData.PlusActCount[a - 1] * 2 : a * 2);
                int spd = Math.Max(1, enemy.AI.SpeedChange(sk, a, rawSpeed));
                var targets = enemy.AI.TargetSelect(sk);
                var cast = new CastingSkill(sk, enemy, targets, spd);
                EnemyCastSkills.Add(cast);
                enemy.ActionCountThisTurn++;
                Emit(new BattleEvent(BattleEventType.EnemyIntentQueued, enemy, $"{sk.Name} (倒计时 {spd})", spd));
            }
        }
    }

    public bool CanPlaySkill(Skill skill, out string reason)
    {
        reason = "";
        if (Outcome != BattleOutcome.Ongoing) { reason = "战斗已结束"; return false; }
        if (!IsPlayerTurn) { reason = "当前不是玩家回合"; return false; }
        if (PendingChoice != null) { reason = "请先完成当前选择"; return false; }

        if (!skill.BasicSkill && !AllyTeam.Skills.Contains(skill))
        {
            reason = "技能不在手牌中";
            return false;
        }
        if (skill.BasicSkill && skill.Master is BattleAlly ally)
        {
            if (ally.BasicSkillUsedThisTurn || ally.BasicSkillCooldown > 0)
            {
                reason = "固定能力冷却中";
                return false;
            }
        }
        if (!skill.IsLucySkill && (skill.Master.IsDead || skill.Master.GetStat.Stun))
        {
            reason = "释放者无法行动";
            return false;
        }
        if (skill.AP > AllyTeam.AP)
        {
            reason = $"法力不足（需要 {skill.AP}，当前 {AllyTeam.AP}）";
            return false;
        }
        foreach (var ext in skill.AllExtendeds)
        {
            if (!ext.Terms() || !ext.ButtonSelectTerms())
            {
                reason = "不满足释放条件";
                return false;
            }
        }
        return true;
    }

    public List<BattleChar> ResolveTargets(Skill skill, BattleChar? selectedTarget)
    {
        string t = skill.TargetType;
        if (t == "self") return new List<BattleChar> { skill.Master };
        if (t == "Misc" || t == "none") return new List<BattleChar>();
        if (t == "all_enemy" || t == "all_onetarget")
            return skill.Master.IsAlly ? new List<BattleChar>(EnemyTeam.AliveChars) : new List<BattleChar>(AllyTeam.AliveChars);
        if (t == "all_ally")
            return skill.Master.IsAlly ? new List<BattleChar>(AllyTeam.AliveChars) : new List<BattleChar>(EnemyTeam.AliveChars);
        if (t == "all_allyonly")
            return (skill.Master.IsAlly ? AllyTeam.AliveChars : EnemyTeam.AliveChars).Where(c => c != skill.Master).ToList();
        if (t == "all")
            return AllyTeam.AliveChars.Concat(EnemyTeam.AliveChars).ToList();
        if (t == "random_enemy")
        {
            var pool = skill.Master.IsAlly ? EnemyTeam.AliveChars : AllyTeam.AliveChars;
            return pool.Count > 0 ? new List<BattleChar> { pool[Rng.Next(pool.Count)] } : new List<BattleChar>();
        }
        if (t == "ally" || t == "otherally")
        {
            if (selectedTarget != null && !selectedTarget.IsDead && selectedTarget.IsAlly == skill.Master.IsAlly)
                return new List<BattleChar> { selectedTarget };
            var fallback = (skill.Master.IsAlly ? AllyTeam.AliveChars : EnemyTeam.AliveChars).FirstOrDefault();
            return fallback != null ? new List<BattleChar> { fallback } : new List<BattleChar>();
        }
        // Default: single enemy
        if (selectedTarget != null && !selectedTarget.IsDead && selectedTarget.IsAlly != skill.Master.IsAlly)
            return new List<BattleChar> { selectedTarget };
        var defEnemy = (skill.Master.IsAlly ? EnemyTeam.AliveChars : AllyTeam.AliveChars).FirstOrDefault();
        return defEnemy != null ? new List<BattleChar> { defEnemy } : new List<BattleChar>();
    }

    public bool PlaySkill(Skill skill, BattleChar? selectedTarget = null)
    {
        if (!CanPlaySkill(skill, out string reason))
        {
            Log($"无法使用「{skill.Name}」：{reason}");
            return false;
        }

        int apCost = skill.AP;
        AllyTeam.AP = Math.Max(0, AllyTeam.AP - apCost);
        TurnSkillUseCount++;

        bool wasHandSkill = !skill.BasicSkill;
        bool isSwift = skill.EffectiveNotCount;

        if (skill.BasicSkill && skill.Master is BattleAlly bAlly)
        {
            bAlly.BasicSkillUsedThisTurn = true;
            foreach (var h in IReturnAll<IP_SkillUse_BasicSkill>())
                h.SkillUseBasicSkill(skill);
        }
        else
        {
            AllyTeam.DiscardSkill(skill);
        }

        // Increase Overload on non-Swift non-Lucy character skills
        if (!skill.IsLucySkill && !isSwift && !skill.BasicSkill && skill.Master is BattleAlly ally)
            ally.Overload++;

        var targets = ResolveTargets(skill, selectedTarget);

        // Team hand-use hooks
        if (wasHandSkill)
        {
            foreach (var h in IReturnAll<IP_SkillUseHand_Team>())
                h.SKillUseHand_Team(skill);
        }
        foreach (var h in IReturnAll<IP_SkillUse_Team>())
            h.SkillUseTeam(skill);

        // Countdown skill: queue into CastSkills instead of immediate resolution
        if (skill.Counting > 0)
        {
            var cast = new CastingSkill(skill, skill.Master, targets, skill.Counting);
            skill.IsNowCasting = true;
            CastSkills.Add(cast);
            foreach (var h in skill.Master.IReturn<IP_SkillCastingStart>(skill))
                h.SkillCasting(cast);
            Log($"{skill.Master.Name} 开始咏唱「{skill.Name}」（倒计时 {skill.Counting}）");
        }
        else
        {
            ExecuteSkillImmediate(skill, skill.Master, targets);
        }

        // Non-Swift skills advance countdown by 1!
        if (!isSwift)
        {
            AllyTeam.TurnActionNum++;
            AdvanceCountdowns(1);
            FlushReadyCastingSkills();
        }

        RefreshDynamicStates();
        CheckOutcome();
        return true;
    }

    /// <summary>
    /// Force-casts a skill immediately without AP/hand/overload cost (used by counters, follow-ups, extra attacks).
    /// </summary>
    public void ForceAction(Skill skill, BattleChar? target, bool isFollowUp = true)
    {
        if (Outcome != BattleOutcome.Ongoing) return;
        skill.FreeUse = true;
        skill.PlusHit = isFollowUp;
        var targets = ResolveTargets(skill, target);
        ExecuteSkillImmediate(skill, skill.Master, targets);
        CheckOutcome();
    }

    public void ExecuteSkillImmediate(Skill skill, BattleChar user, List<BattleChar> targets)
    {
        if (user.IsDead && !user.IsDummy) return;

        Log($"{user.Name} 使用了「{skill.Name}」" + (targets.Count > 0 ? $" -> {string.Join("、", targets.Select(t => t.Name))}" : ""));
        Emit(new BattleEvent(BattleEventType.SkillUsed, targets.FirstOrDefault(), skill.Name, skill.MySkill.Rare ? 1 : 0, false, false, user, skill.MySkill.Key));

        // Targeted hooks
        foreach (var t in targets.ToList())
        {
            foreach (var h in t.IReturn<IP_Targeted>())
                h.Targeted(skill, targets);
        }

        // SkillUseSingle on extendeds
        foreach (var ext in skill.AllExtendeds.ToList())
            ext.SkillUseSingle(skill, targets);

        foreach (var h in user.IReturn<IP_SkillUse_User>(skill))
            h.SkillUse(skill, targets);

        // Self effect
        ApplySkillEffectSelf(skill, user);

        // Target effects
        var sp = new SkillParticle(skill, user, targets);
        foreach (var t in targets.ToList())
        {
            if (t.IsDead) continue;
            ApplySkillEffectToTarget(sp, t);
        }

        foreach (var ext in skill.AllExtendeds.ToList())
            ext.SkillUseSingleAfter(skill, targets);
    }

    private void ApplySkillEffectSelf(Skill skill, BattleChar user)
    {
        var selfEf = skill.EffectSelf;
        if (selfEf != null)
        {
            if (selfEf.Ap != 0 && user.IsAlly)
                AllyTeam.AP = Math.Max(0, AllyTeam.AP + selfEf.Ap);
            if (selfEf.HealPer > 0 || selfEf.HealBase > 0)
            {
                int healVal = (int)MathF.Round(BattleMath.PerToNum(user.GetStat.Reg, selfEf.HealPer) + selfEf.HealBase);
                if (healVal > 0) user.Heal(user, healVal, cri: false, force: selfEf.ForceHeal);
            }
            if (selfEf.DmgPer > 0 || selfEf.DmgBase > 0)
            {
                int dmgVal = (int)MathF.Round(BattleMath.PerToNum(user.GetStat.Atk, selfEf.DmgPer) + selfEf.DmgBase);
                if (dmgVal > 0) user.Damage(user, dmgVal, cri: false, pain: selfEf.Pain);
            }
            for (int i = 0; i < selfEf.Buffs.Count; i++)
            {
                int plusTag = i < selfEf.BuffPlusTagPer.Count ? selfEf.BuffPlusTagPer[i] : 0;
                user.BuffAdd(selfEf.Buffs[i], user, plusTagPer: plusTag);
            }
        }
        foreach (var ext in skill.AllExtendeds)
        {
            foreach (var b in ext.SelfBuff)
                user.BuffAdd(b.BuffKey, b.User ?? user, plusTagPer: b.PlusTagPer, remainTime: b.RemainTime);
        }
    }

    private void ApplySkillEffectToTarget(SkillParticle sp, BattleChar target)
    {
        var skill = sp.SkillData;
        var user = sp.UseStatus;
        var ef = skill.EffectTarget;

        // Accuracy / Dodge check (only for offensive skills against opposing team)
        bool isOffensive = target.IsAlly != user.IsAlly;
        if (isOffensive)
        {
            int hitPer = skill.GetHitPer(target);
            bool dodged = Rng.Next(100) >= hitPer;
            if (dodged)
            {
                // Chrono Ark Track (追踪): converts miss into 50% grazing hit!
                if (skill.Track)
                {
                    Emit(new BattleEvent(BattleEventType.TextPopup, target, "追踪擦伤"));
                }
                else
                {
                    foreach (var h in IReturnAll<IP_Dodge>())
                        h.Dodge(target, sp);
                    Emit(new BattleEvent(BattleEventType.Dodged, target, "闪避!"));
                    Log($"{target.Name} 闪避了「{skill.Name}」！");
                    return;
                }
            }
        }

        if (ef != null && ef.Ap != 0 && target.IsAlly)
            AllyTeam.AP = Math.Max(0, AllyTeam.AP + ef.Ap);

        int rawDmg = skill.TargetDamage;
        int rawHeal = skill.TargetHeal;

        bool cri = !skill.NeverCri && (skill.IsDamage || skill.IsHeal) && Rng.Next(100) < skill.GetCriPer(target);

        // IP_DamageChange_sumoperation & IP_DamageChange
        int plusSum = 0;
        if (rawDmg > 0)
        {
            foreach (var h in user.IReturn<IP_DamageChange_sumoperation>(skill))
            {
                int p = 0;
                h.DamageChange_sumoperation(skill, target, rawDmg, ref cri, false, ref p);
                plusSum += p;
            }
            foreach (var h in user.IReturn<IP_DamageChange>(skill))
                rawDmg = h.DamageChange(skill, target, rawDmg, ref cri, false);
            rawDmg = Math.Max(0, rawDmg + plusSum);
        }

        int dealtDmg = 0;
        if (rawDmg > 0)
        {
            bool pain = (ef?.Pain ?? false) || skill.AllExtendeds.Any(e => e.PainDamage);
            int pen = skill.GetPenetration();
            dealtDmg = target.Damage(user, rawDmg, cri, pain: pain, plusPenetration: pen);
        }

        int dealtHeal = 0;
        if (rawHeal > 0)
        {
            bool forceOverheal = (ef?.ForceHeal ?? false) || skill.AllExtendeds.Any(e => e.ForceOverheal);
            dealtHeal = target.Heal(user, rawHeal, cri, force: forceOverheal);
        }

        // Apply buffs from SkillEffect & SkillExtended
        if (ef != null && !target.IsDead)
        {
            for (int i = 0; i < ef.Buffs.Count; i++)
            {
                int plusTag = i < ef.BuffPlusTagPer.Count ? ef.BuffPlusTagPer[i] : 0;
                target.BuffAdd(ef.Buffs[i], user, plusTagPer: plusTag);
            }
        }
        if (!target.IsDead)
        {
            foreach (var ext in skill.AllExtendeds)
            {
                foreach (var b in ext.TargetBuff)
                    target.BuffAdd(b.BuffKey, b.User ?? user, plusTagPer: b.PlusTagPer, remainTime: b.RemainTime);
            }
        }

        // Hit / AttackEffect hooks
        foreach (var ext in skill.AllExtendeds.ToList())
            ext.AttackEffectSingle(target, sp, dealtDmg, dealtHeal);

        foreach (var h in target.IReturn<IP_Hit>())
            h.Hit(sp, dealtDmg, cri);

        foreach (var h in user.IReturn<IP_SkillUse_Target>(skill))
            h.AttackEffect(target, sp, dealtDmg, cri);

        if (target.IsDead)
        {
            foreach (var h in user.IReturn<IP_Kill>(skill))
                h.KillEffect(sp);
        }
    }

    private void AdvanceCountdowns(int amount)
    {
        foreach (var c in CastSkills) c.CastSpeed -= amount;
        foreach (var e in EnemyCastSkills) e.CastSpeed -= amount;
    }

    private void FlushReadyCastingSkills()
    {
        while (Outcome == BattleOutcome.Ongoing)
        {
            var readyAlly = CastSkills.FirstOrDefault(c => c.CastSpeed <= 0);
            if (readyAlly != null)
            {
                CastSkills.Remove(readyAlly);
                readyAlly.Skill.IsNowCasting = false;
                foreach (var h in readyAlly.Usestate.IReturn<IP_SkillCastingQuit>(readyAlly.Skill))
                    h.SkillCastingQuit(readyAlly);
                if (!readyAlly.Usestate.IsDead)
                {
                    var targets = readyAlly.Targets.Where(t => !t.IsDead).ToList();
                    if (targets.Count == 0) targets = ResolveTargets(readyAlly.Skill, null);
                    ExecuteSkillImmediate(readyAlly.Skill, readyAlly.Usestate, targets);
                }
                CheckOutcome();
                continue;
            }

            var readyEnemy = EnemyCastSkills.FirstOrDefault(c => c.CastSpeed <= 0);
            if (readyEnemy != null)
            {
                EnemyCastSkills.Remove(readyEnemy);
                ExecuteEnemyCast(readyEnemy);
                CheckOutcome();
                continue;
            }

            break;
        }
    }

    private void ExecuteEnemyCast(CastingSkill cast)
    {
        if (cast.Usestate.IsDead || cast.Usestate.GetStat.Stun) return;
        var enemy = cast.Usestate as BattleEnemy;
        var targets = cast.Targets.Where(t => !t.IsDead).ToList();
        if (targets.Count == 0 && enemy != null)
            targets = enemy.AI.TargetSelect(cast.Skill);
        if (targets.Count == 0) return;

        ExecuteSkillImmediate(cast.Skill, cast.Usestate, targets);
    }

    public void EndPlayerTurn()
    {
        if (Outcome != BattleOutcome.Ongoing || !IsPlayerTurn || PendingChoice != null) return;
        IsPlayerTurn = false;

        foreach (var h in IReturnAll<IP_TurnEndButtonEnemy>())
            h.TurnEndButtonEnemy();

        // Execute all remaining CastSkills and EnemyCastSkills sorted by CastSpeed ascending
        var remaining = new List<CastingSkill>();
        remaining.AddRange(CastSkills);
        remaining.AddRange(EnemyCastSkills);
        CastSkills.Clear();
        EnemyCastSkills.Clear();

        foreach (var cast in remaining.OrderBy(c => c.CastSpeed))
        {
            if (Outcome != BattleOutcome.Ongoing) break;
            if (cast.IsEnemy)
            {
                ExecuteEnemyCast(cast);
            }
            else
            {
                cast.Skill.IsNowCasting = false;
                foreach (var h in cast.Usestate.IReturn<IP_SkillCastingQuit>(cast.Skill))
                    h.SkillCastingQuit(cast);
                if (!cast.Usestate.IsDead)
                {
                    var targets = cast.Targets.Where(t => !t.IsDead).ToList();
                    if (targets.Count == 0) targets = ResolveTargets(cast.Skill, null);
                    ExecuteSkillImmediate(cast.Skill, cast.Usestate, targets);
                }
            }
            CheckOutcome();
        }

        if (Outcome != BattleOutcome.Ongoing) return;

        // Turn end hooks
        foreach (var h in IReturnAll<IP_TurnEnd>())
            h.TurnEnd();

        // Auto-delete temporary hand skills flagged AutoDelete
        for (int i = AllyTeam.Skills.Count - 1; i >= 0; i--)
        {
            if (AllyTeam.Skills[i].AutoDelete)
                AllyTeam.Skills.RemoveAt(i);
        }

        // Tick buffs & decrement lifetimes on all alive characters
        foreach (var ch in AllyTeam.AliveChars.Concat(EnemyTeam.AliveChars).ToList())
        {
            foreach (var b in ch.Buffs.ToList())
                b.TurnUpdate();
        }

        // Black Fog (黑雾): once TurnNum >= FogTurn, deals escalating Pain damage to all allies!
        if (TurnNum >= FogTurn)
        {
            int fogDmg = 4 + 4 * (TurnNum - FogTurn);
            Log($"黑雾侵蚀！全体我方受到 {fogDmg} 点痛苦伤害！");
            foreach (var ally in AllyTeam.AliveChars.ToList())
                ally.Damage(EnemyTeam.DummyChar, fogDmg, cri: false, pain: true);
        }

        CheckOutcome();
        if (Outcome == BattleOutcome.Ongoing)
            StartPlayerTurn();
    }

    public void CheckOutcome()
    {
        if (Outcome != BattleOutcome.Ongoing) return;
        if (EnemyTeam.AliveChars.Count == 0)
        {
            Outcome = BattleOutcome.Victory;
            FinishBattle();
        }
        else if (AllyTeam.AliveChars.Count == 0)
        {
            Outcome = BattleOutcome.Defeat;
            FinishBattle();
        }
    }

    private void FinishBattle()
    {
        foreach (var h in IReturnAll<IP_BattleEnd>())
            h.BattleEnd(this);
        string text = Outcome == BattleOutcome.Victory ? "胜利！成功击败了比那名居天子！" : "全员阵亡，战斗失败。";
        Log(text);
        Emit(new BattleEvent(BattleEventType.BattleEnded, null, text, (int)Outcome));
    }

    public List<T> IReturnAll<T>() where T : class
    {
        var result = new List<T>();
        foreach (var r in Relics)
            if (r is T rt) result.Add(rt);
        foreach (var ch in AllyTeam.Chars.Concat(EnemyTeam.Chars))
        {
            if (ch.IsDead) continue;
            if (ch.Passive is T pt) result.Add(pt);
            foreach (var eq in ch.Equips)
                if (eq is T et) result.Add(et);
            foreach (var b in ch.Buffs.ToList())
                if (!b.DestroyBuff && b is T bt) result.Add(bt);
        }
        return result;
    }
}
