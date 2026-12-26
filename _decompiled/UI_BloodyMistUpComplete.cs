using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_BloodyMistUpComplete : UI
{
	public CampUI Main;

	public TextMeshProUGUI AdvantageText;

	public TextMeshProUGUI PenaltyText;

	public int Level;

	public GameObject PressAnyKey;

	private bool On;

	public Image LevelNumImage;

	public Image IconImage;

	public List<Sprite> BMistLevelSprites = new List<Sprite>();

	public List<Sprite> BMistSprites = new List<Sprite>();

	public Action CloseAction;

	private new void Start()
	{
		GetComponent<CanvasGroup>().DOFade(1f, 0.5f);
		Main.MainCampScript.BMist = true;
		LevelNumImage.sprite = BMistLevelSprites[Level];
		IconImage.sprite = BMistSprites[Level];
		LevelNumImage.SetNativeSize();
		IconImage.SetNativeSize();
		StartCoroutine(Co_On());
	}

	private IEnumerator Co_On()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		PressAnyKey.GetComponent<CanvasGroup>().DOFade(1f, 0.5f).SetLoops(-1, LoopType.Yoyo);
		On = true;
	}

	private void Update()
	{
		ToolTipWindow.ToolTipDestroy();
		GamepadManager.LayoutStop = true;
		if (!On)
		{
			return;
		}
		if (Input.anyKeyDown)
		{
			On = false;
			GetComponent<CanvasGroup>().DOFade(0f, 0.5f).OnComplete(delegate
			{
				if (CloseAction != null)
				{
					CloseAction?.Invoke();
					SelfDestroy();
				}
				else
				{
					Main.CampUIOn();
					SelfDestroy();
				}
			});
		}
		else
		{
			if (!Input.GetKeyDown(GamepadManager.XBOX_A_KEY) && !Input.GetKeyDown(GamepadManager.XBOX_X_KEY) && !Input.GetKeyDown(GamepadManager.XBOX_B_KEY) && !Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
			{
				return;
			}
			On = false;
			GetComponent<CanvasGroup>().DOFade(0f, 0.5f).OnComplete(delegate
			{
				if (CloseAction != null)
				{
					CloseAction?.Invoke();
					SelfDestroy();
				}
				else
				{
					Main.CampUIOn();
					SelfDestroy();
				}
			});
		}
	}

	public override void SelfDestroy()
	{
		GamepadManager.LayoutStop = false;
		PartyInventory.Ins.PassiveLayoutUpdate = true;
		base.SelfDestroy();
	}
}
