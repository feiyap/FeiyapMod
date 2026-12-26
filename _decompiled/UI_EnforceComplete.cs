using System.Collections;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_EnforceComplete : UI
{
	public Image SKillImage;

	public TextMeshProUGUI SkillName;

	public TextMeshProUGUI EnforceText;

	public Sprite DefaultSkillSprite;

	public ButtonHighliteV2 ApplyBtn;

	[HideInInspector]
	public CampUI camp;

	public void Init(Skill _skill, string _EnforceText, bool isLock = false)
	{
		string text = CharacterSkinData.GetIllustChangePath(_skill.Master.Info.KeyData, _skill.MySkill.KeyID, 0);
		if (text.IsEmpty())
		{
			text = _skill.Image_Skill;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Character, SKillImage);
		}
		else
		{
			SKillImage.sprite = DefaultSkillSprite;
		}
		SkillName.text = _skill.MySkill.Name;
		EnforceText.text = _EnforceText;
		if (PlayData.SpRuleCheck(typeof(SR_AllRandom)) && isLock)
		{
			(PlayData.TSavedata.SpRule as SR_AllRandom).SkillAdd(_skill.CharinfoSkilldata);
		}
		StartCoroutine(Co_Delay());
	}

	private IEnumerator Co_Delay()
	{
		yield return new WaitForSeconds(0.25f);
		if (GamepadManager.IsPad)
		{
			ApplyBtn.OnPointerEnter(null);
		}
	}

	private void Update()
	{
		GamepadManager.IsLayoutMode = false;
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			SelfDestroy();
		}
	}

	public override void SelfDestroy()
	{
		if (camp != null)
		{
			camp.IsOpen = false;
			camp.CampUIOn();
		}
		base.SelfDestroy();
	}
}
