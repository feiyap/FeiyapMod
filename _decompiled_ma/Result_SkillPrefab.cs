using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Result_SkillPrefab : MonoBehaviour
{
	public Image SkillImage;

	public TextMeshProUGUI SkillName;

	public Image SkillBarImage;

	[HideInInspector]
	public BattleChar MyChar;

	[HideInInspector]
	public Skill MySkill;

	public void OnPointerEnter()
	{
		ToolTipWindow.SkillToolTip(base.transform, MySkill, MyChar);
		SkillName.fontStyle = FontStyles.Bold;
	}

	public void OnPointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
		SkillName.fontStyle = FontStyles.Normal;
	}
}
