using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapLib
{
    /// <summary>
    /// 震颤系列减益。新的“震颤-”变体继承本类，Buff 数据的 ClassName 写成自己的类型。
    /// 震颤引爆会调用 <see cref="Burst"/>；振幅转换会把目标身上所有变体换成指定减益。
    /// </summary>
    public class TremorBuff : Buff
    {
        public override void Init()
        {
            base.Init();
            this.ApplyResist();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.ApplyResist();
        }

        public override string DescInit()
        {
            int atk = this.Usestate_L != null ? (int)this.Usestate_L.GetStat.atk : 0;
            int each = (int)(atk * 0.15f);
            string user = this.Usestate_L != null && this.Usestate_L.Info != null ? this.Usestate_L.Info.Name : "";
            return base.DescInit().Replace("&user", user).Replace("&a", each.ToString());
        }

        /// <summary>
        /// 震颤引爆：触发目标身上每一个震颤系列减益。
        /// </summary>
        public static IEnumerator PlayAll(BattleChar target, BattleChar user)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (target == null || target.IsDead || user == null || target.Buffs == null)
            {
                yield break;
            }
            List<TremorBuff> list = new List<TremorBuff>();
            foreach (Buff buff in target.Buffs)
            {
                TremorBuff tremor = buff as TremorBuff;
                if (tremor == null || tremor.DestroyBuff || tremor.BuffData == null)
                {
                    continue;
                }
                list.Add(tremor);
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0)
                {
                    yield return new WaitForSecondsRealtime(0.2f);
                }
                if (target.IsDead)
                {
                    yield break;
                }
                if (!list[i].DestroyBuff)
                {
                    list[i].Burst(user);
                }
            }
        }

        /// <summary>
        /// 振幅转换：把目标身上的震颤系列减益换成指定减益，层数和最长剩余时间不变。
        /// 已经是目标减益的层数留在原地。
        /// </summary>
        public static void Convert(BattleChar target, BattleChar user, string toBuffKey)
        {
            if (target == null || target.IsDead || user == null || target.Buffs == null || string.IsNullOrEmpty(toBuffKey))
            {
                return;
            }
            int stacks = 0;
            int remain = 0;
            List<Buff> remove = new List<Buff>();
            foreach (Buff buff in target.Buffs)
            {
                TremorBuff tremor = buff as TremorBuff;
                if (tremor == null || tremor.DestroyBuff || tremor.BuffData == null || tremor.BuffData.Key == toBuffKey)
                {
                    continue;
                }
                stacks += tremor.StackNum;
                if (tremor.StackInfo != null && tremor.StackInfo.Count > 0 && tremor.StackInfo[0].RemainTime > remain)
                {
                    remain = tremor.StackInfo[0].RemainTime;
                }
                remove.Add(tremor);
            }
            foreach (Buff buff in remove)
            {
                buff.SelfDestroy(false);
            }
            for (int i = 0; i < stacks; i++)
            {
                Buff created = target.BuffAdd(toBuffKey, user, false, 0, false, -1, false);
                if (created != null && !created.DestroyBuff && created.StackInfo != null && created.StackInfo.Count > 0 && remain > 0)
                {
                    created.StackInfo[created.StackInfo.Count - 1].RemainTime = remain;
                }
            }
        }

        /// <summary>
        /// 默认引爆：每层造成攻击力 15% 的痛苦伤害。
        /// </summary>
        public virtual void Burst(BattleChar user)
        {
            if (user == null || this.StackNum <= 0 || this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            this.PlayHit();
            int amount = PainAmount(user, this.StackNum);
            if (amount > 0 && !this.BChar.IsDead)
            {
                this.BChar.Damage(user, amount, false, true, false, 0, false, false, false);
            }
        }

        protected void ApplyResist()
        {
            this.PlusStat.RES_DOT = -5 * this.StackNum;
            this.PlusStat.RES_DEBUFF = -5 * this.StackNum;
            this.PlusStat.RES_CC = -5 * this.StackNum;
        }

        protected void PlayHit()
        {
            AddressableLoadManager.Instantiate("Particle/Public/hitorange", AddressableLoadManager.ManageType.Character, this.BChar.GetTopPos(), Quaternion.identity);
        }

        protected static int PainAmount(BattleChar user, int stacks)
        {
            if (user == null || stacks <= 0)
            {
                return 0;
            }
            return (int)(user.GetStat.atk * 0.15f * stacks);
        }
    }
}
