using System.Collections;
using GameDataEditor;

public class S_LucyCurse_CursedClock : Skill_Extended, IP_SkillUseHand_Team
{
	private LucyCurse_CursedClock_Ex MyEx;

	public override IEnumerator DrawAction()
	{
		BattleSystem.instance.AllyTeam.Draw();
		return base.DrawAction();
	}

	public override void Init()
	{
		base.Init();
		MyEx = (LucyCurse_CursedClock_Ex)MySkill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_LucyCurse_CursedClock_Ex));
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (MyEx != null && MyEx.BuffIconStackNum >= 1)
		{
			MyEx.BuffIconStackNum--;
			if (MyEx.BuffIconStackNum <= 0)
			{
				BattleSystem.DelayDialogueInput(BattleSystem.instance.ForceTurnEnd());
				MySkill.Delete();
			}
		}
	}

	public override bool Terms()
	{
		return false;
	}
}
