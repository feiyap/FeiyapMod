using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class SkillInit : ModEditorSubPanel_Schema
{
	public class ModEditorSkillParticle : MonoBehaviour
	{
		public List<Vector3> SpacialCG_ShakeCam = new List<Vector3>();

		private List<bool> SpacialCG_ShakeCamBool = new List<bool>();

		private float Deadtime;

		private float MyTime;

		public void Init(float dead, List<Vector3> spacialCG_ShakeCam)
		{
			Deadtime = dead;
			SpacialCG_ShakeCam = spacialCG_ShakeCam;
			for (int i = 0; i < SpacialCG_ShakeCam.Count; i++)
			{
				SpacialCG_ShakeCamBool.Add(item: false);
			}
		}

		public void FixedUpdate()
		{
			MyTime += Time.fixedDeltaTime;
			for (int i = 0; i < SpacialCG_ShakeCam.Count; i++)
			{
				if (!SpacialCG_ShakeCamBool[i] && MyTime >= SpacialCG_ShakeCam[i].x)
				{
					SpacialCG_ShakeCamBool[i] = true;
					ModEditorV2.instance.CameraTransform.DOShakePosition(SpacialCG_ShakeCam[i].z, SpacialCG_ShakeCam[i].y, 45);
				}
			}
			Deadtime -= Time.fixedDeltaTime;
			if (Deadtime <= 0f)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadSkill_MainInputfield;

	public TMP_InputField NameInputField;

	public TMP_InputField DescriptionInputField;

	public TMP_Dropdown CategoryDropDown;

	public GameObject User;

	public TMP_InputField UserInputfield;

	public GameObject LucySkillType;

	public TMP_Dropdown LucySkillType_Dropdown;

	public GameObject LucyPartyDraw;

	public TMP_InputField LucyPartyDrawInputfield;

	public TMP_InputField UseApInputfield;

	public Toggle RareToggle;

	public TMP_Dropdown Target_Dropdown;

	public TMP_InputField ParticleInputfield;

	public GameObject SpecialCG_Hint;

	public EnemyCustom ParticleTarget;

	public override string SubPanelTitle => "Basic";

	public override bool interactable => base.info != null;

	private static Dictionary<string, string> LucySkillType_Dictionary => new Dictionary<string, string>
	{
		[""] = "",
		["LucyDraw"] = ScriptLocalization.System_Item.LucyDraw,
		["Lucy"] = ScriptLocalization.System_Item.LucyRareSkill,
		["LucyCurse"] = ScriptLocalization.System_Item.LucyCurseSkill
	};

	private static Dictionary<string, string> Target_Dictionary_ForSkill => new Dictionary<string, string>
	{
		[GDEItemKeys.s_targettype_Misc] = "",
		[GDEItemKeys.s_targettype_ally] = ScriptLocalization.Battle_Target.Ally,
		[GDEItemKeys.s_targettype_all_ally] = ScriptLocalization.Battle_Target.All_Ally,
		[GDEItemKeys.s_targettype_all_enemy] = ScriptLocalization.Battle_Target.All_Enemy,
		[GDEItemKeys.s_targettype_enemy] = ScriptLocalization.Battle_Target.Enemy,
		[GDEItemKeys.s_targettype_random_enemy] = ScriptLocalization.Battle_Target.Random_Enemy,
		[GDEItemKeys.s_targettype_self] = ScriptLocalization.Battle_Target.Self,
		[GDEItemKeys.s_targettype_otherally] = ScriptLocalization.Battle_Target.OtherAlly,
		[GDEItemKeys.s_targettype_all] = ScriptLocalization.Battle_Target.ALL,
		[GDEItemKeys.s_targettype_all_onetarget] = ScriptLocalization.Battle_Target.OneTarget,
		[GDEItemKeys.s_targettype_skill] = ScriptLocalization.Battle_Target.Skill,
		[GDEItemKeys.s_targettype_choiceskill] = "Choice",
		[GDEItemKeys.s_targettype_enemy_PlusRandom] = "Enemy+Random"
	};

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		try
		{
			if (base.NowKeyID.IsNullOrEmpty())
			{
				KeyID.text = "";
				Detail.SetActive(value: false);
			}
			else
			{
				KeyID.text = base.NowKeyID;
				Detail.SetActive(value: true);
				NameInputField.text = (base.Main_Schema.Get("Name", includeGame: true) as JValue)?.Value<string>();
				DescriptionInputField.text = (base.Main_Schema.Get("Description", includeGame: true) as JValue)?.Value<string>();
				CategoryDropDown.ClearOptions();
				CategoryDropDown.options.Add(new TMP_Dropdown.OptionData("null"));
				CategoryDropDown.AddOptions(ModEditorInfo.GetGameKey(GDESchemaKeys.SkillCategory));
				int valueWithoutNotify = CategoryDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.Main_Schema.Get("Category", includeGame: true) as JValue)?.Value<string>());
				CategoryDropDown.SetValueWithoutNotify(valueWithoutNotify);
				string text = CategoryDropDown.options[CategoryDropDown.value].text;
				ChangeField("Category", text);
				User.gameObject.SetActive(text == "null");
				string user = (base.Main_Schema.Get("User", includeGame: true) as JValue)?.Value<string>();
				UserInputfield.text = user;
				LucySkillType.SetActive(text == GDEItemKeys.SkillCategory_LucySkill);
				LucySkillType_Dropdown.ClearOptions();
				LucySkillType_Dropdown.AddOptions(LucySkillType_Dictionary.Values.ToList());
				Debug.Log(user);
				int valueWithoutNotify2 = 0;
				if (user != null && LucySkillType_Dictionary.ContainsKey(user))
				{
					valueWithoutNotify2 = LucySkillType_Dropdown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == LucySkillType_Dictionary[user]);
				}
				LucySkillType_Dropdown.SetValueWithoutNotify(valueWithoutNotify2);
				LucyPartyDraw.SetActive(user == "LucyDraw");
				string text2 = (base.Main_Schema.Get("LucyPartyDraw", includeGame: true) as JValue)?.Value<string>();
				LucyPartyDrawInputfield.text = text2;
				int num = (base.Main_Schema.Get("UseAp", includeGame: true) as JValue)?.Value<int>() ?? 0;
				UseApInputfield.text = num.ToString();
				ParticleInputfield.text = (base.Main_Schema.Get("Particle", includeGame: true) as JValue)?.Value<string>();
				if (ParticleInputfield.text.IsNullOrEmpty())
				{
					ParticleChange("Particle/impact");
				}
				RareToggle.isOn = (base.Main_Schema.Get("Rare", includeGame: true) as JValue)?.Value<bool>() ?? false;
				Target_Dropdown.ClearOptions();
				Target_Dropdown.AddOptions(Target_Dictionary_ForSkill.Values.ToList());
				int num2 = -1;
				string target = (base.Main_Schema.Get("Target", includeGame: true) as JValue)?.Value<string>();
				if (target != null && Target_Dictionary_ForSkill.ContainsKey(target))
				{
					num2 = Target_Dropdown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == Target_Dictionary_ForSkill[target]);
				}
				Target_Dropdown.value = num2;
				if (num2 == -1)
				{
					TargetChange(0);
				}
			}
			LoadSkill_MainInputfield.text = "";
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void LoadButtonClick()
	{
		Load(LoadSkill_MainInputfield.text);
	}

	public void LoadSkill_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Skill", GDESchemaKeys.Skill, delegate(string s)
		{
			LoadSkill_MainInputfield.text = s;
		});
	}

	public void NameChange(string NewName)
	{
		ChangeField("Name", NewName);
	}

	public void NameDelete()
	{
		DeleteField("Name");
	}

	public void DescriptionChange(string NewDescription)
	{
		ChangeField("Description", NewDescription);
	}

	public void DescriptionDelete()
	{
		DeleteField("Description");
	}

	public void CategoryChange(int index)
	{
		string text = CategoryDropDown.options[index].text;
		ChangeField("Category", text);
		ChangeField("User", "");
		ChangeField("LucyPartyDraw", "");
	}

	public void CategoryDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Category,User,LucyPartyDraw]?", "", delegate
		{
			base.Main_Schema.Remove("Category");
			base.Main_Schema.Remove("User");
			base.Main_Schema.Remove("LucyPartyDraw");
			UpdateInfo();
		});
	}

	public void User_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("User", GDESchemaKeys.Character, delegate(string s)
		{
			UserInputfield.text = s;
			UserChange(s);
		}, "name", empty_option: true);
	}

	public void UserChange(string NewUser)
	{
		ChangeField("User", NewUser);
	}

	public void UserDelete()
	{
		DeleteField("User");
	}

	public void LucySkillTypeChange(int index)
	{
		string text = LucySkillType_Dropdown.options[index].text;
		string key = LucySkillType_Dictionary.First((KeyValuePair<string, string> kvp) => kvp.Value == text).Key;
		ChangeField("User", key);
		ChangeField("LucyPartyDraw", "");
	}

	public void LucySkillTypeDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [User,LucyPartyDraw]?", "", delegate
		{
			base.Main_Schema.Remove("User");
			base.Main_Schema.Remove("LucyPartyDraw");
			UpdateInfo();
		});
	}

	public void LucyPartyDraw_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("LucyPartyDraw", GDESchemaKeys.Character, delegate(string s)
		{
			LucyPartyDrawInputfield.text = s;
			LucyPartyDrawChange(s);
		}, "name", empty_option: true);
	}

	public void LucyPartyDrawChange(string NewLucyPartyDraw)
	{
		ChangeField("LucyPartyDraw", NewLucyPartyDraw);
	}

	public void LucyPartyDrawDelete()
	{
		DeleteField("LucyPartyDraw");
	}

	public void UseApChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("UseAp", result);
		}
	}

	public void UseApDelete()
	{
		DeleteField("UseAp");
	}

	public void RareChange(bool NewRare)
	{
		ChangeField("Rare", NewRare);
	}

	public void RareDelete()
	{
		DeleteField("Rare");
	}

	public void TargetChange(int index)
	{
		string text = Target_Dropdown.options[index].text;
		string key = Target_Dictionary_ForSkill.First((KeyValuePair<string, string> kvp) => kvp.Value == text).Key;
		ChangeField("Target", key);
	}

	public void TargetDelete()
	{
		DeleteField("Target");
	}

	public void Particle_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Particle of Skill", GDESchemaKeys.Skill, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "Particle")?.Value<string>());
			ParticleInputfield.text = text;
			ParticleChange(text);
		}, "Name", empty_option: false, null_option: false, onlygame: true);
	}

	public void ParticleChange(string NewParticle)
	{
		ChangeField("Particle", NewParticle);
	}

	public void ParticleDelete()
	{
		DeleteField("Particle");
	}

	public void ShowParticle()
	{
		ShowParticle(ParticleInputfield.text);
	}

	public void SetCameraActive(bool active)
	{
		ModEditorV2.instance.Content.SetActive(!active);
		if (active)
		{
			ShowParticle();
		}
	}

	public void SwitchCamera()
	{
		SetCameraActive(ModEditorV2.instance.Content.activeSelf);
	}

	public void ShowParticle(string path)
	{
		SpecialCG_Hint.gameObject.SetActive(value: false);
		GameObject gameObject = AddressableLoadManager.Instantiate(path, AddressableLoadManager.ManageType.None, ParticleTarget.transform.parent);
		if (!(gameObject != null))
		{
			return;
		}
		float dead = 3f;
		List<Vector3> list = new List<Vector3>();
		SkillParticle component = gameObject.GetComponent<SkillParticle>();
		if (component != null)
		{
			if (component.IsSpacialCG)
			{
				SpecialCG_Hint.gameObject.SetActive(value: true);
				component.IsSpacialCG = false;
				if (!component.ForceDelayWaitTimealsoNoCG)
				{
					component.ForceDelayWaitTime = 0f;
				}
				if (component.SpacialCGCam != null)
				{
					UnityEngine.Object.Destroy(component.SpacialCGCam);
					Camera[] componentsInChildren = component.SpacialCGCam.GetComponentsInChildren<Camera>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].enabled = false;
					}
				}
				foreach (GameObject item in component.SpacialCGMainCharacter)
				{
					UnityEngine.Object.Destroy(item);
				}
				if (component.IsUsingMainCam)
				{
					component.IsUsingMainCam = false;
				}
			}
			component.transform.position = ParticleTarget.Center.position;
			if (component.GroundOut)
			{
				component.transform.position = ParticleTarget.UI.position;
			}
			if (component.HeadOut)
			{
				component.transform.position = ParticleTarget.Head.position;
			}
			dead = component.Deadtime;
			list.AddRange(component.SpacialCG_ShakeCam);
			UnityEngine.Object.Destroy(component);
		}
		gameObject.AddComponent<ModEditorSkillParticle>().Init(dead, list);
	}
}
