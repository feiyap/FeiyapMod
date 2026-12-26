using System.Collections;
using GameDataEditor;
using TMPro;
using UnityEngine.UI;

public class UI_TrialResult : UI
{
	public delegate IEnumerator TrialEnd();

	public Image TrialIcon;

	public TextMeshProUGUI Title;

	public TextMeshProUGUI Desc;

	public TextMeshProUGUI TrialCondition;

	public TextMeshProUGUI Result;

	private GDERandomEventData EventData;

	public Button MyBtn;

	public TrialEnd TrialDelegate;

	public void Init(string MainDataKey, TrialEnd del)
	{
		EventData = new GDERandomEventData(MainDataKey);
		TrialDelegate = del;
		Title.text = EventData.Name;
		Desc.text = EventData.Desc;
		_ = EventData.Key == GDEItemKeys.RandomEvent_RE_TrialofStrength;
		_ = EventData.Key == GDEItemKeys.RandomEvent_RE_TrialofTime;
		_ = EventData.Key == GDEItemKeys.RandomEvent_RE_TrialofBrave;
	}

	public void ApplyBtn()
	{
		MyBtn.interactable = false;
		BattleSystem.DelayInput(TrialDelegate());
	}
}
