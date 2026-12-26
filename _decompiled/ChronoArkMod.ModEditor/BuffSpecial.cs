using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class BuffSpecial : ModEditorSubPanel_Schema
{
	public Toggle UseSkillDebuffToggle;

	public Toggle CautionToggle;

	public TMP_InputField AllyBuffEffectInputfield;

	public TMP_InputField EnemyBuffEffectInputfield;

	public TMP_InputField BuffSoundEffectInputfield;

	public override string SubPanelTitle => "Special Effects";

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
			UseSkillDebuffToggle.isOn = (base.Main_Schema.Get("UseSkillDebuff", includeGame: true) as JValue)?.Value<bool>() ?? false;
			CautionToggle.isOn = (base.Main_Schema.Get("Caution", includeGame: true) as JValue)?.Value<bool>() ?? false;
			AllyBuffEffectInputfield.text = (base.Main_Schema.Get("AllyBuffEffect", includeGame: true) as JValue)?.Value<string>();
			EnemyBuffEffectInputfield.text = (base.Main_Schema.Get("EnemyBuffEffect", includeGame: true) as JValue)?.Value<string>();
			BuffSoundEffectInputfield.text = (base.Main_Schema.Get("BuffSoundEffect", includeGame: true) as JValue)?.Value<string>();
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}

	public void UseSkillDebuffChange(bool NewUseSkillDebuff)
	{
		ChangeField("UseSkillDebuff", NewUseSkillDebuff);
	}

	public void UseSkillDebuffDelete()
	{
		DeleteField("UseSkillDebuff");
	}

	public void CautionChange(bool NewCaution)
	{
		ChangeField("Caution", NewCaution);
	}

	public void CautionDelete()
	{
		DeleteField("Caution");
	}

	public void AllyBuffEffect_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Buff Effect(Ally) of Buff", GDESchemaKeys.Buff, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "AllyBuffEffect")?.Value<string>());
			AllyBuffEffectInputfield.text = text;
			AllyBuffEffectChange(text);
		});
	}

	public void AllyBuffEffectChange(string NewAllyBuffEffect)
	{
		ChangeField("AllyBuffEffect", NewAllyBuffEffect);
	}

	public void AllyBuffEffectDelete()
	{
		DeleteField("AllyBuffEffect");
	}

	public void EnemyBuffEffect_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Buff Effect(Enemy) of Buff", GDESchemaKeys.Buff, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "EnemyBuffEffect")?.Value<string>());
			EnemyBuffEffectInputfield.text = text;
			EnemyBuffEffectChange(text);
		});
	}

	public void EnemyBuffEffectChange(string NewEnemyBuffEffect)
	{
		ChangeField("EnemyBuffEffect", NewEnemyBuffEffect);
	}

	public void EnemyBuffEffectDelete()
	{
		DeleteField("EnemyBuffEffect");
	}

	public void BuffSoundEffectChange(string NewBuffSoundEffect)
	{
		ChangeField("BuffSoundEffect", NewBuffSoundEffect);
	}

	public void BuffSoundEffectDelete()
	{
		DeleteField("BuffSoundEffect");
	}
}
