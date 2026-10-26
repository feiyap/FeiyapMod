using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 银碗：每回合将 1 点普通法力转为真法力。
    /// </summary>
    public class B_FeiyapDestination_Silver : Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            TrueAp.ConvertNormalToTrue(1);
        }
    }
}
