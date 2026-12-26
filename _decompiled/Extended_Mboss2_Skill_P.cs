using GameDataEditor;

public class Extended_Mboss2_Skill_P : Skill_Extended
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		if (MySkill.Counting <= 8)
		{
			MySkill.Counting = 9;
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!flag && MySkill.AutoDelete >= 1)
		{
			MySkill.AutoDelete++;
			flag = true;
		}
		if (!MySkill.IsNowCasting && !MySkill.BasicSkill && BattleSystem.instance.AllyTeam.LucyAlly.BuffFind(GDEItemKeys.Buff_B_MBoss2_1_2))
		{
			MySkill.Counting = 0;
		}
		else
		{
			MySkill.Counting = 9;
		}
	}
}
