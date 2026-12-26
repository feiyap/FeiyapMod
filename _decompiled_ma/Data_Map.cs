using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Data_Map
{
	public List<List<Data_MapTileData>> MapTileInfo = new List<List<Data_MapTileData>>();

	public Vector2 MapSize;

	public string StageDataKey;

	public CampSave CampSaveData;

	public HexMap GeneratorMap_Load(GDEStageData StageData)
	{
		HexMap hexMap = new HexMap();
		hexMap.StageData = StageData;
		hexMap.MapObject = new MapTile[(int)PlayData.TSavedata.Data_StageMapData.MapSize.x, (int)PlayData.TSavedata.Data_StageMapData.MapSize.y];
		for (int i = 0; (float)i < PlayData.TSavedata.Data_StageMapData.MapSize.x; i++)
		{
			for (int j = 0; (float)j < PlayData.TSavedata.Data_StageMapData.MapSize.y; j++)
			{
				hexMap.MapObject[i, j] = new MapTile();
				hexMap.MapObject[i, j].Info = PlayData.TSavedata.Data_StageMapData.MapTileInfo[i][j].MainTileInfo;
				hexMap.MapObject[i, j].MyMap = hexMap;
				hexMap.MapObject[i, j].SaveMapTileData = PlayData.TSavedata.Data_StageMapData.MapTileInfo[i][j];
				if (hexMap.MapObject[i, j].SaveMapTileData.BaseEvent != null)
				{
					hexMap.MapObject[i, j].SaveMapTileData.BaseEvent.Load();
				}
				if (PlayData.TSavedata.Data_StageMapData.MapTileInfo[i][j].IsEventList)
				{
					hexMap.EventTileList.Add(hexMap.MapObject[i, j]);
				}
			}
		}
		return hexMap;
	}

	public void Save()
	{
		if (!(StageSystem.instance != null) || StageSystem.instance.Map == null)
		{
			return;
		}
		StageDataKey = StageSystem.instance.Map.StageData.Key;
		MapSize = StageSystem.instance.Map.Size;
		MapTileInfo = new List<List<Data_MapTileData>>();
		for (int i = 0; (float)i < StageSystem.instance.Map.Size.x; i++)
		{
			MapTileInfo.Add(new List<Data_MapTileData>());
			for (int j = 0; (float)j < StageSystem.instance.Map.Size.y; j++)
			{
				MapTileInfo[i].Add(new Data_MapTileData());
			}
		}
		for (int k = 0; (float)k < StageSystem.instance.Map.Size.x; k++)
		{
			for (int l = 0; (float)l < StageSystem.instance.Map.Size.y; l++)
			{
				MapTileInfo[k][l].MainTileInfo = StageSystem.instance.Map.MapObject[k, l].Info;
				if (StageSystem.instance.minimap.MapImages[k, l] != null)
				{
					MapTileInfo[k][l].MainTileInfo.MiniMap_ObjectOn = StageSystem.instance.minimap.MapImages[k, l].gameObject.activeInHierarchy;
					MapTileInfo[k][l].MainTileInfo.MiniMap_On = StageSystem.instance.minimap.MapImages[k, l].On;
					MapTileInfo[k][l].MainTileInfo.MiniMap_FalseView = StageSystem.instance.minimap.MapImages[k, l].FalseView;
				}
			}
		}
		foreach (MapTile eventTile in StageSystem.instance.Map.EventTileList)
		{
			MapTileInfo[(int)eventTile.Pos.x][(int)eventTile.Pos.y].IsEventList = true;
			if (eventTile.TileEventObject != null && eventTile.TileEventObject.MainBaseEventObject != null && eventTile.TileEventObject.MainBaseEventObject.MainSaveData != null)
			{
				MapTileInfo[(int)eventTile.Pos.x][(int)eventTile.Pos.y].BaseEvent = eventTile.TileEventObject.MainBaseEventObject.MainSaveData;
				MapTileInfo[(int)eventTile.Pos.x][(int)eventTile.Pos.y].BaseEvent.Save();
				MapTileInfo[(int)eventTile.Pos.x][(int)eventTile.Pos.y].BaseEvent.IsUsed = eventTile.TileEventObject.BUseless;
				MapTileInfo[(int)eventTile.Pos.x][(int)eventTile.Pos.y].BaseEvent.EventMonster = eventTile.TileEventObject.Monster;
			}
			if (eventTile.TileEventObject != null && eventTile.TileEventObject.MainBaseEventObject != null && eventTile.TileEventObject.MainBaseEventObject.MainSaveData != null && eventTile.TileEventObject.MainBaseEventObject.MainSaveData is RandomEvent_Changed_Save)
			{
				MapTileInfo[(int)eventTile.Pos.x][(int)eventTile.Pos.y].BaseEvent = eventTile.TileEventObject.MainBaseEventObject.MainSaveData;
				_ = eventTile.TileEventObject.MainBaseEventObject.MainSaveData;
				_ = eventTile.TileEventObject.MainBaseEventObject.MainSaveData;
				eventTile.TileEventObject.MainBaseEventObject.MainSaveData.IsrandomObject = true;
			}
		}
		if (StageSystem.instance.Map.MainCamp != null)
		{
			StageSystem.instance.Map.MainCamp.Save.Save();
			CampSaveData = StageSystem.instance.Map.MainCamp.Save;
		}
		else
		{
			CampSaveData = null;
		}
	}
}
