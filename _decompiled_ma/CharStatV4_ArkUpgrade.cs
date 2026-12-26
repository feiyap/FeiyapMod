using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class CharStatV4_ArkUpgrade : MonoBehaviour
{
	public Image ItemIcon;

	public SimpleTooltip Tooltip;

	public RectTransform tr;

	public void OnPointerEnter()
	{
		tr.localScale = new Vector3(1.05f, 1.05f, 1.05f);
	}

	public void OnPointerExit()
	{
		tr.localScale = Vector3.one;
	}

	public void Init(GDEArkUpgradeData g)
	{
		if (g.Key == "Neckless1")
		{
			if (SaveManager.IsUnlock("Neckless2") || SaveManager.IsUnlock("Neckless3"))
			{
				base.gameObject.SetActive(value: false);
				return;
			}
		}
		else if (g.Key == "Neckless2" && SaveManager.IsUnlock("Neckless3"))
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		AddressableLoadManager.LoadAsyncAction(g.Icon_Path, AddressableLoadManager.ManageType.None, ItemIcon);
		Tooltip.TooltipString = "<b>" + g.Name + "</b>\n" + g.Desc;
	}
}
