using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_MiniGame_Roulette : UI
{
	public RectTransform Bar;

	public RectTransform LED;

	public Animator MyAni;

	public List<GameObject> Effects;

	private List<ItemBase> RewardItems_Normal = new List<ItemBase>();

	private List<ItemBase> RewardItems_Uncommon = new List<ItemBase>();

	private List<ItemBase> RewardItems_Rare = new List<ItemBase>();

	private List<ItemBase> RewardItems_Unique = new List<ItemBase>();

	private List<ItemBase> RewardItems_Legendary = new List<ItemBase>();

	public InventoryManager RewardInven_Normal;

	public InventoryManager RewardInven_Uncommon;

	public InventoryManager RewardInven_Rare;

	public InventoryManager RewardInven_Unique;

	public InventoryManager RewardInven_Legendary;

	public TextMeshProUGUI RewardText;

	public Button StopBtn;

	public bool IsStart;

	public bool IsEnd;

	public int Locate = 1;

	public float t;

	public int n;

	public override void Start()
	{
		base.Start();
		StopBtn.interactable = false;
		MyAni.speed = 1.5f;
		StartCoroutine(StartCo());
	}

	private IEnumerator StartCo()
	{
		yield return new WaitForSeconds(5f);
		IsStart = true;
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			MyAni.speed = 16.5f;
		}
		else
		{
			MyAni.speed = 12f;
		}
		if (Misc.RandomPer(100, 50))
		{
			MyAni.Play("On");
		}
		else
		{
			MyAni.Play("On2");
		}
		yield return new WaitForSeconds(2.5f);
		StopBtn.interactable = true;
		if (GamepadManager.IsPad)
		{
			StopBtn.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		GamepadManager.IsLayoutMode = true;
	}

	private void Update()
	{
		if (!IsStart)
		{
			return;
		}
		t = Bar.localEulerAngles.z;
		n = (int)(t / 15f);
		LED.localEulerAngles = new Vector3(0f, 0f, n * 15 - 60);
		Locate = 24 - n + 1;
		EffectOn();
		if (StopBtn.interactable)
		{
			if (GamepadManager.IsPad)
			{
				StopBtn.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
				GamepadManager.IsLayoutMode = false;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
			{
				SetStart();
			}
		}
	}

	public void Init()
	{
		RewardItems_Normal.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SmallBarrierMachine));
		RewardItems_Uncommon.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb));
		RewardItems_Rare.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
		RewardItems_Unique.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
		RewardItems_Legendary.Add(ItemBase.GetItem(PlayData.GetHighTierReward()));
		RewardInven_Normal.CreateInven(RewardItems_Normal);
		RewardInven_Uncommon.CreateInven(RewardItems_Uncommon);
		RewardInven_Rare.CreateInven(RewardItems_Rare);
		RewardInven_Unique.CreateInven(RewardItems_Unique);
		RewardInven_Legendary.CreateInven(RewardItems_Legendary);
	}

	public void Init(List<ItemBase> items)
	{
		RewardItems_Normal.Add(items[0]);
		RewardItems_Uncommon.Add(items[1]);
		RewardItems_Rare.Add(items[2]);
		RewardItems_Unique.Add(items[3]);
		RewardItems_Legendary.Add(items[4]);
		RewardInven_Normal.CreateInven(RewardItems_Normal);
		RewardInven_Uncommon.CreateInven(RewardItems_Uncommon);
		RewardInven_Rare.CreateInven(RewardItems_Rare);
		RewardInven_Unique.CreateInven(RewardItems_Unique);
		RewardInven_Legendary.CreateInven(RewardItems_Legendary);
	}

	public void SetStart()
	{
		if (IsStart)
		{
			IsStart = false;
			DontDestroy = false;
			StopBtn.interactable = false;
			MyAni.speed = 0f;
			Reward();
			StartCoroutine(DestroyCo());
		}
	}

	private IEnumerator DestroyCo()
	{
		yield return new WaitForSeconds(0.5f);
		MyAni.speed = 1f;
		MyAni.Play("Close");
		yield return new WaitForSeconds(2f);
		SelfDestroy();
	}

	private void EffectOn()
	{
		Locate %= 24;
		if (0 <= Locate && Locate < 4)
		{
			SetEffect(0);
		}
		else if (4 <= Locate && Locate < 10)
		{
			SetEffect(1);
		}
		else if (10 <= Locate && Locate < 15)
		{
			SetEffect(2);
		}
		else if (15 <= Locate && Locate < 19)
		{
			SetEffect(3);
		}
		else if (19 <= Locate && Locate < 22)
		{
			SetEffect(4);
		}
		else if (22 <= Locate && Locate < 24)
		{
			SetEffect(5);
		}
	}

	private void SetEffect(int n)
	{
		for (int i = 0; i < Effects.Count; i++)
		{
			Effects[i].SetActive(value: false);
		}
		Effects[n].SetActive(value: true);
	}

	public void Reward()
	{
		Locate %= 24;
		if (0 <= Locate && Locate < 4)
		{
			RewardText.text = "";
		}
		else if (4 <= Locate && Locate < 10)
		{
			InventoryManager.Reward(RewardItems_Normal);
			RewardText.text = "...";
		}
		else if (10 <= Locate && Locate < 15)
		{
			InventoryManager.Reward(RewardItems_Uncommon);
			RewardText.text = "..";
		}
		else if (15 <= Locate && Locate < 19)
		{
			InventoryManager.Reward(RewardItems_Rare);
			RewardText.text = "!";
		}
		else if (19 <= Locate && Locate < 22)
		{
			InventoryManager.Reward(RewardItems_Unique);
			RewardText.text = "!!";
		}
		else if (22 <= Locate && Locate < 24)
		{
			InventoryManager.Reward(RewardItems_Legendary);
			RewardText.text = "!!!";
		}
	}

	private float CalculAngle()
	{
		return 0f - (float)((int)(Bar.localEulerAngles.z / 15f) * -15);
	}
}
