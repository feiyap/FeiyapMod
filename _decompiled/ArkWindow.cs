using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArkWindow : ReplayBase
{
	public Animator BtnAni;

	public TextMeshProUGUI MemoryDataText;

	private string MemoryText;

	public RectTransform PlayBtn;

	private void Start()
	{
		MemoryText = ScriptLocalization.UI_StoryReplay_ArkWindow.LoopSystemDesc;
		int num = 0;
		if (SaveManager.NowData.unlockList.UnlockCharacter.Contains(GDEItemKeys.Character_Leryn))
		{
			num++;
		}
		if (SaveManager.NowData.storydata.LucyWakeUp)
		{
			num++;
		}
		MemoryDataText.text = string.Format(MemoryText, (5 + num).ToString());
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = 1,
			TargetType = typeof(Button),
			LayoutType = typeof(ArkWindow),
			UseBox = false,
			CanChangeLayout = false
		};
		padLayout.Targets.Add(PlayBtn);
		Layouts.Add("ButtonLayout", padLayout);
		if (GamepadManager.IsLayoutMode)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(padLayout);
		}
	}

	public void BtnClick()
	{
		BtnAni.SetTrigger("Click");
		MasterAudio.PlaySound("ArkSystemError");
	}
}
