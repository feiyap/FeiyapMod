using ChronoArkMod.Template;

namespace FeiyapDestination
{
    public class B_FeiyapDestination_Zhuzi : Buff
    {
        public override string NameExtended(string Name)
        {
            return SkillUtil.InfiniteStackName(this, Name);
        }
    }
}
