using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class RE_TrialofWisdom : RandomEventBaseScript
{
	public int Button1;

	public int Button2;

	public int Button3;

	public override void EventInit()
	{
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(1);
		list.Add(2);
		list.Add(3);
		list.Add(4);
		list.Add(5);
		list.Add(6);
		list = RandomManager.Shuffle(MainData.Key, list);
		Button1 = list.Dequeue();
		Button2 = list.Dequeue();
		Button3 = list.Dequeue();
	}

	public override void EventOpen()
	{
		ButtonTextChange(0, MyUI.MainEventData.OrderStrings[Button1]);
		ButtonTextChange(1, MyUI.MainEventData.OrderStrings[Button2]);
		ButtonTextChange(2, MyUI.MainEventData.OrderStrings[Button3]);
	}

	public void UiOn(int Number)
	{
		UI_TrialofWisdom component = UIManager.InstantiateActive((GameObject)Resources.Load("Prefebs/SmallUI/UI_TrialofWisdom")).GetComponent<UI_TrialofWisdom>();
		component.QuestNum = Number;
		component.ConditionalText.text = MyUI.MainEventData.OrderStrings[Number];
	}

	public override void UseButton1()
	{
		UiOn(Button1);
	}

	public override void UseButton2()
	{
		UiOn(Button2);
	}

	public override void UseButton3()
	{
		UiOn(Button3);
	}
}
