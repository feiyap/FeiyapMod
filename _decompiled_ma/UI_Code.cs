using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;

public class UI_Code : UI
{
	public TMP_InputField TextInput;

	public Transform ConfirmButton;

	private new void Start()
	{
	}

	private void Update()
	{
	}

	public void Check()
	{
		switch (TextInput.text)
		{
		case "bluegoguma":
			EquipItem("bluegoguma", GDEItemKeys.Item_Equip_SweetPotato);
			break;
		case "winterflake":
			EquipItem("winterflake", GDEItemKeys.Item_Equip_HeartofIceSpirit);
			break;
		case "luckyzzang":
			EquipItem("luckyzzang", GDEItemKeys.Item_Equip_ArmletofGambler);
			break;
		case "godwatch":
			EquipItem("godwatch", GDEItemKeys.Item_Passive_OldHourglass);
			break;
		case "lovefoxxxx":
			EquipItem("lovefoxxxx", GDEItemKeys.Item_Equip_FoxOrb);
			break;
		case "allin":
			EquipItem("allin", GDEItemKeys.Item_Equip_StraightFlush);
			break;
		case "NKMASK!":
			EquipItem("NKMASK!", GDEItemKeys.Item_Equip_HalfMask);
			break;
		case "AI81sLamp":
			EquipItem("AI81sLamp", GDEItemKeys.Item_Passive_MagicLamp);
			break;
		case "QueenHuz":
			UnlockHuz("QueenHuz", GDEItemKeys.Character_Queen);
			break;
		default:
			ToolTipWindow.NewToolTip(ConfirmButton, ScriptLocalization.UI_SmallUI.CodeNull);
			break;
		}
	}

	public void UnlockHuz(string EventKey, string CharacterKey)
	{
		if (!SaveManager.IsUnlock(EventKey, SaveManager.NowData.unlockList.UnlockCharacter))
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Huz, SaveManager.NowData.unlockList.UnlockCharacter, CharacterKey, igdifficulty: true, character: true);
			Delete();
			SaveManager.savemanager.Save();
		}
		else
		{
			ToolTipWindow.NewToolTip(ConfirmButton, ScriptLocalization.UI_SmallUI.CodeIsUnlocked);
		}
	}

	public void EquipItem(string EventKey, string ItemKey)
	{
		if (!SaveManager.IsUnlock(EventKey))
		{
			UnlockWindow.ItemUnlock(ItemKey, codeunlock: true);
			SaveManager.NowData.unlockList.UnlockItems.Add(EventKey);
			SaveManager.NowData.SaveedKey = ItemKey;
			if (!SaveManager.IsUnlock(ItemKey))
			{
				SaveManager.NowData.unlockList.UnlockItems.Add(ItemKey);
			}
			if (!SaveManager.NowData.unlockList.FoundEquip.Contains(ItemKey))
			{
				SaveManager.NowData.unlockList.FoundEquip.Add(ItemKey);
			}
			Delete();
			SaveManager.savemanager.Save();
		}
		else
		{
			ToolTipWindow.NewToolTip(ConfirmButton, ScriptLocalization.UI_SmallUI.CodeIsUnlocked);
		}
	}
}
