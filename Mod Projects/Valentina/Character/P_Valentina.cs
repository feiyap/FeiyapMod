using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 战斗开始获得预知眼。扣层和转入过热写在预知眼上。
    /// </summary>
    public class P_Valentina : Passive_Char, IP_BattleStart_Ones, IP_DamageTake, IP_SomeOneDead
    {
        public bool Overheated;
        public bool HeartPlayed;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void BattleStart(BattleSystem Ins)
        {
            this.Overheated = false;
            this.HeartPlayed = false;
            for (int i = 0; i < 30; i++)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Eye, this.BChar, false, 0, false, -1, false);
            }
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool Pain, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Pain || Dmg <= 0 || (Target != null && Target != this.BChar))
            {
                return;
            }
            ValentinaAudio.PlayHurt();
        }

        public void SomeOneDead(BattleChar DeadChar)
        {
            if (DeadChar == null || DeadChar.Info == null || DeadChar.Info.Ally)
            {
                return;
            }
            Buff prey = DeadChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Prey, false);
            if (prey == null || prey.DestroyBuff)
            {
                return;
            }
            ValentinaAudio.Play(ValentinaAudio.HuntEnd);
        }
    }
}
