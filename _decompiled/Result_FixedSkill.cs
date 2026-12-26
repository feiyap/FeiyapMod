using UnityEngine;

public class Result_FixedSkill : MonoBehaviour
{
	[HideInInspector]
	public BattleChar MyChar;

	[HideInInspector]
	public Skill MySkill;

	public void OnPointerEnter()
	{
		ToolTipWindow.SkillToolTip(base.transform, MySkill, MyChar);
	}

	public void OnPointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
	}
}
