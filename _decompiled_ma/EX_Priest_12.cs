using GameDataEditor;

public class EX_Priest_12 : Skill_Extended
{
	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		BattleChar battleChar = null;
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			flag = true;
			if (ally.Info.KeyData == GDEItemKeys.Character_Priest)
			{
				battleChar = ally;
			}
			if (battleChar == null)
			{
				battleChar = ally;
			}
		}
		if (flag && battleChar != null)
		{
			BattleSystem.DelayInput(P_Priest._Oracle(battleChar));
		}
	}
}
