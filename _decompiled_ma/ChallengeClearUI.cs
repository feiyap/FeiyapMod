using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeClearUI : UI
{
	public Image ChallengeIcon;

	public TextMeshProUGUI ChallengeName;

	public GameObject ClearIcon;

	public Sprite NormalClearIcon;

	public Sprite ExpertClearIcon;

	public Button ApplyBtn;

	public AnimationCurve IconCurve;

	public GameObject RewardTooltipObj;

	public InventoryManager RewardInven;

	private List<ItemBase> Reward = new List<ItemBase>();

	public List<TextMeshProUGUI> RewardName;

	private GDESpecialRuleData ChallengeData;

	public RectTransform Window;

	public void Init(string key, EClear clear)
	{
		Init(new GDESpecialRuleData(key), clear);
	}

	public void Init(GDESpecialRuleData data, EClear clear)
	{
		AddressableLoadManager.LoadAsyncAction(data.Icon_Path, AddressableLoadManager.ManageType.Stage, ChallengeIcon);
		ChallengeName.text = data.Name;
		ChallengeData = data;
		RewardInven.SlotClear();
		Reward.Clear();
		for (int i = 0; i < data.Reward.Count; i++)
		{
			string key = data.Reward[i];
			if (data.Reward[i].Contains("S_"))
			{
				key = "SkillBookLucy";
			}
			Reward.Add(ItemBase.GetItem(key, data.RewardCount[i]));
		}
		RewardInven.CreateInven(Reward);
		List<string> reward = data.Reward;
		for (int j = 0; j < reward.Count; j++)
		{
			RewardName[j].gameObject.SetActive(value: true);
			if (reward[j].Contains("S_"))
			{
				RewardInven.transform.GetChild(j).GetComponent<ItemSlot>().enabled = false;
				Challenge_RewardTooltip component = Object.Instantiate(RewardTooltipObj, RewardInven.transform.GetChild(j)).GetComponent<Challenge_RewardTooltip>();
				component.key = reward[j];
				component.parentTr = RewardInven.transform.GetChild(j);
				component.gameObject.SetActive(value: true);
				RewardName[j].text = Skill.TempSkill(reward[j], PlayData.BattleLucy, PlayData.TempBattleTeam).MySkill.Name;
			}
			else
			{
				RewardName[j].text = Reward[j].GetName;
			}
		}
		for (int k = 0; k < data.Reward.Count; k++)
		{
			if (data.Reward[k] == "TimeMoney")
			{
				SaveManager.NowData.TimeMoney += ChallengeData.RewardCount[k];
				continue;
			}
			if (data.Reward[k].Contains("S_") && !SaveManager.NowData.unlockList.SkillPreView.Contains(data.Reward[k]))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(data.Reward[k]);
			}
			if (!SaveManager.NowData.unlockList.UnlockItems.Contains(data.Reward[k]))
			{
				SaveManager.NowData.unlockList.UnlockItems.Add(data.Reward[k]);
			}
		}
		UIManager.inst.StartCoroutine(Co_InitAni(data, clear));
	}

	private IEnumerator Co_InitAni(GDESpecialRuleData data, EClear clear)
	{
		yield return new WaitUntil(() => base.gameObject.activeSelf);
		Window.localScale = Vector3.zero;
		Window.DOScale(1f, 0.15f);
		yield return new WaitForSeconds(0.15f);
		ApplyBtn.interactable = false;
		switch (clear)
		{
		case EClear.Normal:
			ClearIcon.GetComponent<Image>().sprite = NormalClearIcon;
			if (!SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Normal.Contains(data.Key))
			{
				SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Normal.Add(data.Key);
			}
			break;
		case EClear.Expert:
			ClearIcon.GetComponent<Image>().sprite = ExpertClearIcon;
			if (!SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Expert.Contains(data.Key))
			{
				SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Expert.Add(data.Key);
			}
			break;
		}
		yield return new WaitForSeconds(1.5f);
		ClearIcon.GetComponent<RectTransform>().localScale = new Vector3(3f, 3f, 3f);
		ClearIcon.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
		ClearIcon.SetActive(value: true);
		ChallengeIcon.DOFade(0.15f, 0.7f);
		ClearIcon.GetComponent<RectTransform>().DOScale(1f, 0.7f).SetEase(IconCurve)
			.OnComplete(delegate
			{
				ApplyBtn.interactable = true;
			});
		yield return new WaitForSeconds(0.3f);
		ClearIcon.GetComponent<Image>().DOFade(1f, 0.4f);
	}

	public override void Delete()
	{
		base.Delete();
	}
}
