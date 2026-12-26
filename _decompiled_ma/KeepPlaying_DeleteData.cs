using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class KeepPlaying_DeleteData : MonoBehaviour
{
	public KeepPlayingUI Main;

	public RectTransform ApplyBtn;

	public RectTransform CancelBtn;

	private PadLayout layout;

	private List<PadLayout> PrevLayout = new List<PadLayout>();

	private void Start()
	{
		PrevLayout.AddRange(GamepadManager.GetList());
		GamepadManager.ListClear();
		if (layout == null)
		{
			layout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 2,
				LayoutType = typeof(KeepPlaying_DeleteData),
				TargetType = typeof(ButtonHighliteV2),
				UseBox = false,
				CanChangeLayout = false
			};
			layout.Targets.Add(ApplyBtn);
			layout.Targets.Add(CancelBtn);
		}
		GamepadManager.Add(layout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			ESC();
		}
	}

	public void ESC()
	{
		GamepadManager.GetList().Clear();
		GamepadManager.GetList().AddRange(PrevLayout);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(Next: true);
		Object.Destroy(base.gameObject);
	}

	public void Apply()
	{
		Main.Main.IsKeepPlaying = false;
		Main.Main.StartGameText.text = ScriptLocalization.UI_Main.Start;
		SaveManager.savemanager.TempSave = new TempSaveData();
		SaveManager.DeleteOneSave();
		Main.Main.GameStart();
		Object.Destroy(Main.gameObject);
		ESC();
	}
}
