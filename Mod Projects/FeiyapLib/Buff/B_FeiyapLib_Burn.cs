using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapLib
{
    /// <summary>
    /// 烧伤：回合结束时，每层造成施加者攻击力 20% 的痛苦伤害，没有基础伤害。
    /// </summary>
    public class B_FeiyapLib_Burn : Buff
    {
        public override string DescInit()
        {
            int atk = this.Usestate_L != null ? (int)this.Usestate_L.GetStat.atk : 0;
            int each = (int)(atk * 0.2f);
            string user = this.Usestate_L != null && this.Usestate_L.Info != null ? this.Usestate_L.Info.Name : "";
            return base.DescInit().Replace("&user", user).Replace("&a", each.ToString());
        }

        public override void TurnUpdate()
        {
            if (this.BuffIcon != null && this.BuffIcon.activeInHierarchy && this.BChar != null)
            {
                this.DealPain();
            }
            base.TurnUpdate();
        }

        private void DealPain()
        {
            if (this.DestroyBuff || this.BChar == null || this.BChar.IsDead || this.StackNum <= 0)
            {
                return;
            }
            BattleChar user = this.Usestate_L;
            if (user == null)
            {
                return;
            }
            int amount = (int)(user.GetStat.atk * 0.2f) * this.StackNum;
            if (amount <= 0)
            {
                return;
            }
            AddressableLoadManager.Instantiate("Particle/Public/hitorange", AddressableLoadManager.ManageType.Character, this.BChar.GetTopPos(), Quaternion.identity);
            this.BChar.Damage(user, amount, false, true, false, 0, false, false, false);
        }
    }
}
