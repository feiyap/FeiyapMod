using System.Collections.Generic;
using TMPro;

public class ToggleOption : OptionButton
{
	public List<string> ToggleList = new List<string>();

	public string Desc;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI ToggleString;

	public int NowState;

	public int BeforeState;

	public OptionGen Mainwindow;

	public override void Update()
	{
		if (NowState >= 0 && NowState < ToggleList.Count)
		{
			ToggleString.text = ToggleList[NowState];
		}
		base.Update();
	}

	public void Init(string Names, string Descs, List<string> TList, int Nowset, OptionGen og)
	{
		Name.text = Names;
		Desc = Descs;
		ToggleList = TList;
		NowState = Nowset;
		BeforeState = NowState;
		Mainwindow = og;
	}

	public void Back()
	{
		NowState--;
		if (NowState < 0)
		{
			NowState = ToggleList.Count - 1;
		}
	}

	public void Next()
	{
		NowState++;
		if (NowState >= ToggleList.Count)
		{
			NowState = 0;
		}
	}

	public override void PointerEnter()
	{
		base.PointerEnter();
		Mainwindow.Desc.text = Desc;
	}

	public override void PointerExit()
	{
		base.PointerExit();
		Mainwindow.Desc.text = "";
	}

	public void PadClick()
	{
		if (GamepadManager.IsPad)
		{
			Next();
		}
	}
}
