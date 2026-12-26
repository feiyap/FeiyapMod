using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Shiranui_0 : Skill_Extended, IP_TargetAI
{
	public override void Init()
	{
		base.Init();
		EnemyTargetAIOnly = true;
	}

	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		EnemyTargetAIOnly = true;
		if (ExceptTarget.Info.KeyData == GDEItemKeys.Character_AllyDoll)
		{
			return true;
		}
		return base.TargetSelectExcept(ExceptTarget);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].Delete();
		}
		BattleExtended_Shiranui.ins?.GetBonusCard2();
		BattleExtended_Shiranui.ins?.GetBonusCard2();
		BattleExtended_Shiranui.ins?.GetBonusCard2();
		BattleExtended_Shiranui.ins?.GetBonusCard();
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_Shiranui.Text2));
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.GetStat.Vanish && aliveChar.Info.KeyData != GDEItemKeys.Character_AllyDoll)
			{
				list.Add(aliveChar);
			}
		}
		return list;
	}
}
