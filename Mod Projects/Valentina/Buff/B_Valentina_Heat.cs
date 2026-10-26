using ChronoArkMod.Template;
using UnityEngine;

namespace Valentina
{
    /// <summary>
    /// 预知眼·过热：攻击+3、防御-10%。层数只做计量，回合开始 +10，到 30 转回预知眼。
    /// </summary>
    public class B_Valentina_Heat : Buff, IP_PlayerTurn
    {
        public int Meter;

        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = 3;
            float current = this.BChar.GetStat.def;
            float without = current - this.PlusStat.def;
            if (without < 0)
            {
                without = 0;
            }
            this.PlusStat.def = -Mathf.RoundToInt(without * 0.1f);
        }

        public override string NameExtended(string Name)
        {
            return Name.Replace("(" + this.StackNum + "/", "(" + this.Meter + "/");
        }

        public void Turn()
        {
            this.Meter += 10;
            if (this.Meter >= 30)
            {
                P_Valentina passive = this.BChar.Info != null ? this.BChar.Info.Passive as P_Valentina : null;
                if (passive != null)
                {
                    passive.Overheated = false;
                }
                this.SelfDestroy(false);
                for (int i = 0; i < 30; i++)
                {
                    this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Eye, this.BChar, false, 0, false, -1, false);
                }
                return;
            }
            int have = this.StackNum;
            int add = this.Meter - have;
            for (int i = 0; i < add; i++)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Heat, this.BChar, false, 0, false, -1, false);
            }
        }
    }
}
