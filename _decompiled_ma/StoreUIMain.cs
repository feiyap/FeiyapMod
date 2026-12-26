using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class StoreUIMain : UI
{
	public Transform MainMenuButtons;

	public Animator MainAni;

	public GameObject BuyUI;

	public GameObject LabUI;

	public GameObject IdentifyUI;

	public SelectButtons ButtonsUI;

	public List<ItemBase> SellItems;

	public FieldStore MainStore;

	public bool FieldStore;

	public bool LabStart;

	public bool Lab;

	public Sprite LabImage;

	public Sprite Lab_Noglass;

	public Image BackNPCImage;

	public GameObject ButtonObj;

	public override void Start()
	{
		base.Start();
		GameObject gameObject = UIManager.InstantiateActive(ButtonObj);
		gameObject.transform.position = MainMenuButtons.position;
		gameObject.transform.localPosition += new Vector3(-140f, 0f);
		ButtonsUI = gameObject.GetComponent<SelectButtons>();
		List<ButtonData> list = new List<ButtonData>();
		if (FieldStore)
		{
			list = FieldStoreButtons();
		}
		if (LabStart)
		{
			list = LabStartButtons();
		}
		else if (MainStore == null)
		{
			list = SpecialStoreButtons();
		}
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object.Leave;
		list.Add(buttonData);
		MainAni.Play("Main_Open");
		gameObject.GetComponent<SelectButtons>().Init(list);
		gameObject.GetComponent<SelectButtons>().ClickNoCancel = true;
	}

	public List<ButtonData> FieldStoreButtons()
	{
		List<ButtonData> list = new List<ButtonData>();
		ButtonData item = new ButtonData
		{
			Text = ScriptLocalization.UI_Store.Buy,
			call = delegate
			{
				GameObject obj = UIManager.InstantiateActive(BuyUI);
				MainAni.Play("Main_Close");
				obj.GetComponent<BuyWindow>().Init(SellItems);
			}
		};
		ButtonData item2 = new ButtonData
		{
			Text = ScriptLocalization.UI_Store.IdentifyTab,
			call = delegate
			{
				GameObject obj = UIManager.InstantiateActive(IdentifyUI);
				MainAni.Play("Main_Close");
				obj.GetComponent<StoreIdentifyUI>().Init();
			}
		};
		list.Add(item);
		list.Add(item2);
		return list;
	}

	public List<ButtonData> SpecialStoreButtons()
	{
		return new List<ButtonData>
		{
			new ButtonData
			{
				Text = ScriptLocalization.UI_Store.Buy,
				call = delegate
				{
					GameObject obj = UIManager.InstantiateActive(BuyUI);
					MainAni.Play("Main_Close");
					obj.GetComponent<BuyWindow>().Init(SellItems);
				}
			}
		};
	}

	public List<ButtonData> LabStartButtons()
	{
		return new List<ButtonData>
		{
			new ButtonData
			{
				Text = ScriptLocalization.UI_Store.Lab,
				call = delegate
				{
					UIManager.InstantiateActive(LabUI);
					MainAni.Play("Main_Close");
				}
			}
		};
	}

	public void Init(List<ItemBase> Items)
	{
		SellItems = Items;
		if (LabStart || Lab)
		{
			if (SaveManager.NowData.GameOptions.DeleteGlasses)
			{
				BackNPCImage.sprite = Lab_Noglass;
			}
			else
			{
				BackNPCImage.sprite = LabImage;
			}
		}
	}

	private void Update()
	{
		if (UIManager.NowActiveUI == this)
		{
			MainAni.Play("Main_Close");
			MainAni.SetBool("Back", value: true);
			if (FieldStore)
			{
				FieldSystem.instance.CamChange(Mode: false);
			}
		}
	}

	public override void Delete()
	{
	}

	public void BuyBtn()
	{
		GameObject obj = UIManager.InstantiateActive(BuyUI);
		MainAni.Play("Main_Close");
		obj.GetComponent<BuyWindow>().Init(SellItems);
	}

	public void IdenBtn()
	{
		GameObject obj = UIManager.InstantiateActive(IdentifyUI);
		MainAni.Play("Main_Close");
		obj.GetComponent<StoreIdentifyUI>().Init();
	}
}
