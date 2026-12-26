using System.Collections.Generic;
using GameDataEditor;
using PItem;

public class B_GolemRelic : Buff
{
	public GolemRelic Main;

	public override void Init()
	{
		base.Init();
		if (base.StackNum != 2)
		{
			return;
		}
		Main?.ShinyEffect();
		SelfDestroy();
		if (BChar?.BattleInfo?.AllyTeam?.Skills == null)
		{
			return;
		}
		List<Skill> list = BChar.BattleInfo.AllyTeam.Skills.FindAll((Skill s) => s.ExtendedFind("Extended_Golem_P_0") == null && s.ExtendedFind("Extended_Golem_P_1") == null);
		if (list.Count == 0)
		{
			return;
		}
		Skill skill = list.Random(BChar.GetRandomClass().Main);
		if (skill != null)
		{
			skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Golem_Ex_1));
			if (BattleSystem.instance != null)
			{
				BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.instance.ExtendedSkillAddDelay(skill));
			}
		}
	}
}
