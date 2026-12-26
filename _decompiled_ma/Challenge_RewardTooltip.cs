using GameDataEditor;
using UnityEngine;

public class Challenge_RewardTooltip : MonoBehaviour
{
	public string key;

	public Transform parentTr;

	public void OnPointerEnter()
	{
		GDESkillData gDESkillData = new GDESkillData(key);
		Skill skillData = Skill.TempSkill(key, PlayData.BattleLucy, PlayData.TempBattleTeam);
		if (gDESkillData.User.Contains("Lucy"))
		{
			ToolTipWindow.ToolTip = ToolTipWindow.SkillToolTip(parentTr, skillData, PlayData.TempBattleTeam.DummyChar, 0, 1, tooltipdestroy: true, ViewSkill: true);
		}
		else
		{
			ToolTipWindow.ToolTip = ToolTipWindow.SkillToolTip(parentTr, skillData, PlayData.Battleallys[0]);
		}
	}

	public void OnPointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
	}
}
