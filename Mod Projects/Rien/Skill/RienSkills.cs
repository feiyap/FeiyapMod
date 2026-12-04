using System.Collections.Generic;
using ChronoArkMod.Template;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace Rien
{
    /// <summary>
    /// 记在技能上，表示这个技能本场已经给过 1 层代行。
    /// </summary>
    public class SE_Rien_HermesOnce : Skill_Extended
    {
    }

    /// <summary>
    /// 指令的印记。打出这张牌才算执行指令。
    /// </summary>
    public class SE_Rien_Mark : Skill_Extended
    {
        // 场景物体不能进存档。内部字段不会被 XmlSerializer 反射。
        internal RienSkillMark View;

        public override void Init()
        {
            base.Init();
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Priest_Ex_P).Particle_Path;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.isDestroy)
            {
                this.SkillParticleOff();
            }
            else
            {
                this.SkillParticleOn();
            }
            RienMarkView.SyncSkill(this);
        }

        public void DropView()
        {
            this.SkillParticleOff();
            if (this.View != null)
            {
                Object.Destroy(this.View.gameObject);
                this.View = null;
            }
        }
    }

    /// <summary>
    /// 不足之处填补三次：展示 1 张还没用过的专属普通技能，生成后获得指令疲劳。
    /// </summary>
    public class S_Rien_0 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            if (this.MySkill != null)
            {
                this.MySkill.BasicOption = true;
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.MySkill != null)
            {
                this.MySkill.BasicOption = true;
            }
            this.APChange = RienUtil.HasBuff(this.BChar, ModItemKeys.Buff_B_Rien_Fatigue) ? 1 : 0;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            RienUtil.RefreshFatigue(this.BChar);
            if (BattleSystem.instance == null)
            {
                return;
            }
            string key = this.PickKey();
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            Skill shown = Skill.TempSkill(key, this.BChar, this.BChar.MyTeam);
            if (shown == null)
            {
                return;
            }
            List<Skill> list = new List<Skill>();
            list.Add(shown);
            BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(
                list,
                new SkillButton.SkillClickDel(this.OnPicked),
                ScriptLocalization.System_SkillSelect.EffectSelect,
                false, true, true, false, true));
        }

        public void OnPicked(SkillButton button)
        {
            P_Rien passive = this.Passive();
            if (button == null || button.Myskill == null || button.Myskill.MySkill == null)
            {
                if (passive != null)
                {
                    passive.PendingFill = false;
                }
                return;
            }
            Skill created = RienUtil.AddGenerated(this.BChar, button.Myskill.MySkill.KeyID);
            if (passive == null || !passive.PendingFill || BattleSystem.instance == null)
            {
                return;
            }
            BattleSystem.DelayInput(passive.MarkAfterFill(created));
        }

        private string PickKey()
        {
            List<string> unused = new List<string>();
            List<string> all = new List<string>();
            P_Rien passive = this.Passive();
            for (int i = 1; i <= 9; i++)
            {
                string key = "S_Rien_" + i;
                all.Add(key);
                if (passive == null || !passive.UsedKeys.Contains(key))
                {
                    unused.Add(key);
                }
            }
            List<string> pool = unused.Count > 0 ? unused : all;
            return pool[Random.Range(0, pool.Count)];
        }

        private P_Rien Passive()
        {
            if (this.BChar == null || this.BChar.Info == null)
            {
                return null;
            }
            return this.BChar.Info.Passive as P_Rien;
        }
    }

    /// <summary>
    /// 施加重量下压，破坏身体：手中随机 1 个攻击技能获得迅速。
    /// </summary>
    public class S_Rien_1 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<Skill> attacks = RienUtil.OwnAttacks(this.BChar);
            for (int i = attacks.Count - 1; i >= 0; i--)
            {
                if (attacks[i] == SkillD)
                {
                    attacks.RemoveAt(i);
                }
            }
            if (attacks.Count == 0)
            {
                return;
            }
            attacks[Random.Range(0, attacks.Count)].NotCount = true;
        }
    }

    /// <summary>
    /// 立起刃端，刺入至核心：获得攻击力 50% 的保护罩。
    /// </summary>
    public class S_Rien_2 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int shield = (int)(this.BChar.GetStat.atk * 0.5f);
            RienUtil.AddBarrier(this.BChar, shield);
        }

        public override string DescExtended(string desc)
        {
            int shield = this.BChar != null ? (int)(this.BChar.GetStat.atk * 0.5f) : 0;
            return base.DescExtended(desc).Replace("&a", shield.ToString());
        }
    }

    /// <summary>
    /// 横置刀刃，如绝息般斩切：击杀时返还本次费用。
    /// </summary>
    public class S_Rien_3 : Skill_Extended, IP_Kill
    {
        private bool refunded;

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.refunded = false;
        }

        public void KillEffect(SkillParticle SP)
        {
            if (this.refunded || SP == null || SP.SkillData != this.MySkill)
            {
                return;
            }
            this.refunded = true;
            RienUtil.Refund(this.BChar, RienUtil.Cost(this.MySkill));
        }
    }

    /// <summary>
    /// 挥舞下压，令其倒伏于地：翻转嘲讽，并优先抽自己的技能。
    /// </summary>
    public class S_Rien_4 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance != null && BattleSystem.instance.EnemyList != null)
            {
                foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
                {
                    RienUtil.ToggleTaunt(enemy);
                }
            }
            this.DrawOwn();
        }

        private void DrawOwn()
        {
            if (this.BChar == null || this.BChar.MyTeam == null)
            {
                return;
            }
            List<Skill> own = new List<Skill>();
            if (this.BChar.MyTeam.Skills_Deck != null)
            {
                foreach (Skill skill in this.BChar.MyTeam.Skills_Deck)
                {
                    if (RienUtil.IsOwn(skill, this.BChar))
                    {
                        own.Add(skill);
                    }
                }
            }
            if (own.Count > 0)
            {
                this.BChar.MyTeam.ForceDraw(own[Random.Range(0, own.Count)]);
                return;
            }
            this.BChar.MyTeam.Draw(1);
        }
    }

    /// <summary>
    /// 瞄准一点，使其内部震荡：生成冻结之血。
    /// </summary>
    public class S_Rien_5 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            RienUtil.AddGenerated(this.BChar, ModItemKeys.Skill_S_Rien_5_Frozen);
        }
    }

    /// <summary>
    /// 将冻结之血缠绕三百三十次：生成掌声贯穿。
    /// </summary>
    public class S_Rien_5_Frozen : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            RienUtil.AddGenerated(this.BChar, ModItemKeys.Skill_S_Rien_5_Applause);
        }
    }

    /// <summary>
    /// 于无声之掌声中沉醉，无言而悲怆地贯穿：无视防御。
    /// </summary>
    public class S_Rien_5_Applause : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.PlusSkillStat.Penetration = 100;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusSkillStat.Penetration = 100;
        }
    }

    /// <summary>
    /// 压低刃轨，剥离残留。指令成瘾由技能效果施加。
    /// </summary>
    public class S_Rien_6 : Skill_Extended
    {
    }

    /// <summary>
    /// 粉碎声音，踏平思维：倒计时为 1 或 9 以上时，眩晕成功率变为 155%。
    /// </summary>
    public class S_Rien_7 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets == null)
            {
                return;
            }
            foreach (BattleChar target in Targets)
            {
                if (target == null || target.IsDead)
                {
                    continue;
                }
                target.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, this.BChar, false, RienUtil.StunChance(target), false, -1, false);
            }
        }
    }

    /// <summary>
    /// 刺入静寂的心，贯穿记忆。伤害和沉沦、呼吸法在技能效果里。
    /// </summary>
    public class S_Rien_8 : Skill_Extended
    {
    }

    /// <summary>
    /// 以淬炼锋利的秘技，斩落其形：击杀或只打到一个敌人时，半伤再放一次。
    /// </summary>
    public class S_Rien_9 : Skill_Extended, IP_SkillUse_User_After, IP_DamageChange
    {
        public bool Echo;
        private int targetCount;
        private bool echoed;

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (SkillD != null && SkillD.PlusHit)
            {
                this.Echo = true;
                this.echoed = true;
                return;
            }
            this.echoed = false;
            this.targetCount = Targets != null ? Targets.Count : 0;
        }

        public override void SkillKill(SkillParticle SP)
        {
            base.SkillKill(SP);
            if (this.Echo || this.echoed || SP == null || SP.SkillData == null || SP.SkillData.PlusHit)
            {
                return;
            }
            this.PlayEcho();
        }

        public void SkillUseAfter(Skill SkillD)
        {
            if (this.Echo || this.echoed || SkillD == null || SkillD.PlusHit || SkillD != this.MySkill || this.targetCount != 1)
            {
                return;
            }
            this.PlayEcho();
        }

        private void PlayEcho()
        {
            this.echoed = true;
            RienUtil.Echo(this.BChar, ModItemKeys.Skill_S_Rien_9, null, true);
        }

        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD == this.MySkill && (this.Echo || SkillD.PlusHit))
            {
                return Damage / 2;
            }
            return Damage;
        }
    }

    /// <summary>
    /// 谨遵指令之意。预测是没有意义的由技能效果施加。
    /// </summary>
    public class S_Rien_LucyD : Skill_Extended
    {
    }

    /// <summary>
    /// 仿造的一生：战斗开始放到牌堆顶。模仿那颗激愤之心由技能效果施加。
    /// </summary>
    public class S_Rien_Rare_1 : Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (Skills_Deck == null || this.MySkill == null || !Skills_Deck.Contains(this.MySkill))
            {
                return;
            }
            Skills_Deck.Remove(this.MySkill);
            Skills_Deck.Insert(0, this.MySkill);
        }

    }

    /// <summary>
    /// Furioso-Replica：被印记时伤害 +20%，按代行层数重复，然后清空代行。
    /// </summary>
    public class S_Rien_Rare_2 : Skill_Extended, IP_SkillUse_User_After, IP_DamageChange_sumoperation
    {
        public bool Echo;
        private bool echoed;
        private BattleChar target;

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.echoed = false;
            this.target = Targets != null && Targets.Count > 0 ? Targets[0] : null;
        }

        public void SkillUseAfter(Skill SkillD)
        {
            if (this.Echo || this.echoed || SkillD != this.MySkill)
            {
                return;
            }
            this.echoed = true;
            int stacks = RienUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Rien_Hermes);
            for (int i = 0; i < stacks; i++)
            {
                RienUtil.Echo(this.BChar, ModItemKeys.Skill_S_Rien_Rare_2, this.target, false);
            }
            RienUtil.ClearHermes(this.BChar);
        }

        public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            if (SkillD != this.MySkill || Damage <= 0 || !RienUtil.HasMark(SkillD))
            {
                return;
            }
            PlusDamage += Mathf.RoundToInt(Damage * 0.2f);
        }
    }
}
