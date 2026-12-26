using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkinSkillElement : MonoBehaviour
{
	public Transform _tooltipTr;

	public Image _skillImage;

	public TextMeshProUGUI TMP_SkillName;

	public Image _boxImage;

	public Image _checkBoxImage;

	public Sprite _boxNormal;

	public Sprite _boxOver;

	public Sprite _boxClick;

	public Sprite _checkBoxNormal;

	public Sprite _checkBoxOver;

	public Sprite _checkBoxClick;

	[HideInInspector]
	public GDESkillData _data;

	[HideInInspector]
	public SkinSkillSelectWindow Main;

	private bool isSelect => Main._nowSelectSkill == this;

	public void Init(GDESkillData data)
	{
		Init(data.Key);
	}

	public void Init(string key)
	{
		_data = new GDESkillData(key);
		AddressableLoadManager.LoadAsyncAction(_data.Image_1_Path, AddressableLoadManager.ManageType.Stage, _skillImage);
		TMP_SkillName.text = _data.Name;
	}

	public void Over()
	{
		Skill skillData = Skill.TempSkill(_data.Key, PlayData.BattleLucy, PlayData.BattleLucy.MyTeam);
		ToolTipWindow.SkillToolTip(_tooltipTr, skillData, PlayData.BattleLucy, 0, 1, tooltipdestroy: true, ViewSkill: false, ForceManaView: true);
		_boxImage.sprite = _boxOver;
		if (!isSelect)
		{
			_checkBoxImage.sprite = _checkBoxOver;
		}
	}

	public void Exit()
	{
		ToolTipWindow.ToolTipDestroy();
		_boxImage.sprite = _boxNormal;
		if (!isSelect)
		{
			_checkBoxImage.sprite = _checkBoxNormal;
		}
	}

	public void Click()
	{
		Main._nowSelectSkill = this;
		_boxImage.sprite = _boxClick;
		_checkBoxImage.sprite = _checkBoxClick;
		foreach (SkinSkillElement allSkill in Main._allSkills)
		{
			if (!(allSkill == this))
			{
				allSkill.Exit();
			}
		}
	}
}
