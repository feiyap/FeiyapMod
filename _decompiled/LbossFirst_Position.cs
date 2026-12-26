using System.Collections.Generic;
using UnityEngine;

public class LbossFirst_Position
{
	public BattleChar Enemy;

	public int PosNum;

	public static List<Vector3> Position_List = new List<Vector3>
	{
		new Vector3(4.5f, 7f, -0.3f),
		new Vector3(-4.5f, 7f, -0.3f),
		new Vector3(8.5f, 8.3f, -0.3f),
		new Vector3(-8.5f, 8.3f, -0.3f),
		new Vector3(6.5f, 6.3f, -0.5f),
		new Vector3(-6.5f, 6.3f, -0.5f)
	};

	public static List<Vector3> Position_List1 = new List<Vector3>
	{
		new Vector3(4.5f, 7f, -0.3f),
		new Vector3(-4.5f, 7f, -0.3f),
		new Vector3(6.5f, 6.3f, -0.5f),
		new Vector3(-6.5f, 6.3f, -0.5f)
	};

	public static List<Vector3> Position_List2 = new List<Vector3>
	{
		new Vector3(8.5f, 8.3f, -0.3f),
		new Vector3(-8.5f, 8.3f, -0.3f),
		new Vector3(6.5f, 6.3f, -0.5f),
		new Vector3(-6.5f, 6.3f, -0.5f)
	};
}
