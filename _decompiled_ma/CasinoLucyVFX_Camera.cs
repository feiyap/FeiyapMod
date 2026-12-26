using System.Collections.Generic;
using UnityEngine;

public class CasinoLucyVFX_Camera : MonoBehaviour
{
	public List<Transform> Cards = new List<Transform>();

	public List<Transform> H = new List<Transform>();

	public List<Transform> S = new List<Transform>();

	public List<Transform> C = new List<Transform>();

	public void CameraMove()
	{
		BattleSystem.instance.battlecamera.transform.position = new Vector3(0f, 5f, 13f);
	}
}
