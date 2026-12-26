using System.Collections;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_FreeModeNotice : UI
{
	public TextMeshProUGUI TMP_Desc;

	public Button Btn_Apply;

	public Animation MyAni;

	private new IEnumerator Start()
	{
		base.Start();
		TMP_Desc.text = ScriptLocalization.UI_Notice.NormalEndingAfter_1;
		Btn_Apply.interactable = false;
		yield return new WaitForSeconds(2f);
		Btn_Apply.interactable = true;
		bool isApply = false;
		Btn_Apply.onClick.AddListener(delegate
		{
			isApply = true;
		});
		yield return new WaitUntil(() => isApply);
		Btn_Apply.interactable = false;
		isApply = false;
		MyAni.Rewind();
		MyAni.Play();
		TMP_Desc.text = ScriptLocalization.UI_Notice.NormalEndingAfter_2;
		yield return new WaitForSeconds(2f);
		Btn_Apply.interactable = true;
		SaveManager.NowData.storydata.IsNormalEndingAfterNotice = true;
		Btn_Apply.onClick.RemoveAllListeners();
		Btn_Apply.onClick.AddListener(delegate
		{
			SelfDestroy();
		});
	}
}
