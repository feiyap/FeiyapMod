using TileTypes;
using UseItem;

namespace Scrolls;

public class Scroll_Teleport : Scroll_UseDefult
{
	public override bool ScrollUse()
	{
		base.ScrollUse();
		if (StageSystem.instance != null && StageSystem.instance.StageData.Key == "Stage4_Camp")
		{
			return true;
		}
		if (FieldSystem.instance.NowMap.MapName == "stage")
		{
			TeleportStone teleportStone = new TeleportStone();
			if (RandomManager.RandomPer(RandomClassKey.ScrollTeleport, 100, 15))
			{
				for (int i = 0; i < StageSystem.instance.Map.EventTileList.Count; i++)
				{
					if (StageSystem.instance.Map.EventTileList[i].Info.Type is HiddenWall)
					{
						teleportStone.Random = true;
						teleportStone.Use(StageSystem.instance.Map.EventTileList[i].Pos);
						return true;
					}
				}
			}
			for (int j = 0; j < 25; j++)
			{
				MapTile mapTile = StageSystem.instance.Map.EventTileList.Random(RandomClassKey.ScrollTeleport);
				if (!(mapTile.Info.Type is Boss) && !(mapTile.Info.Type is MiniBoss) && !(mapTile.Info.Type is Monster) && !(mapTile.Info.Type is HiddenWall))
				{
					teleportStone.Use(mapTile.Pos);
					break;
				}
			}
			for (int k = 0; k < 150; k++)
			{
				MapTile mapTile2 = StageSystem.instance.Map.MapObject[(int)RandomManager.RandomFloat(RandomClassKey.ScrollTeleport, 2f, StageSystem.instance.Map.Size.x - 2f), (int)RandomManager.RandomFloat(RandomClassKey.ScrollTeleport, 2f, StageSystem.instance.Map.Size.y - 2f)];
				if (mapTile2.Info.Type is Road || mapTile2.Info.Type is DebugRoad)
				{
					teleportStone.Use(mapTile2.Pos);
					break;
				}
			}
		}
		return true;
	}
}
