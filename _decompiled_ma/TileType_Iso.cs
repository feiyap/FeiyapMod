using UnityEngine;

public class TileType_Iso
{
	public bool Wall;

	public bool DontDelete;

	public bool FogWall;

	public virtual Color DebugColor()
	{
		return Color.black;
	}
}
