using System;
using System.Collections.Generic;
using GameDataEditor;
using TileTypes;
using UnityEngine;

public class HexGenerator : MonoBehaviour
{
	public AStar GenAster = new AStar();

	public int LoopCheck;

	public bool Again;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public HexMap Camp(string key)
	{
		HexMap hexMap = new HexMap();
		int num = 7;
		int num2 = 8;
		if (key == GDEItemKeys.Stage_Stage2_Camp && PlayData.TSavedata.StageNum == 3)
		{
			num2 = 12;
		}
		hexMap.StageData = new GDEStageData(key);
		hexMap.MapObject = new MapTile[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				hexMap.MapObject[i, j] = new MapTile();
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				hexMap.MapObject[k, l].Init(new Vector2(k, l), hexMap);
				if (l <= 1 || l >= num2 - 2)
				{
					hexMap.MapObject[k, l].Info.Type = new Border();
				}
				else
				{
					hexMap.MapObject[k, l].Info.Type = new Block();
				}
			}
		}
		for (int m = 3; m < 5; m++)
		{
			for (int n = 0; n < num; n++)
			{
				hexMap.MapObject[n, m].Info.Type = new Road();
			}
		}
		if (key == GDEItemKeys.Stage_Stage2_Camp && PlayData.TSavedata.StageNum == 3)
		{
			hexMap.MapObject[3, 5].Info.Type = new FakeWall();
			hexMap.MapObject[3, 6].Info.Type = new FakeWall();
			hexMap.MapObject[3, 7].Info.Type = new FakeWall();
			hexMap.MapObject[3, 8].Info.Type = new FakeWall();
			hexMap.MapObject[3, 9].Info.Type = new Road();
			hexMap.MapObject[3, 10].Info.Type = new Road();
			hexMap.MapObject[2, 10].Info.Type = new Road();
			hexMap.MapObject[4, 10].Info.Type = new Road();
			hexMap.MapObject[3, 11].Info.Type = new Road();
			hexMap.MapObject[2, 11].Info.Type = new Road();
			hexMap.MapObject[4, 11].Info.Type = new Road();
		}
		AddEventPos(hexMap, new Vector2Int(1, 3), new DemoEvent_Start());
		return hexMap;
	}

	public HexMap CrimsonMap2()
	{
		new TileTypes.Event();
		Start start = new Start();
		new Boss();
		new MiniBoss();
		new Block();
		new BlockEvent();
		new Objective();
		new Monster();
		new ItemEvent();
		new TeleportTile();
		new LightTile();
		new Store();
		new HiddenWall();
		new Redwilder_Camp();
		HexMap Map = new HexMap();
		Map.StageData = new GDEStageData(GDEItemKeys.Stage_Stage_Crimson_2);
		int num = 10;
		int num2 = 10;
		Map.MapObject = new MapTile[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				Map.MapObject[i, j] = new MapTile();
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				Map.MapObject[k, l].Init(new Vector2(k, l), Map);
				if (k <= 1 || k >= num - 2 || l <= 1 || l >= num2 - 2)
				{
					Map.MapObject[k, l].Info.Type = new Border();
				}
				else
				{
					Map.MapObject[k, l].Info.Type = new Block();
				}
			}
		}
		new List<Vector2Int>();
		start.Add(ref Map, new Vector2Int(3, 4));
		Map.MapObject[4, 4].Info.Type = new DebugRoad();
		Map.MapObject[4, 5].Info.Type = new DebugRoad();
		Map.MapObject[4, 6].Info.Type = new DebugRoad();
		Map.MapObject[4, 6].Info.Type = new DebugRoad();
		Map.MapObject[5, 4].Info.Type = new DebugRoad();
		Map.MapObject[5, 5].Info.Type = new DebugRoad();
		Map.MapObject[5, 6].Info.Type = new DebugRoad();
		Map.MapObject[5, 7].Info.Type = new DebugRoad();
		Map.MapObject[6, 4].Info.Type = new DebugRoad();
		Map.MapObject[6, 5].Info.Type = new DebugRoad();
		Map.MapObject[6, 6].Info.Type = new DebugRoad();
		Map.MapObject[6, 7].Info.Type = new DebugRoad();
		Map.MapObject[7, 4].Info.Type = new DebugRoad();
		Map.MapObject[7, 5].Info.Type = new DebugRoad();
		Map.MapObject[7, 6].Info.Type = new DebugRoad();
		Map.MapObject[7, 7].Info.Type = new DebugRoad();
		Map.MapObject[8, 4].Info.Type = new DebugRoad();
		Map.MapObject[8, 5].Info.Type = new DebugRoad();
		Map.MapObject[8, 6].Info.Type = new DebugRoad();
		Map.MapObject[8, 7].Info.Type = new DebugRoad();
		return Map;
	}

	public HexMap CrimsonMap()
	{
		new TileTypes.Event();
		Start start = new Start();
		new Boss();
		MiniBoss miniBoss = new MiniBoss();
		new Block();
		new BlockEvent();
		new Objective();
		Monster monster = new Monster();
		new ItemEvent();
		new TeleportTile();
		new LightTile();
		new Store();
		new HiddenWall();
		Redwilder_Camp redwilder_Camp = new Redwilder_Camp();
		HexMap Map = new HexMap();
		Map.StageData = new GDEStageData(GDEItemKeys.Stage_Stage_Crimson);
		int num = 16;
		int num2 = 10;
		Map.MapObject = new MapTile[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				Map.MapObject[i, j] = new MapTile();
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				Map.MapObject[k, l].Init(new Vector2(k, l), Map);
				if (k <= 1 || k >= num - 2 || l <= 1 || l >= num2 - 2)
				{
					Map.MapObject[k, l].Info.Type = new Border();
				}
				else
				{
					Map.MapObject[k, l].Info.Type = new Block();
				}
			}
		}
		new List<Vector2Int>();
		start.Add(ref Map, new Vector2Int(3, 4));
		Map.MapObject[4, 4].Info.Type = new DebugRoad();
		redwilder_Camp.Add(ref Map, Map.MapObject[5, 4].Pos);
		monster.Add(ref Map, Map.MapObject[6, 4].Pos);
		Map.MapObject[7, 4].Info.Type = new DebugRoad();
		Map.MapObject[8, 4].Info.Type = new DebugRoad();
		Map.MapObject[9, 4].Info.Type = new DebugRoad();
		Map.MapObject[4, 5].Info.Type = new DebugRoad();
		Map.MapObject[7, 5].Info.Type = new DebugRoad();
		Map.MapObject[8, 5].Info.Type = new DebugRoad();
		Map.MapObject[9, 5].Info.Type = new DebugRoad();
		Map.MapObject[10, 5].Info.Type = new DebugRoad();
		monster.Add(ref Map, Map.MapObject[11, 5].Pos);
		Map.MapObject[12, 4].Info.Type = new DebugRoad();
		Map.MapObject[12, 5].Info.Type = new DebugRoad();
		Map.MapObject[13, 4].Info.Type = new DebugRoad();
		Map.MapObject[13, 5].Info.Type = new DebugRoad();
		miniBoss.Add(ref Map, Map.MapObject[13, 5].Pos);
		return Map;
	}

	public HexMap FinalMap()
	{
		new TileTypes.Event();
		Start start = new Start();
		Boss boss = new Boss();
		new MiniBoss();
		new Block();
		new BlockEvent();
		new Objective();
		Monster monster = new Monster();
		new ItemEvent();
		new TeleportTile();
		new LightTile();
		Store store = new Store();
		new HiddenWall();
		HexMap Map = new HexMap();
		Map.StageData = new GDEStageData(GDEItemKeys.Stage_Stage4);
		int num = 30;
		int num2 = 20;
		Map.MapObject = new MapTile[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				Map.MapObject[i, j] = new MapTile();
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				Map.MapObject[k, l].Init(new Vector2(k, l), Map);
				if (k <= 1 || k >= num - 2 || l <= 1 || l >= num2 - 2)
				{
					Map.MapObject[k, l].Info.Type = new Border();
				}
				else
				{
					Map.MapObject[k, l].Info.Type = new Block();
				}
			}
		}
		new List<Vector2Int>();
		start.Add(ref Map, new Vector2Int(3, 10));
		foreach (Vector2 item in MapTile.MapRange(Map.MapObject[7, 10].Cube, 1, Map.Size))
		{
			Map.MapObject[(int)item.x, (int)item.y].Info.Type = new DebugRoad();
		}
		List<Vector2> list = new List<Vector2>();
		Map.MapObject[5, 10].Info.Type = new DebugRoad();
		Map.MapObject[7, 10].NeighborTile(Direction.North).Info.Type = new DebugRoad();
		Map.MapObject[7, 10].NeighborTile(Direction.North).NeighborTile(Direction.North).Info.Type = new DebugRoad();
		monster.Add(ref Map, Map.MapObject[7, 10].NeighborTile(Direction.North).NeighborTile(Direction.North).NeighborTile(Direction.North)
			.Pos);
			Map.MapObject[7, 10].NeighborTile(Direction.North).NeighborTile(Direction.North).NeighborTile(Direction.North)
				.NeighborTile(Direction.NorthEast)
				.Info.Type = new DebugRoad();
			Map.MapObject[7, 10].NeighborTile(Direction.North).NeighborTile(Direction.North).NeighborTile(Direction.North)
				.NeighborTile(Direction.NorthEast)
				.NeighborTile(Direction.NorthEast)
				.Info.Type = new DebugRoad();
			Map.MapObject[7, 10].NeighborTile(Direction.North).NeighborTile(Direction.North).NeighborTile(Direction.North)
				.NeighborTile(Direction.NorthEast)
				.NeighborTile(Direction.NorthEast)
				.NeighborTile(Direction.NorthEast)
				.Info.Type = new DebugRoad();
			list.Add(Map.MapObject[7, 10].NeighborTile(Direction.North).NeighborTile(Direction.North).NeighborTile(Direction.North)
				.NeighborTile(Direction.NorthEast)
				.NeighborTile(Direction.NorthEast)
				.NeighborTile(Direction.NorthEast)
				.Pos);
				Map.MapObject[7, 10].NeighborTile(Direction.South).Info.Type = new DebugRoad();
				Map.MapObject[7, 10].NeighborTile(Direction.South).NeighborTile(Direction.South).Info.Type = new DebugRoad();
				monster.Add(ref Map, Map.MapObject[7, 10].NeighborTile(Direction.South).NeighborTile(Direction.South).NeighborTile(Direction.South)
					.Pos);
					Map.MapObject[7, 10].NeighborTile(Direction.South).NeighborTile(Direction.South).NeighborTile(Direction.South)
						.NeighborTile(Direction.SouthEast)
						.Info.Type = new DebugRoad();
					Map.MapObject[7, 10].NeighborTile(Direction.South).NeighborTile(Direction.South).NeighborTile(Direction.South)
						.NeighborTile(Direction.SouthEast)
						.NeighborTile(Direction.SouthEast)
						.Info.Type = new DebugRoad();
					Map.MapObject[7, 10].NeighborTile(Direction.South).NeighborTile(Direction.South).NeighborTile(Direction.South)
						.NeighborTile(Direction.SouthEast)
						.NeighborTile(Direction.SouthEast)
						.NeighborTile(Direction.SouthEast)
						.Info.Type = new DebugRoad();
					list.Add(Map.MapObject[7, 10].NeighborTile(Direction.South).NeighborTile(Direction.South).NeighborTile(Direction.South)
						.NeighborTile(Direction.SouthEast)
						.NeighborTile(Direction.SouthEast)
						.NeighborTile(Direction.SouthEast)
						.Pos);
						Map.MapObject[7, 10].NeighborTile(Direction.NorthEast).Info.Type = new DebugRoad();
						monster.Add(ref Map, Map.MapObject[7, 10].NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast).Pos);
						Map.MapObject[7, 10].NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast)
							.Info.Type = new DebugRoad();
						Map.MapObject[7, 10].NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast)
							.NeighborTile(Direction.SouthEast)
							.Info.Type = new DebugRoad();
						Map.MapObject[7, 10].NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast)
							.NeighborTile(Direction.SouthEast)
							.NeighborTile(Direction.NorthEast)
							.Info.Type = new DebugRoad();
						list.Add(Map.MapObject[7, 10].NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast).NeighborTile(Direction.NorthEast)
							.NeighborTile(Direction.SouthEast)
							.NeighborTile(Direction.NorthEast)
							.Pos);
							Map.MapObject[7, 10].NeighborTile(Direction.SouthEast).Info.Type = new DebugRoad();
							monster.Add(ref Map, Map.MapObject[7, 10].NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast).Pos);
							Map.MapObject[7, 10].NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast)
								.Info.Type = new DebugRoad();
							Map.MapObject[7, 10].NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast)
								.NeighborTile(Direction.NorthEast)
								.Info.Type = new DebugRoad();
							Map.MapObject[7, 10].NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast)
								.NeighborTile(Direction.NorthEast)
								.NeighborTile(Direction.SouthEast)
								.Info.Type = new DebugRoad();
							list.Add(Map.MapObject[7, 10].NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast).NeighborTile(Direction.SouthEast)
								.NeighborTile(Direction.NorthEast)
								.NeighborTile(Direction.SouthEast)
								.Pos);
								list = RandomManager.Shuffle(RandomClassKey.Map, list);
								TileTypes.Stage6Chest stage6Chest = new TileTypes.Stage6Chest();
								Stage6ChestKey stage6ChestKey = new Stage6ChestKey();
								for (int m = 0; m < list.Count; m++)
								{
									Map.MapObject[(int)(list[m].x - 2f), (int)list[m].y].Info.Type = new DebugRoad();
									switch (m)
									{
									case 0:
									case 1:
										stage6Chest.Add(ref Map, list[m]);
										stage6Chest.EventWall(ref Map, list[m]);
										break;
									case 2:
									{
										Vector2 pos = list[m];
										for (int n = 0; n < 8; n++)
										{
											pos.x += 1f;
											Map.MapObject[(int)pos.x, (int)pos.y].Info.Type = new DebugRoad();
											if (n > 3)
											{
												Map.MapObject[(int)pos.x, (int)pos.y - 1].Info.Type = new DebugRoad();
											}
											if (n > 5)
											{
												Map.MapObject[(int)pos.x, (int)pos.y - 2].Info.Type = new DebugRoad();
											}
										}
										boss.Add(ref Map, pos);
										break;
									}
									}
								}
								stage6ChestKey.Add(ref Map, new Vector2Int(2, 12));
								stage6ChestKey.Add(ref Map, new Vector2Int(3, 12));
								stage6ChestKey.Add(ref Map, new Vector2Int(4, 12));
								store.Add(ref Map, new Vector2Int(6, 12));
								foreach (MapTile eventTile in Map.EventTileList)
								{
									foreach (MapTile eventTile2 in Map.EventTileList)
									{
										if (eventTile != eventTile2 && !Path(eventTile2.Pos, eventTile.Pos, Map))
										{
											PathCreate(eventTile2.Pos, eventTile.Pos, ref Map);
										}
									}
								}
								return Map;
							}

							public HexMap TutorialMap()
							{
								HexMap hexMap = new HexMap();
								hexMap.StageData = new GDEStageData(GDEItemKeys.Stage_StageDemo_Tutorial);
								int num = 28;
								int num2 = 24;
								hexMap.MapObject = new MapTile[num, num2];
								for (int i = 0; i < num; i++)
								{
									for (int j = 0; j < num2; j++)
									{
										hexMap.MapObject[i, j] = new MapTile();
									}
								}
								for (int k = 0; k < num; k++)
								{
									for (int l = 0; l < num2; l++)
									{
										hexMap.MapObject[k, l].Init(new Vector2(k, l), hexMap);
										if (k <= 1 || k >= num - 2 || l <= 1 || l >= num2 - 2)
										{
											hexMap.MapObject[k, l].Info.Type = new Border();
										}
										else
										{
											hexMap.MapObject[k, l].Info.Type = new Block();
										}
									}
								}
								foreach (Vector2Int item in new List<Vector2Int>
								{
									new Vector2Int(24, 18),
									new Vector2Int(23, 18),
									new Vector2Int(22, 18),
									new Vector2Int(21, 18),
									new Vector2Int(20, 18),
									new Vector2Int(19, 18),
									new Vector2Int(18, 18),
									new Vector2Int(17, 18),
									new Vector2Int(16, 18),
									new Vector2Int(15, 18),
									new Vector2Int(14, 18),
									new Vector2Int(24, 17),
									new Vector2Int(23, 17),
									new Vector2Int(22, 17),
									new Vector2Int(21, 17),
									new Vector2Int(20, 17),
									new Vector2Int(19, 17),
									new Vector2Int(18, 17),
									new Vector2Int(17, 17),
									new Vector2Int(16, 17),
									new Vector2Int(15, 17),
									new Vector2Int(14, 17),
									new Vector2Int(24, 14),
									new Vector2Int(24, 13),
									new Vector2Int(24, 11),
									new Vector2Int(24, 10),
									new Vector2Int(23, 13),
									new Vector2Int(23, 12),
									new Vector2Int(23, 11),
									new Vector2Int(22, 14),
									new Vector2Int(22, 12),
									new Vector2Int(21, 11),
									new Vector2Int(20, 11),
									new Vector2Int(19, 10),
									new Vector2Int(18, 10),
									new Vector2Int(17, 10),
									new Vector2Int(16, 7),
									new Vector2Int(15, 11),
									new Vector2Int(14, 13),
									new Vector2Int(14, 12),
									new Vector2Int(14, 11),
									new Vector2Int(14, 7),
									new Vector2Int(13, 7),
									new Vector2Int(13, 11),
									new Vector2Int(13, 10),
									new Vector2Int(13, 6),
									new Vector2Int(12, 11),
									new Vector2Int(12, 8),
									new Vector2Int(12, 6),
									new Vector2Int(11, 10),
									new Vector2Int(11, 7),
									new Vector2Int(11, 5),
									new Vector2Int(10, 10),
									new Vector2Int(10, 8),
									new Vector2Int(10, 5),
									new Vector2Int(9, 9),
									new Vector2Int(9, 8),
									new Vector2Int(9, 5),
									new Vector2Int(9, 4),
									new Vector2Int(8, 10),
									new Vector2Int(8, 9),
									new Vector2Int(8, 8),
									new Vector2Int(8, 6),
									new Vector2Int(8, 5),
									new Vector2Int(8, 4),
									new Vector2Int(7, 5),
									new Vector2Int(7, 4),
									new Vector2Int(6, 5),
									new Vector2Int(4, 3),
									new Vector2Int(3, 2)
								})
								{
									hexMap.MapObject[item.x, item.y].Info.Type = new Road();
								}
								hexMap.MapObject[22, 13].Info.Type = new Road();
								AddEventPos(hexMap, new Vector2Int(15, 18), new DemoEvent_Start());
								Monster monster = new Monster();
								monster.Queue = new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_TutorialEnemy1);
								AddEventPos(hexMap, new Vector2Int(16, 11), monster);
								TileTypes.Event obj = new TileTypes.Event();
								obj.EventObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_O_S_F_Jar);
								obj.PlusReward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, 5));
								AddEventPos(hexMap, new Vector2Int(16, 8), obj);
								Monster monster2 = new Monster();
								monster2.Queue = new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_TutorialEnemy3);
								AddEventPos(hexMap, new Vector2Int(15, 7), monster2);
								TileTypes.Event obj2 = new TileTypes.Event();
								obj2.EventObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_O_S_F_Wagon);
								obj2.PlusReward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 2));
								AddEventPos(hexMap, new Vector2Int(14, 14), obj2);
								hexMap.MapObject[18, 11].Info.Type = new Road();
								AddEventPos(hexMap, new Vector2Int(8, 5), new Boss());
								return hexMap;
							}

							public void AddEventPos(HexMap map, Vector2Int pos, TileType type)
							{
								map.MapObject[pos.x, pos.y].Info.Type = type;
								map.EventTileList.Add(map.MapObject[pos.x, pos.y]);
							}

							public HexMap NullMap(string key)
							{
								HexMap hexMap = new HexMap();
								int num = 6;
								int num2 = 8;
								hexMap.StageData = new GDEStageData(key);
								hexMap.MapObject = new MapTile[num, num2];
								for (int i = 0; i < num; i++)
								{
									for (int j = 0; j < num2; j++)
									{
										hexMap.MapObject[i, j] = new MapTile();
										hexMap.MapObject[i, j].Init(new Vector2(i, j), hexMap);
										hexMap.MapObject[i, j].Info.Type = new Road();
									}
								}
								AddEventPos(hexMap, new Vector2Int(1, 3), new DemoEvent_Start());
								return hexMap;
							}

							public HexMap IntroMap()
							{
								HexMap hexMap = new HexMap();
								hexMap.StageData = new GDEStageData(GDEItemKeys.Stage_Stage_Intro_0);
								int num = 30;
								int num2 = 14;
								hexMap.MapObject = new MapTile[num, num2];
								for (int i = 0; i < num; i++)
								{
									for (int j = 0; j < num2; j++)
									{
										hexMap.MapObject[i, j] = new MapTile();
									}
								}
								for (int k = 0; k < num; k++)
								{
									for (int l = 0; l < num2; l++)
									{
										hexMap.MapObject[k, l].Init(new Vector2(k, l), hexMap);
										if (k <= 1 || k >= num - 2 || l <= 1 || l >= num2 - 2)
										{
											hexMap.MapObject[k, l].Info.Type = new Border();
										}
										else
										{
											hexMap.MapObject[k, l].Info.Type = new Block();
										}
									}
								}
								List<Vector2Int> list = new List<Vector2Int>();
								for (int m = 3; m < 27; m++)
								{
									list.Add(new Vector2Int(m, 7));
								}
								for (int n = 3; n < 27; n++)
								{
									list.Add(new Vector2Int(n, 6));
								}
								foreach (Vector2Int item in list)
								{
									hexMap.MapObject[item.x, item.y].Info.Type = new Road();
								}
								AddEventPos(hexMap, new Vector2Int(4, 7), new DemoEvent_Start());
								return hexMap;
							}

							public HexMap IntroMap2()
							{
								HexMap hexMap = new HexMap();
								hexMap.StageData = new GDEStageData(GDEItemKeys.Stage_Stage_Intro_1);
								int num = 18;
								int num2 = 14;
								hexMap.MapObject = new MapTile[num, num2];
								for (int i = 0; i < num; i++)
								{
									for (int j = 0; j < num2; j++)
									{
										hexMap.MapObject[i, j] = new MapTile();
									}
								}
								for (int k = 0; k < num; k++)
								{
									for (int l = 0; l < num2; l++)
									{
										hexMap.MapObject[k, l].Init(new Vector2(k, l), hexMap);
										if (k <= 1 || k >= num - 2 || l <= 1 || l >= num2 - 2)
										{
											hexMap.MapObject[k, l].Info.Type = new Border();
										}
										else
										{
											hexMap.MapObject[k, l].Info.Type = new Block();
										}
									}
								}
								List<Vector2Int> list = new List<Vector2Int>();
								for (int m = 3; m < 14; m++)
								{
									list.Add(new Vector2Int(m, 7));
								}
								for (int n = 3; n < 14; n++)
								{
									list.Add(new Vector2Int(n, 6));
								}
								list.Add(new Vector2Int(10, 8));
								foreach (Vector2Int item in list)
								{
									hexMap.MapObject[item.x, item.y].Info.Type = new Road();
								}
								AddEventPos(hexMap, new Vector2Int(4, 7), new DemoEvent_Start());
								return hexMap;
							}

							public HexMap LucyStoryMap1()
							{
								HexMap hexMap = new HexMap();
								hexMap.StageData = new GDEStageData(GDEItemKeys.Stage_Stage_LucyStory1);
								int num = 18;
								int num2 = 14;
								hexMap.MapObject = new MapTile[num, num2];
								for (int i = 0; i < num; i++)
								{
									for (int j = 0; j < num2; j++)
									{
										hexMap.MapObject[i, j] = new MapTile();
									}
								}
								for (int k = 0; k < num; k++)
								{
									for (int l = 0; l < num2; l++)
									{
										hexMap.MapObject[k, l].Init(new Vector2(k, l), hexMap);
										if (k <= 1 || k >= num - 2 || l <= 1 || l >= num2 - 2)
										{
											hexMap.MapObject[k, l].Info.Type = new Border();
										}
										else
										{
											hexMap.MapObject[k, l].Info.Type = new Block();
										}
									}
								}
								List<Vector2Int> list = new List<Vector2Int>();
								for (int m = 3; m < 14; m++)
								{
									list.Add(new Vector2Int(m, 7));
								}
								for (int n = 3; n < 14; n++)
								{
									list.Add(new Vector2Int(n, 6));
								}
								list.Add(new Vector2Int(10, 8));
								foreach (Vector2Int item in list)
								{
									hexMap.MapObject[item.x, item.y].Info.Type = new Road();
								}
								AddEventPos(hexMap, new Vector2Int(4, 7), new DemoEvent_Start());
								return hexMap;
							}

							public HexMap GeneratorMap(GDEStageData StageData)
							{
								if (PlayData.TSavedata != null && PlayData.TSavedata.IsLoaded)
								{
									return PlayData.TSavedata.Data_StageMapData.GeneratorMap_Load(StageData);
								}
								LoopCheck = 0;
								Again = false;
								if (StageData.Key == GDEItemKeys.Stage_Stage_LucyStory1 || StageData.Key == GDEItemKeys.Stage_Stage_LucyStory1_2)
								{
									return LucyStoryMap1();
								}
								if (StageData.Key == GDEItemKeys.Stage_StageDemo_Tutorial)
								{
									return TutorialMap();
								}
								if (StageData.Key == GDEItemKeys.Stage_Stage_Intro_0)
								{
									return IntroMap();
								}
								if (StageData.Key == GDEItemKeys.Stage_Stage_Intro_1)
								{
									return IntroMap2();
								}
								if (StageData.Key == GDEItemKeys.Stage_Stage_Camp || StageData.Key == GDEItemKeys.Stage_Stage2_Camp || StageData.Key == GDEItemKeys.Stage_Stage3_Camp)
								{
									return Camp(StageData.Key);
								}
								if (StageData.Key == GDEItemKeys.Stage_Stage4_Camp)
								{
									return NullMap(StageData.Key);
								}
								if (StageData.Key == GDEItemKeys.Stage_Stage4)
								{
									return FinalMap();
								}
								if (StageData.Key == GDEItemKeys.Stage_Stage_Crimson)
								{
									return CrimsonMap();
								}
								if (StageData.Key == GDEItemKeys.Stage_Stage_Crimson_2)
								{
									return CrimsonMap2();
								}
								HexMap Map = new HexMap();
								Map.StageData = StageData;
								int num = (int)StageData.MapSize.x;
								int num2 = (int)StageData.MapSize.y + 1;
								float blockPer = StageData.BlockPer;
								TileTypes.Event type = new TileTypes.Event();
								Start start = new Start();
								Boss type2 = new Boss();
								MiniBoss type3 = new MiniBoss();
								Block block = new Block();
								BlockEvent type4 = new BlockEvent();
								new Objective();
								Monster monster = new Monster();
								ItemEvent type5 = new ItemEvent();
								new TeleportTile();
								new LightTile();
								Store type6 = new Store();
								HiddenWall hiddenWall = new HiddenWall();
								Reverofoblivion type7 = new Reverofoblivion();
								HologramDome type8 = new HologramDome();
								GrandCasino type9 = new GrandCasino();
								TheInquisition type10 = new TheInquisition();
								Map.MapObject = new MapTile[num, num2];
								try
								{
									for (int i = 0; i < num; i++)
									{
										for (int j = 0; j < num2; j++)
										{
											Map.MapObject[i, j] = new MapTile();
										}
									}
									for (int k = 0; k < num; k++)
									{
										for (int l = 0; l < num2; l++)
										{
											Map.MapObject[k, l].Init(new Vector2(k, l), Map);
											if (k <= 1 || k >= num - 2 || l <= 2 || l >= num2 - 2)
											{
												Map.MapObject[k, l].Info.Type = new Border();
											}
											else
											{
												Map.MapObject[k, l].Info.Type = new Road();
											}
										}
									}
									int num3 = (int)((float)(num * num2) * (blockPer * 0.01f));
									for (int m = 0; m < num3; m++)
									{
										block.Add(ref Map, block.PosSet(Map));
									}
									Vector2 pos = start.PosSet(Map);
									start.Add(ref Map, pos);
									if (SaveManager.NowData.storydata.MainStoryProgress == 0 && PlayData.TSavedata.StageNum == 4)
									{
										PathAuto(type2, ref Map);
									}
									else if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.EndisStage4 && PlayData.TSavedata.StageNum == 4)
									{
										PathAuto(type2, ref Map);
									}
									else if (Map.StageData.Camp)
									{
										PathAuto(type3, ref Map);
									}
									else
									{
										PathAuto(type2, ref Map);
									}
									int num4 = 1;
									if (PlayData.TSavedata.StageNum == 1 || PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3)
									{
										num4 = 2;
									}
									for (int n = 0; n < num4; n++)
									{
										PathAuto(type5, ref Map);
									}
									if (SaveManager.NowData.storydata.MainStoryProgress >= 2 && (PlayData.TSavedata.StageNum == 1 || PlayData.TSavedata.StageNum == 2))
									{
										Generator generator = new Generator();
										generator.Add(ref Map, generator.PosSet(Map));
									}
									if (PlayData.TSavedata.StageNum != 0)
									{
										PathAuto(type6, ref Map);
									}
									int event_S = StageData.Event_S;
									int num5 = StageData.Event_L;
									for (int num6 = 0; num6 < event_S; num6++)
									{
										PathAuto(type, ref Map);
									}
									if (PlayData.TSavedata.StageNum == 2 && !PlayData.TSavedata.CantStoryAndAchievethisrun && !PlayData.SpRuleCheck(typeof(Story_AzarSolo)))
									{
										if (SaveManager.NowData.storydata.MonkQuestOn && !SaveManager.NowData.storydata.MonkQuestClear)
										{
											PathAuto(type8, ref Map);
											num5--;
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(GDEItemKeys.RandomEvent_RE_ShiranuiEvent))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents.Add(GDEItemKeys.RandomEvent_RE_ShiranuiEvent);
											}
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Contains(GDEItemKeys.RandomEvent_RE_ShiranuiEvent))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_ShiranuiEvent);
											}
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(GDEItemKeys.RandomEvent_RE_GrandCasino))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents.Add(GDEItemKeys.RandomEvent_RE_GrandCasino);
											}
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Contains(GDEItemKeys.RandomEvent_RE_GrandCasino))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_GrandCasino);
											}
										}
										else if (PlayData.TSavedata.CasinoDLCTicketGet && !SaveManager.NowData.storydata.CasinoDLCQuestClear)
										{
											PathAuto(type9, ref Map);
											num5--;
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(GDEItemKeys.RandomEvent_RE_GrandCasino))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents.Add(GDEItemKeys.RandomEvent_RE_GrandCasino);
											}
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Contains(GDEItemKeys.RandomEvent_RE_GrandCasino))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_GrandCasino);
											}
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(GDEItemKeys.RandomEvent_RE_ShiranuiEvent))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents.Add(GDEItemKeys.RandomEvent_RE_ShiranuiEvent);
											}
											if (!PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Contains(GDEItemKeys.RandomEvent_RE_ShiranuiEvent))
											{
												PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_ShiranuiEvent);
											}
										}
									}
									if (SaveManager.NowData.storydata.IsJohanQuestPlaying && PlayData.TSavedata.StageNum == 4 && !PlayData.TSavedata.CantStoryAndAchievethisrun && !PlayData.SpRuleCheck(typeof(Story_AzarSolo)))
									{
										PathAuto(type10, ref Map);
										num5--;
										if (!PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(GDEItemKeys.RandomEvent_RE_TheInquisition))
										{
											PlayData.TSavedata.RandomEvent_ChooseEvents.Add(GDEItemKeys.RandomEvent_RE_TheInquisition);
										}
										if (!PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Contains(GDEItemKeys.RandomEvent_RE_TheInquisition))
										{
											PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_TheInquisition);
										}
									}
									for (int num7 = 0; num7 < num5; num7++)
									{
										PathAuto(type4, ref Map);
									}
									if ((PlayData.TSavedata.SpRule == null || !PlayData.TSavedata.SpRule.RuleChange.NoSpring) && !SaveManager.NowData.GameOptions.CasualMode && PlayData.TSavedata.StageNum == 1)
									{
										PathAuto(type7, ref Map);
									}
									AStar aStar = new AStar();
									aStar.Start(Map.StartTile.Pos, Vector2.zero, Map.MapObject);
									while (!aStar.Finded)
									{
										aStar.Update(Map.MapObject);
									}
									if (aStar.NowNode == null)
									{
										for (int num8 = 0; (float)num8 < Map.Size.x; num8++)
										{
											for (int num9 = 0; (float)num9 < Map.Size.y; num9++)
											{
												if (!(Map.MapObject[num8, num9].Info.Type is Road))
												{
													continue;
												}
												bool flag = true;
												foreach (Node close in aStar.CloseList)
												{
													if (close.Pos == new Vector2(num8, num9))
													{
														flag = false;
														break;
													}
												}
												if (flag)
												{
													Map.MapObject[num8, num9].Info.Type = new Block();
												}
											}
										}
									}
									foreach (MapTile eventTile in Map.EventTileList)
									{
										if (!(eventTile.Info.Type is Monster) && !Path(Map.StartTile.Pos, eventTile.Pos, Map))
										{
											PathCreate(Map.StartTile.Pos, eventTile.Pos, ref Map);
										}
									}
									for (int num10 = 0; num10 < StageData.EnemyNum; num10++)
									{
										monster.Add(ref Map, monster.PosSet(Map));
									}
									foreach (MapTile eventTile2 in Map.EventTileList)
									{
										if (eventTile2.Pos == Vector2.zero)
										{
											Map.EventTileList.Clear();
											Map.MainCamp = null;
											Map.MapObject = new MapTile[0, 0];
											Map = null;
											return GeneratorMap(StageData);
										}
									}
									foreach (MapTile eventTile3 in Map.EventTileList)
									{
										if (eventTile3.Pos == Vector2.zero)
										{
											return GeneratorMap(StageData);
										}
									}
									foreach (MapTile eventTile4 in Map.EventTileList)
									{
										foreach (MapTile eventTile5 in Map.EventTileList)
										{
											if (eventTile4 != eventTile5 && !Path(eventTile5.Pos, eventTile4.Pos, Map))
											{
												PathCreate(eventTile5.Pos, eventTile4.Pos, ref Map);
											}
										}
									}
									if (PlayData.TSavedata.StageNum != 0)
									{
										hiddenWall.Add(ref Map, hiddenWall.PosSet(Map));
									}
									if (PlayData.TSavedata.StageNum == 2)
									{
										TileTypes.HiddenDoor hiddenDoor = new TileTypes.HiddenDoor();
										hiddenDoor.Add(ref Map, hiddenDoor.PosSet(Map));
									}
									if (Again)
									{
										return GeneratorMap(StageData);
									}
								}
								catch
								{
									return GeneratorMap(StageData);
								}
								Debug.Log(string.Format("Map generate completed, stage key: {0}[{1}], now date: {2}", PlayData.TSavedata.NowStageMapKey, PlayData.TSavedata.StageNum, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
								return Map;
							}

							public void PathAuto(TileType Type, ref HexMap TempMap)
							{
								Vector2 vector;
								while (true)
								{
									if (LoopCheck >= 4000)
									{
										Again = true;
										return;
									}
									LoopCheck++;
									vector = Type.PosSet(TempMap);
									if (vector == new Vector2(-1f, -1f))
									{
										return;
									}
									if (Type is ItemEvent || Type is BlockEvent || Type is Store)
									{
										vector.y -= 1f;
									}
									if ((!(TempMap.MapObject[(int)vector.x, (int)vector.y].Info.Type is Block) && !(TempMap.MapObject[(int)vector.x, (int)vector.y].Info.Type is Road) && !(TempMap.MapObject[(int)vector.x, (int)vector.y].Info.Type is DebugRoad)) || TempMap.MapObject[(int)vector.x, (int)vector.y].Info.Type.DontDelete)
									{
										continue;
									}
									bool flag = false;
									if (Type.NeedSpace >= 1)
									{
										foreach (MapTile eventTile in TempMap.EventTileList)
										{
											if (eventTile.Info.Type.NeedSpace < 1)
											{
												continue;
											}
											List<Vector2> list = MapTile.MapRange(eventTile.Pos, eventTile.Info.Type.NeedSpace, TempMap.Size);
											List<Vector2> list2 = MapTile.MapRange(vector, Type.NeedSpace, TempMap.Size);
											foreach (Vector2 item in list)
											{
												if (list2.Contains(item))
												{
													flag = true;
													break;
												}
											}
										}
									}
									if (!flag)
									{
										break;
									}
								}
								if (Type is ItemEvent || Type is BlockEvent || Type is Store)
								{
									Type.EventWall(ref TempMap, vector + new Vector2(0f, 1f));
								}
								else
								{
									Type.EventWall(ref TempMap, vector);
								}
								try
								{
									if (!Path(TempMap.StartTile.Pos, vector, TempMap))
									{
										PathCreate(TempMap.StartTile.Pos, vector, ref TempMap);
									}
									if (Type is ItemEvent || Type is BlockEvent || Type is Store)
									{
										vector.y += 1f;
									}
									Type.Add(ref TempMap, vector);
									LoopCheck = 0;
								}
								catch
								{
								}
							}

							public static bool Path(Vector2 Start, Vector2 End, HexMap TempMap)
							{
								AStar aStar = new AStar();
								aStar.Start(Start, End, TempMap.MapObject);
								while (!aStar.Finded)
								{
									aStar.Update(TempMap.MapObject);
								}
								if (aStar.NowNode == null)
								{
									return false;
								}
								return true;
							}

							public static void PathCreate(Vector2 Start, Vector2 End, ref HexMap TempMap)
							{
								AStar aStar = new AStar();
								while (true)
								{
									aStar.Start(Start, End, TempMap.MapObject);
									while (!aStar.Finded)
									{
										aStar.Update(TempMap.MapObject);
									}
									if (aStar.NowNode != null)
									{
										break;
									}
									aStar.Start(Start, End, TempMap.MapObject);
									while (!aStar.Finded)
									{
										aStar.Update(TempMap.MapObject);
									}
									List<Node> list = aStar.CloseList.DeepCopy();
									aStar.Start(End, Start, TempMap.MapObject);
									while (!aStar.Finded)
									{
										aStar.Update(TempMap.MapObject);
									}
									List<Node> list2 = aStar.CloseList.DeepCopy();
									int num = 100;
									Vector2 vector = Start;
									Vector2 vector2 = End;
									for (int i = 0; i < list2.Count; i++)
									{
										if (TempMap.MapObject[(int)list2[i].Pos.x, (int)list2[i].Pos.y].Info.Type.DontDelete)
										{
											continue;
										}
										for (int j = 0; j < list.Count; j++)
										{
											if (!TempMap.MapObject[(int)list[j].Pos.x, (int)list[j].Pos.y].Info.Type.DontDelete)
											{
												int num2 = MapTile.Distance(list2[i].Pos, list[j].Pos);
												if (num >= num2)
												{
													num = num2;
													vector = list[j].Pos;
													vector2 = list2[i].Pos;
												}
											}
										}
									}
									if (vector == vector2)
									{
										break;
									}
									aStar.HoleCrush = false;
									aStar.Start(vector, vector2, TempMap.MapObject);
									while (!aStar.Finded)
									{
										aStar.Update(TempMap.MapObject);
									}
									try
									{
										for (int k = 0; k < aStar.NowNode.Count(); k++)
										{
											Vector2 pos = aStar.NowNode.FindAt(k).Pos;
											if (!(TempMap.MapObject[(int)pos.x, (int)pos.y].Info.Type is BlockEvent) && !(TempMap.MapObject[(int)pos.x, (int)pos.y].Info.Type is ItemEvent) && !(TempMap.MapObject[(int)pos.x, (int)pos.y].Info.Type is Store) && TempMap.MapObject[(int)pos.x, (int)pos.y].Info.Type.Wall)
											{
												TempMap.MapObject[(int)pos.x, (int)pos.y].Info.Type = new DebugRoad();
												break;
											}
										}
										aStar.HoleCrush = true;
									}
									catch
									{
										break;
									}
								}
							}
						}
