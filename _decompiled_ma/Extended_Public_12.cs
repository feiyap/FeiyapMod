using System.Collections.Generic;

public class Extended_Public_12 : Skill_Extended, IP_PlayerTurn
{
	public B_Public_12_S MyBuff;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MyBuff.Flag)
		{
			APChange = 0;
		}
		else
		{
			APChange = -1;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		MyBuff.Flag = true;
		MyBuff.SelfDestroy();
	}

	public void Turn()
	{
		MyBuff.Flag = true;
		MyBuff.SelfDestroy();
	}
}
