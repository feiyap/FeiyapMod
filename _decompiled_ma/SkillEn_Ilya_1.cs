public class SkillEn_Ilya_1 : SkillExtedned_IlyaP
{
	public override void IlyaWaste()
	{
		BattleSystem.instance.AllyTeam.AP++;
		BattleSystem.instance.AllyTeam.Draw();
	}
}
