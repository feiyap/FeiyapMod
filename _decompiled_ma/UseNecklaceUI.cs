using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UseNecklaceUI : UI
{
	public UseNecklaceInven MyInven;

	public UseNecklace Main;

	public Animator MyAni;

	public bool NecklaceApply;

	public Sprite OnSprite;

	public Button CancelBtn;

	private PadLayout ButtonLayout;

	public override void Start()
	{
		base.Start();
		MyInven.CreateInven(1);
		if (ButtonLayout == null)
		{
			ButtonLayout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(UseNecklaceUI),
				UseBox = false
			};
			ButtonLayout.Targets.Add(CancelBtn.GetComponent<RectTransform>());
			GamepadManager.Add(ButtonLayout);
			GamepadManager.inst.ItemSelectDel = MoveItem;
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
	}

	public void On()
	{
		CancelBtn.gameObject.SetActive(value: false);
		DontDestroy = true;
		PlayData.TSavedata.UseNecklaceOn = true;
		GamepadManager.Remove(ButtonLayout);
		GamepadManager.IsLayoutMode = false;
		MyAni.Play("On");
	}

	public void Apply()
	{
		UIManager.inst.StartCoroutine(Co_Apply());
	}

	private IEnumerator Co_Apply()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
		MyInven.ItemView = true;
		MyInven.NoSlot = true;
		Main.GetComponent<SpriteRenderer>().sprite = OnSprite;
		NecklaceApply = true;
		Main.Main.MasterMapPortal.SetActive(value: true);
		Main.MyEventObj.Useless();
		Main.TalkMarkObj.SetActive(value: false);
		yield return new WaitForSeconds(1f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		SelfDestroy();
	}

	public void ESC()
	{
		if (!DontDestroy)
		{
			SelfDestroy();
		}
	}

	private void MoveItem(ItemBase item)
	{
		if (!MyInven.OnDropSlot(item))
		{
			PartyInventory.InvenM.DelItem(item);
			List<ItemBase> list = new List<ItemBase>();
			list.Add(item);
			MyInven.CreateInven(list);
			On();
		}
	}
}
