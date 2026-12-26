using I2.Loc;

public class DeleteSlotPrefab : SaveLoadSlotBase
{
	public SaveSlot MySlot;

	public void Init(SaveSlot s)
	{
		SaveText.text = s.SaveText.text;
		DateText.text = s.DateText.text;
		CraditText.text = s.CraditText.text;
		MySlot = s;
		base.gameObject.SetActive(value: true);
	}

	public void OnPointerClick()
	{
		Main.NowDeleteSlot = this;
		Main.DeleteInfoText.text = string.Format(ScriptLocalization.UI_SaveLoad.SelectDeleteSlotNum, Index + 1);
		Main.ChangeLayout("DeleteBtnLayout");
		Main.DeleteInfoWindow.SetActive(value: true);
	}

	public void OnPointerEnter()
	{
		MainImage.sprite = Main.OverSprite;
	}

	public void OnPointerExit()
	{
		MainImage.sprite = Main.NormalSprite;
	}
}
