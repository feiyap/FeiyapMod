using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArkItemView : MonoBehaviour
{
	public Image Icon;

	public TextMeshProUGUI Name;

	public Item_Passive Item;

	public TextMeshProUGUI StackNum;

	public Image ShinyEffectImage;

	public Animator ShinyEffectAni;

	public GameObject TempItemIconObj;

	private Color DeactiveColor = new Color(1f, 1f, 1f, 0.2f);

	private Color ActiveColor = new Color(1f, 1f, 1f, 1f);

	private void Start()
	{
	}

	public void Init(Item_Passive _Item)
	{
		Item = _Item;
		Name.text = "<b>" + Item.GetName + "</b>";
		Icon.sprite = Item.GetSprite;
		if (Item != null && ShinyEffectImage != null)
		{
			ShinyEffectImage.sprite = Item.GetSprite;
		}
		if (_Item.ItemScript is PassiveItemBase)
		{
			(_Item.ItemScript as PassiveItemBase).MyArkitemview = this;
		}
		TempItemIconObj.SetActive(_Item.IsBattleTempItem);
	}

	private void Update()
	{
		if (Item.IsUseStack && !Item.HideStackNum)
		{
			StackNum.gameObject.SetActive(value: true);
			StackNum.text = Item.UseStackNum.ToString();
		}
		else
		{
			StackNum.gameObject.SetActive(value: false);
			StackNum.text = Item.UseStackNum.ToString();
		}
		if (Item == null)
		{
			return;
		}
		if (BattleSystem.instance != null)
		{
			if (Item.ItemScript is PassiveItemBase)
			{
				if ((Item.ItemScript as PassiveItemBase).NoBattleRelic)
				{
					Icon.color = DeactiveColor;
				}
				else if ((Item.ItemScript as PassiveItemBase).Deactiveitem)
				{
					Icon.color = DeactiveColor;
				}
				else
				{
					Icon.color = ActiveColor;
				}
			}
		}
		else if (Item.Deactivateinfield)
		{
			Icon.color = DeactiveColor;
		}
		else
		{
			Icon.color = ActiveColor;
		}
	}

	public void OnPointerEnter()
	{
		ToolTipWindow.itemTooltip(base.transform, Item);
	}

	public void OnPointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
	}

	public void ShinyEffect()
	{
	}
}
