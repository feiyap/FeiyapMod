using ChronoArkMod.ModData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod;

public class ModCollectionScrollElement : MonoBehaviour
{
	public ModCollectionUI Main;

	public TextMeshProUGUI ModName;

	public TextMeshProUGUI ModID;

	public TextMeshProUGUI ModAuthor;

	public TextMeshProUGUI ModWorkshopID;

	internal ModInfo modInfo;

	public Image Cover;

	public void Set(string modId)
	{
		ModID.text = modId;
		modInfo = ModManager.getModInfo(modId);
		if (modInfo != null)
		{
			ModName.text = modInfo.Title;
			ModName.color = Color.white;
			ModAuthor.text = modInfo.Author;
			ModWorkshopID.text = modInfo.WorkShopId;
			if (modInfo.CoverSprite != null)
			{
				Cover.sprite = modInfo.CoverSprite;
			}
			else
			{
				Cover.sprite = Main.Main.DefaultCover;
			}
		}
		else
		{
			ModName.text = "???";
			ModName.color = Color.red;
			ModAuthor.text = "";
			ModWorkshopID.text = "";
			Cover.sprite = Main.Main.DefaultCover;
		}
	}
}
