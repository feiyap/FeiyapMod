using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace Rien
{
    /// <summary>
    /// 食指的指令对象：只提高里恩打来的伤害。
    /// </summary>
    public class B_Rien_Target : Buff, IP_DamageTakeChange
    {
        // 场景物体不能进存档。内部字段不会被 XmlSerializer 反射。
        internal RienEnemyMark MarkView;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.CantDisable = true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            RienMarkView.SyncEnemy(this);
        }

        public void DropView()
        {
            if (this.MarkView != null)
            {
                Object.Destroy(this.MarkView.gameObject);
                this.MarkView = null;
            }
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Dmg <= 0 || User == null || User != this.Usestate_L)
            {
                return Dmg;
            }
            return Dmg + Mathf.RoundToInt(Dmg * 0.1f);
        }
    }

    /// <summary>
    /// 指令加护：每 3 层攻击力 +1，对指令对象的伤害提高 5%。
    /// </summary>
    public class B_Rien_Grace : Buff, IP_DamageChange_sumoperation
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.CantDisable = true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = this.StackNum / 3;
            RienUtil.SyncHermesCap(this.BChar);
        }

        public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            if (SkillD == null || SkillD.Master != this.BChar || Target == null || Damage <= 0)
            {
                return;
            }
            int steps = this.StackNum / 3;
            if (steps <= 0 || !Target.BuffFind(ModItemKeys.Buff_B_Rien_Target, false))
            {
                return;
            }
            PlusDamage += Mathf.RoundToInt(Damage * 0.05f * steps);
        }
    }

    /// <summary>
    /// 代行【赫尔墨斯】：每层闪避率 +1%。上限由指令加护决定。
    /// </summary>
    public class B_Rien_Hermes : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.CantDisable = true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.dod = this.StackNum;
        }
    }

    /// <summary>
    /// 业【福尔图娜】：防御、受伤、命中按层数下降。
    /// </summary>
    public class B_Rien_Fortuna : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.CantDisable = true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            int stacks = this.StackNum;
            this.PlusStat.def = -10 * stacks;
            this.PlusStat.DMGTaken = 10 * (stacks / 2);
            this.PlusStat.hit = -10 * (stacks / 4);
        }
    }

    /// <summary>
    /// 指令疲劳：固定技费用 +1，持续 2 回合。
    /// </summary>
    public class B_Rien_Fatigue : Buff
    {
    }

    /// <summary>
    /// 指令成瘾：单体攻击时追加一次伤害并施加沉沦，然后掉 1 层。
    /// </summary>
    public class B_Rien_Addiction : Buff, IP_SkillUse_User
    {
        public override string DescExtended()
        {
            int each = this.Usestate_L != null ? (int)(this.Usestate_L.GetStat.atk * 0.3f) : 0;
            return base.DescExtended().Replace("&a", each.ToString());
        }

        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.StackNum <= 0 || this.DestroyBuff || SkillD == null || SkillD.Master != this.BChar)
            {
                return;
            }
            if (SkillD.PlusHit || SkillD.FreeUse || !RienUtil.IsSingleAttack(SkillD))
            {
                return;
            }
            if (Targets == null || Targets.Count == 0 || Targets[0] == null || Targets[0].IsDead)
            {
                return;
            }
            BattleChar target = Targets[0];
            int damage = (int)(this.BChar.GetStat.atk * 0.3f);
            if (damage > 0)
            {
                target.Damage(this.BChar, damage, false, false, false, 0, false, false, false);
            }
            target.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Sinking, this.BChar, false, 90, false, -1, false);
            this.SelfStackDestroy();
        }
    }

    /// <summary>
    /// 预测是没有意义的：受击时抽 1 张，并转移到其他敌人。触发 4 次后解除。
    /// </summary>
    public class B_Rien_Prediction : Buff, IP_Hit
    {
        public int Triggers;

        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP == null || Dmg <= 0 || this.DestroyBuff || BattleSystem.instance == null)
            {
                return;
            }
            this.Triggers++;
            BattleSystem.instance.AllyTeam.Draw(1);
            if (this.Triggers >= 4)
            {
                this.SelfDestroy();
                return;
            }
            BattleEnemy next = this.OtherEnemy();
            if (next == null)
            {
                return;
            }
            int keep = this.Triggers;
            next.BuffAdd(ModItemKeys.Buff_B_Rien_Prediction, this.Usestate_L != null ? this.Usestate_L : this.BChar, false, 0, false, -1, false);
            Buff moved = next.BuffReturn(ModItemKeys.Buff_B_Rien_Prediction, false);
            B_Rien_Prediction prediction = moved as B_Rien_Prediction;
            if (prediction != null)
            {
                prediction.Triggers = keep;
            }
            this.SelfDestroy();
        }

        private BattleEnemy OtherEnemy()
        {
            if (BattleSystem.instance.EnemyList == null)
            {
                return null;
            }
            List<BattleEnemy> pool = new List<BattleEnemy>();
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy == null || enemy.IsDead || enemy == this.BChar)
                {
                    continue;
                }
                if (enemy.BuffFind(ModItemKeys.Buff_B_Rien_Prediction, false))
                {
                    continue;
                }
                pool.Add(enemy);
            }
            if (pool.Count == 0)
            {
                return null;
            }
            return pool[Random.Range(0, pool.Count)];
        }
    }

    /// <summary>
    /// 模仿那颗激愤之心：印记技能增伤，攻击后按费用获得代行，9 层时生成 Furioso。
    /// </summary>
    public class B_Rien_Imitate : Buff, IP_DamageChange_sumoperation, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.CantDisable = true;
        }

        public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            if (SkillD == null || SkillD.Master != this.BChar || Damage <= 0 || !RienUtil.HasMark(SkillD))
            {
                return;
            }
            int grace = RienUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Rien_Grace);
            if (grace <= 0)
            {
                return;
            }
            PlusDamage += Mathf.RoundToInt(Damage * 0.025f * grace);
        }

        public void TurnEnd()
        {
            if (RienUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Rien_Hermes) != 9)
            {
                return;
            }
            RienUtil.AddGenerated(this.BChar, ModItemKeys.Skill_S_Rien_Rare_2);
        }
    }

    /// <summary>
    /// 保护罩数值载体。
    /// </summary>
    public class B_Rien_Barrier : Buff
    {
    }
}
