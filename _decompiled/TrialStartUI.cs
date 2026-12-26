using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrialStartUI : UI
{
	public Image IconImage;

	public List<Sprite> IconSprites;

	public TextMeshProUGUI Title;

	public TextMeshProUGUI Desc;

	public CanvasGroup alpha;

	public IEnumerator Init(PassiveBase main)
	{
		BattleSystem.instance.ListWait = true;
		GetComponent<Animator>().enabled = false;
		alpha.alpha = 0f;
		if (main is EventBattle_TrialofStrength)
		{
			IconImage.sprite = IconSprites[0];
			Title.text = ScriptLocalization.UI_RandomEventUI_Trial.TrialofStrength;
			Desc.text = ScriptLocalization.UI_RandomEventUI_Trial.StrengthStart;
		}
		if (main is EventBattle_TrialofTime)
		{
			IconImage.sprite = IconSprites[1];
			Title.text = ScriptLocalization.UI_RandomEventUI_Trial.TrialofTime;
			Desc.text = ScriptLocalization.UI_RandomEventUI_Trial.TimeStart;
		}
		if (main is EventBattle_TrialofBrave)
		{
			IconImage.sprite = IconSprites[3];
			Title.text = ScriptLocalization.UI_RandomEventUI_Trial.TrialofBrave;
			Desc.text = ScriptLocalization.UI_RandomEventUI_Trial.BraveStart;
		}
		GetComponent<Animator>().enabled = true;
		GetComponent<Animator>().Play("On");
		yield return new WaitForSeconds(0.5f);
		GetComponent<Animator>().Play("Move");
		yield return new WaitForSeconds(2f);
		GetComponent<Animator>().Play("Off");
		yield return new WaitForSeconds(0.5f);
		BattleSystem.instance.ListWait = false;
		SelfDestroy();
	}
}
