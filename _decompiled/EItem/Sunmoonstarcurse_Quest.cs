using GameDataEditor;

namespace EItem;

public class Sunmoonstarcurse_Quest : EquipBase, IP_BattleEnd
{
	public int Stack;

	public override void Init()
	{
		base.Init();
		PlusStat.hit = 10f;
		PlusStat.dod = 10f;
		PlusStat.DeadImmune = 45;
	}

	public void BattleEnd()
	{
		if (BattleSystem.instance != null && BattleSystem.instance.BossBattle)
		{
			Stack++;
		}
		if (Stack >= 3)
		{
			PlayData.TSavedata.SunMoonStarQuest++;
			ItemBase item = ItemBase.GetItem(PlayData.GetEquipRandom(3));
			while (MyChar.Equip.Find((ItemBase a) => a != null && a.itemkey == item.itemkey) != null)
			{
			}
			for (int num = 0; num < MyChar.Equip.Count; num++)
			{
				if (MyChar.Equip[num] != null && MyChar.Equip[num] == MyItem)
				{
					MyChar.Equip[num] = item;
					break;
				}
			}
		}
		if (PlayData.TSavedata.SunMoonStarQuest >= 3)
		{
			SaveManager.NowData.StoreQuestClear = true;
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Sunmoonstarcurse, codeunlock: false);
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Twins_Blue, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_TW_Blue, igdifficulty: true, character: true);
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Twins_Red, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_TW_Red, igdifficulty: true, character: true);
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Stack.ToString());
	}
}
