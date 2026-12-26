using UnityEngine;

public class HopeModeLevelDown : MonoBehaviour
{
	private PadLayout layout;

	public RectTransform ApplyBtn;

	public RectTransform CancelBtn;

	private void Start()
	{
		if (layout == null)
		{
			layout = new PadLayout
			{
				Index = GamepadManager.LayoutMax,
				ColumnNum = 2,
				LayoutType = typeof(HopeModeLevelDown),
				TargetType = typeof(ButtonHighliteV2),
				CanChangeLayout = false,
				UseBox = false
			};
			layout.Targets.Add(ApplyBtn);
			layout.Targets.Add(CancelBtn);
			GamepadManager.Add(layout);
			if (GamepadManager.IsPad)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(layout, IndexChange: true);
			}
		}
	}

	private void Update()
	{
		if (GamepadManager.IsPad && GamepadManager.Get() != layout)
		{
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
	}

	public void LevelDown()
	{
		PlayData.TSavedata.HopeModeLevel--;
		Delete();
	}

	public void Delete()
	{
		GamepadManager.Remove(layout);
		GamepadManager.ChangeLayout(PartyInventory.Ins.PassiveLayout);
		GetComponent<UI>().SelfDestroy();
	}
}
