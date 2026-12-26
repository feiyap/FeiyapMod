using DarkTonic.MasterAudio;
using TileTypes;
using UnityEngine;

namespace Scrolls;

public class Scroll_Uncurse : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		base.ScrollUse();
		foreach (Character item in PlayData.TSavedata.Party)
		{
			foreach (ItemBase item2 in item.Equip)
			{
				if (item2 != null && (item2 as Item_Equip).IsCurse)
				{
					(item2 as Item_Equip).Curse = new EquipCurse();
				}
			}
		}
		StageSystem.instance.FindHiddenWall();
		if (FieldSystem.instance != null)
		{
			foreach (AllyWindow item3 in FieldSystem.instance.PartyWindow)
			{
				item3.EquipUpdate();
			}
		}
		if (PlayData.TSavedata.StageNum == 2 && !SaveManager.NowData.HiddenHatchFound)
		{
			foreach (Vector2 item4 in MapTile.MapRange(MapTile.VecToCube(StageSystem.instance.PlayerPos), 1, StageSystem.instance.Map.Size))
			{
				for (int i = 0; i < StageSystem.instance.Map.EventTileList.Count; i++)
				{
					if (StageSystem.instance.Map.EventTileList[i].Info.Type is TileTypes.HiddenDoor && StageSystem.instance.Map.EventTileList[i].Pos == item4)
					{
						MasterAudio.PlaySound("SE_FireEffect");
						SaveManager.NowData.HiddenHatchFound = true;
					}
				}
			}
		}
		return true;
	}
}
