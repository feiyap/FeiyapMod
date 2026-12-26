using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class SkinSkillSelectWindow : UI
{
	public SkinSkillElement _skinSkillElement;

	public Transform _align;

	public SkinSkillElement _nowSelectSkill;

	public List<SkinSkillElement> _allSkills = new List<SkinSkillElement>();

	public List<RectTransform> _buttons = new List<RectTransform>();

	public Button Btn_Apply;

	private List<PadLayout> _prevLayouts = new List<PadLayout>();

	private Dictionary<string, PadLayout> Layouts = new Dictionary<string, PadLayout>();

	private int _padIndex;

	public override void Start()
	{
		base.Start();
		SkinSkillElement component = Object.Instantiate(_skinSkillElement, _align).GetComponent<SkinSkillElement>();
		component.Main = this;
		component.Init(GDEItemKeys.Skill_S_Lucy_0);
		_allSkills.Add(component);
		string key = "";
		List<string> dataKeys = new List<string>();
		List<GDECharacter_SkinData> tempSkinList = new List<GDECharacter_SkinData>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character_Skin, out dataKeys);
		dataKeys.ForEach(delegate(string v)
		{
			tempSkinList.Add(new GDECharacter_SkinData(v));
		});
		if (CharacterSkinData.SteamDLCCheck(2780000u))
		{
			foreach (GDECharacter_SkinData item in tempSkinList)
			{
				if (item.LucySkinKey == "Swim_Skin")
				{
					key = item.OnlySkinSkill.Key;
					break;
				}
			}
			SkinSkillElement component2 = Object.Instantiate(_skinSkillElement, _align).GetComponent<SkinSkillElement>();
			component2.Main = this;
			component2.Init(key);
			component2.gameObject.name = "Swim";
			_allSkills.Add(component2);
		}
		if (CharacterSkinData.SteamDLCCheck(3193720u))
		{
			foreach (GDECharacter_SkinData item2 in tempSkinList)
			{
				if (item2.LucySkinKey == "Casino_Skin")
				{
					key = item2.OnlySkinSkill.Key;
					break;
				}
			}
			SkinSkillElement component3 = Object.Instantiate(_skinSkillElement, _align).GetComponent<SkinSkillElement>();
			component3.Main = this;
			component3.Init(key);
			component3.gameObject.name = "Casino";
			_allSkills.Add(component3);
		}
		foreach (SkinSkillElement allSkill in _allSkills)
		{
			if (allSkill._data.Key == SaveManager.NowData._lucyBasicSkillKey)
			{
				allSkill.Click();
				break;
			}
		}
		PadLayoutSetting();
	}

	private void PadLayoutSetting()
	{
		if (GamepadManager.GetList().Count > 0)
		{
			_prevLayouts.AddRange(GamepadManager.GetList());
			GamepadManager.ListClear();
		}
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			LayoutType = typeof(SkinSkillSelectWindow),
			TargetType = typeof(SkinSkillElement),
			UseBox = false,
			OnlyMoveVertical = true
		};
		foreach (SkinSkillElement allSkill in _allSkills)
		{
			padLayout.Targets.Add(allSkill.GetComponent<RectTransform>());
		}
		Layouts.Add("SkillLayout", padLayout);
		PadLayout padLayout2 = new PadLayout
		{
			ColumnNum = 2,
			Index = GamepadManager.LayoutMax,
			LayoutType = typeof(SkinSkillSelectWindow),
			TargetType = typeof(ButtonHighliteV2),
			UseBox = false
		};
		padLayout2.Targets = _buttons;
		Layouts.Add("ButtonLayout", padLayout2);
		GamepadManager.GetList().AddRange(Layouts.Values);
		if (GamepadManager.IsPad)
		{
			StartCoroutine(Co_DelayLayoutChange());
		}
	}

	private IEnumerator Co_DelayLayoutChange()
	{
		yield return new WaitForSeconds(0.2f);
		_padIndex = GamepadManager.GetTargetIndex();
		GamepadManager.SetTargetIndex(0);
		GamepadManager.IsLayoutMode = true;
		GamepadManager.ChangeLayout(Layouts["SkillLayout"]);
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		Btn_Apply.interactable = _nowSelectSkill != null;
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			Apply();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.E)))
		{
			Apply();
		}
	}

	public void Apply()
	{
		SaveManager.NowData._lucyBasicSkillKey = _nowSelectSkill._data.Key;
		ESC();
	}

	public void ESC()
	{
		GamepadManager.ListClear();
		GamepadManager.GetList().AddRange(_prevLayouts);
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(_padIndex);
		}
		base.SelfDestroy();
	}
}
