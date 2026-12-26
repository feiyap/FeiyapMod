using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class SkillEnemySkill : ModEditorSubPanel_Schema
{
	public TMP_InputField EnemySkillSpeedInputfield;

	public Toggle EnemyPreviewToggle;

	public Toggle UnknownTargetToggle;

	public override string SubPanelTitle => "Enemy Skill";

	public override bool interactable
	{
		get
		{
			if (!base.NowKeyID.IsNullOrEmpty())
			{
				return base.info != null;
			}
			return false;
		}
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (interactable)
		{
			int num = (base.Main_Schema.Get("EnemySkillSpeed", includeGame: true) as JValue)?.Value<int>() ?? 0;
			EnemySkillSpeedInputfield.text = num.ToString();
			EnemyPreviewToggle.isOn = (base.Main_Schema.Get("EnemyPreview", includeGame: true) as JValue)?.Value<bool>() ?? false;
			UnknownTargetToggle.isOn = (base.Main_Schema.Get("UnknownTarget", includeGame: true) as JValue)?.Value<bool>() ?? false;
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}

	public void EnemySkillSpeedChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("EnemySkillSpeed", result);
		}
	}

	public void EnemySkillSpeedDelete()
	{
		DeleteField("EnemySkillSpeed");
	}

	public void EnemyPreviewChange(bool NewEnemyPreview)
	{
		ChangeField("EnemyPreview", NewEnemyPreview);
	}

	public void EnemyPreviewDelete()
	{
		DeleteField("EnemyPreview");
	}

	public void UnknownTargetChange(bool NewUnknownTarget)
	{
		ChangeField("UnknownTarget", NewUnknownTarget);
	}

	public void UnknownTargetDelete()
	{
		DeleteField("UnknownTarget");
	}
}
