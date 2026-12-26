namespace EItem;

public class AgentSunglass : EquipBase, IP_CriPerChange
{
	public void CriPerChange(Skill skill, BattleChar Target, ref float CriPer)
	{
		if (!Target.NullCheck())
		{
			int num = Target.HitPerNum(skill.Master, skill, view: false);
			int num2 = 0;
			if (num > 100)
			{
				num2 = num - 100;
			}
			if (num2 > 0)
			{
				CriPer += num2;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.HitMaximum = true;
		PlusStat.hit = 50f;
		PlusStat.RES_CC = 80f;
	}
}
