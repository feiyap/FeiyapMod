using System.Collections.Generic;
using TileTypes;
using UnityEngine;

public class AStar
{
	public List<Node> OpenList = new List<Node>();

	public List<Node> CloseList = new List<Node>();

	public Node NowNode;

	public Vector2 StartPos;

	public Vector2 EndPos;

	public Vector2 Max;

	public bool Finded;

	public bool HoleCrush;

	public int Range;

	public bool HiddenWall;

	public bool InGameSight;

	public AStar()
	{
		HoleCrush = true;
	}

	public NodeFindReturn NodeFind(List<Node> Nodes, Vector2 Pos)
	{
		NodeFindReturn result = default(NodeFindReturn);
		for (int i = 0; i < Nodes.Count; i++)
		{
			if (Nodes[i].Pos.x == Pos.x && Nodes[i].Pos.y == Pos.y)
			{
				result.BOOL = true;
				result.NODE = Nodes[i];
				result.NUM = i;
				return result;
			}
		}
		return result;
	}

	public bool HoleChack(TileInfo Tile)
	{
		if (HoleCrush)
		{
			if (Tile.Type.Wall)
			{
				return true;
			}
			if (InGameSight && Tile.Type is Monster)
			{
				return true;
			}
			if (HiddenWall && Tile.Type is HiddenWall)
			{
				return true;
			}
		}
		if (!HoleCrush && Tile.Type.DontDelete && Tile.Type.Wall)
		{
			return true;
		}
		return false;
	}

	public void OpenListAdd(TileInfo Tile, Vector2 Target)
	{
		if (Tile == null || Tile.Pos.x < 0f || Tile.Pos.y < 0f || Tile.Pos.x >= Max.x || Tile.Pos.y >= Max.y || (!(Tile.Pos == Target) && HoleChack(Tile)) || NodeFind(CloseList, Tile.Pos).BOOL)
		{
			return;
		}
		NodeFindReturn nodeFindReturn = NodeFind(OpenList, Tile.Pos);
		if (nodeFindReturn.BOOL)
		{
			nodeFindReturn.NODE.GHF(Target);
			int num = 10;
			if (NowNode.G + num < nodeFindReturn.NODE.G)
			{
				nodeFindReturn.NODE.Parent = NowNode;
				nodeFindReturn.NODE.GHF(Target);
				NowNode.GHF(Target);
			}
		}
		else
		{
			Node node = new Node();
			node.Pos = Tile.Pos;
			node.Parent = NowNode;
			node.GHF(Target);
			if (Range == 0 || node.G <= Range * 10)
			{
				OpenList.Add(node);
			}
		}
	}

	public void Start(Vector2 Start, Vector2 End, MapTile[,] Tile)
	{
		Finded = false;
		StartPos = Start;
		EndPos = End;
		Range = 0;
		HiddenWall = false;
		Max.x = Tile.GetLength(0);
		Max.y = Tile.GetLength(1);
		OpenList.Clear();
		CloseList.Clear();
		Node node = new Node();
		node.Pos = Start;
		node.GHF(End);
		OpenList.Add(node);
	}

	public void SimpleStart(Vector2 Start, Vector2 End, MapTile[,] Tile)
	{
		if (Start.x != End.x || Start.y != End.y)
		{
			Finded = false;
			StartPos = Start;
			EndPos = End;
			Max.x = Tile.GetLength(0);
			Max.y = Tile.GetLength(1);
			OpenList.Clear();
			CloseList.Clear();
			Node node = new Node();
			node.Pos = Start;
			node.GHF(End);
			OpenList.Add(node);
			Update(Tile);
		}
	}

	public void Update(MapTile[,] Tile)
	{
		while (!Finded)
		{
			if (OpenList.Count != 0)
			{
				int num = 10000000;
				int index = 0;
				for (int i = 0; i < OpenList.Count; i++)
				{
					if (OpenList[i].F <= num)
					{
						num = OpenList[i].F;
						index = i;
					}
				}
				NowNode = OpenList[index];
				CloseList.Add(OpenList[index]);
				OpenList.RemoveAt(index);
				NowNode.GHF(EndPos);
			}
			if (NowNode == null)
			{
				break;
			}
			OpenListAdd(Tile[(int)NowNode.Pos.x, (int)NowNode.Pos.y].NeighborTile(Direction.North).Info, EndPos);
			OpenListAdd(Tile[(int)NowNode.Pos.x, (int)NowNode.Pos.y].NeighborTile(Direction.NorthEast).Info, EndPos);
			OpenListAdd(Tile[(int)NowNode.Pos.x, (int)NowNode.Pos.y].NeighborTile(Direction.NorthWest).Info, EndPos);
			OpenListAdd(Tile[(int)NowNode.Pos.x, (int)NowNode.Pos.y].NeighborTile(Direction.South).Info, EndPos);
			OpenListAdd(Tile[(int)NowNode.Pos.x, (int)NowNode.Pos.y].NeighborTile(Direction.SouthEast).Info, EndPos);
			OpenListAdd(Tile[(int)NowNode.Pos.x, (int)NowNode.Pos.y].NeighborTile(Direction.SouthWest).Info, EndPos);
			NodeFindReturn nodeFindReturn = NodeFind(OpenList, EndPos);
			if (nodeFindReturn.BOOL)
			{
				Finded = true;
				NowNode = nodeFindReturn.NODE;
			}
			if (OpenList.Count == 0)
			{
				Finded = true;
				NowNode = null;
			}
		}
	}
}
