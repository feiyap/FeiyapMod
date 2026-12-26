using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffTooltip : MonoBehaviour
{
	public Image GlowLine;

	public Image BackgroundIcon;

	public GameObject Time;

	public TextMeshProUGUI TimeNum;

	public Text TimeNum2;

	public TextMeshProUGUI Desc;

	public GameObject InfiniteObj;

	public Sprite Debuff_1;

	public Sprite Debuff_2;

	public Sprite HealBox;

	public Sprite Debuff_1_BG;

	public Sprite Debuff_2_BG;

	public Sprite HealBG;

	public Sprite NullSprite;

	public Sprite NullBG;

	public InventoryManager ItemView;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private IEnumerator CautionTimer()
	{
		yield return new WaitForSecondsRealtime(3f);
		if (ToolTipWindow.ToolTip == base.gameObject)
		{
			ToolTipWindow.ToolTipDestroy();
		}
	}

	public void Input(Buff buff, int viewtarget = 0, List<ItemBase> Items = null)
	{
		if (buff.BuffData.Debuff)
		{
			GlowLine.color = Misc.HexColor("FF4E4E");
			if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				GlowLine.color = Misc.HexColor("FFC502");
				BackgroundIcon.gameObject.SetActive(value: true);
				BackgroundIcon.sprite = Debuff_1;
				BackgroundIcon.color = GlowLine.color;
				Time.GetComponent<Image>().sprite = Debuff_1;
				GetComponent<Image>().sprite = Debuff_1_BG;
			}
			else if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				Time.GetComponent<Image>().enabled = true;
				GlowLine.color = Misc.HexColor("C78AFF");
				BackgroundIcon.gameObject.SetActive(value: true);
			}
			else if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				Time.GetComponent<Image>().enabled = true;
				BackgroundIcon.gameObject.SetActive(value: true);
				BackgroundIcon.sprite = Debuff_2;
				Time.GetComponent<Image>().sprite = Debuff_2;
				GetComponent<Image>().sprite = Debuff_2_BG;
			}
			else
			{
				Time.GetComponent<Image>().enabled = true;
				BackgroundIcon.gameObject.SetActive(value: true);
				BackgroundIcon.sprite = NullSprite;
				Time.GetComponent<Image>().sprite = NullSprite;
				GetComponent<Image>().sprite = NullBG;
			}
			BackgroundIcon.color = new Color(GlowLine.color.r, GlowLine.color.g, GlowLine.color.b, 0.2f);
		}
		else
		{
			GlowLine.color = Misc.HexColor("5BFB38");
			BackgroundIcon.gameObject.SetActive(value: false);
			GetComponent<Image>().sprite = HealBG;
			Time.GetComponent<Image>().sprite = HealBox;
		}
		if (buff.TimeUseless)
		{
			TimeNum.gameObject.SetActive(value: false);
			TimeNum2.gameObject.SetActive(value: false);
			InfiniteObj.SetActive(value: true);
		}
		else
		{
			int num = 0;
			foreach (StackBuff item in buff.StackInfo)
			{
				if (num <= item.RemainTime)
				{
					num = item.RemainTime;
				}
			}
			TimeNum.text = num.ToString();
			TimeNum2.text = num.ToString();
			InfiniteObj.SetActive(value: false);
		}
		Desc.text = Buff.BuffDes(buff, viewtarget);
		if (buff.NoShowTimeNum_Tooltip)
		{
			Time.SetActive(value: false);
			TimeNum.gameObject.SetActive(value: false);
			TimeNum2.gameObject.SetActive(value: false);
			InfiniteObj.SetActive(value: false);
		}
		if (buff.CautionView)
		{
			StartCoroutine(CautionTimer());
			buff.CautionView = false;
		}
		if (Items != null && Items.Count != 0)
		{
			Desc.text += SkillToolTip.ColorChange("FFFFFF", "\n" + ScriptLocalization.UI_Tooltip.KillReward);
			ItemView.CreateInven(Items);
			for (int i = 0; i < ItemView.InventoryItems.Count; i++)
			{
				ItemView.Align.transform.GetChild(i).GetComponent<Image>().enabled = false;
			}
			ItemView.gameObject.SetActive(value: true);
		}
	}
}
