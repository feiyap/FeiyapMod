public class B_Priest_11_S : Buff, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn1()
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Priest_11_0", BChar, BChar.MyTeam), NotDraw: true);
	}
}
