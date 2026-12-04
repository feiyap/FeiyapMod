using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapLib
{
    /// <summary>
    /// 沉沦：受到攻击时，每层额外受到施加者攻击力 10% 的痛苦伤害。
    /// </summary>
    public class B_FeiyapLib_Sinking : Buff, IP_Hit
    {
        public override string DescInit()
        {
            int atk = this.Usestate_L != null ? (int)this.Usestate_L.GetStat.atk : 0;
            int each = (int)(atk * 0.1f);
            string user = this.Usestate_L != null && this.Usestate_L.Info != null ? this.Usestate_L.Info.Name : "";
            return base.DescInit().Replace("&user", user).Replace("&a", each.ToString());
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Dmg <= 0)
            {
                return;
            }
            this.DealPain();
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
            int amount = (int)(user.GetStat.atk * 0.1f) * this.StackNum;
            if (amount <= 0)
            {
                return;
            }
            AddressableLoadManager.Instantiate("Particle/Public/hitorange", AddressableLoadManager.ManageType.Character, this.BChar.GetTopPos(), Quaternion.identity);
            this.BChar.Damage(user, amount, false, true, false, 0, false, false, false);
        }
    }
}
