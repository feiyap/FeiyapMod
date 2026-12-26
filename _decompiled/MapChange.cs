using System.Collections;
using System.Collections.Generic;
using Mewlist;
using UnityEngine;

public class MapChange : MonoBehaviour
{
	public Transform TargetPos;

	public bool CollMove;

	public Transform SetParentMap;

	public GameObject MapPrefab;

	public string MapPrefab_TrName;

	private void Start()
	{
		if (SetParentMap != null)
		{
			SetParentMap.SetParent(FieldSystem.instance.FieldMap.transform);
		}
	}

	private void Update()
	{
	}

	public IEnumerator MapFadeWhite(float Speed)
	{
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeWhite_Out(Speed));
		GoMap();
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeWhite_In(Speed));
	}

	public IEnumerator MapFadeBlack(float Speed)
	{
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out(Speed));
		GoMap();
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In(Speed));
	}

	public void GoMapWhite(float Speed = 1f)
	{
		FieldSystem.instance.StartCoroutine(MapFadeWhite(Speed));
	}

	public void GoMapBlack(float Speed = 1f)
	{
		FieldSystem.instance.StartCoroutine(MapFadeBlack(Speed));
	}

	public void GoMap()
	{
		if (MapPrefab != null)
		{
			Object.Instantiate(MapPrefab).transform.Find(MapPrefab_TrName);
		}
		else
		{
			GoMap(false);
		}
	}

	public static void GoMapStatic(Transform TargetPos, bool Nosound = false)
	{
		if (FieldSystem.instance != null && FieldSystem.instance.NowMap != null)
		{
			FindTransformMap(FieldSystem.instance.NowMap.transform).gameObject.SetActive(value: false);
		}
		FindTransformMap(TargetPos).gameObject.SetActive(value: true);
		FieldSystem.instance.Player.transform.position = TargetPos.position;
		FieldSystem.instance.MainCamera.transform.position = TargetPos.position;
		FieldSystem.instance.MainCamSmooth.SavePos = TargetPos.position;
		StageMapChange componentInParent = TargetPos.GetComponentInParent<StageMapChange>();
		if (!Misc.NullCheck(componentInParent))
		{
			FieldSystem.instance.NowMap = componentInParent;
			FieldSystem.instance.NowMap.UpdateCam(FieldSystem.instance);
			if (!Nosound)
			{
				FieldSystem.instance.NowMap.MapSound();
			}
			FieldSystem.instance.Playercontrol.StopRun = componentInParent.RunDisable;
			if (componentInParent.MoveSpeed != 0)
			{
				FieldSystem.instance.Playercontrol.SpeedPer = componentInParent.MoveSpeed;
			}
			if (FieldSystem.instance.NowMap.VisualStage)
			{
				FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
			}
			else
			{
				FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: true);
			}
			if (FieldSystem.instance.NowMap.SkyBox == null)
			{
				RenderSettings.skybox = null;
				FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Color;
				if (componentInParent.SkyColor != new Color(0f, 0f, 0f, 0f))
				{
					RenderSettings.ambientSkyColor = componentInParent.SkyColor;
				}
			}
			else
			{
				FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Skybox;
				RenderSettings.skybox = FieldSystem.instance.NowMap.SkyBox;
			}
			if (FieldSystem.instance.NowMap.CloudProfile == null)
			{
				FieldSystem.instance.MainCamera.GetComponent<MassiveClouds>().enabled = false;
			}
			else
			{
				FieldSystem.instance.MainCamera.GetComponent<MassiveClouds>().enabled = true;
				List<MassiveCloudsProfile> list = new List<MassiveCloudsProfile>();
				list.Add(FieldSystem.instance.NowMap.CloudProfile);
				FieldSystem.instance.MainCamera.GetComponent<MassiveClouds>().SetProfiles(list);
			}
		}
		FieldSystem.instance.CameraUpdate();
		FieldSystem.instance.MapViewUpdate();
		FieldSystem.instance.MainCamera.transform.position = FieldSystem.instance.CamClamp();
		FieldSystem.instance.MainCamSmooth.SavePos = FieldSystem.instance.CamClamp();
		if (!Misc.NullCheck(componentInParent))
		{
			FieldSystem.instance.MainCamera.transform.rotation = Quaternion.Euler(componentInParent.Angle);
			FieldSystem.instance.MainCamSmooth.SaveQuater = Quaternion.Euler(componentInParent.Angle);
		}
	}

	public void GoMap(bool Nosound = false)
	{
		GoMapStatic(TargetPos, Nosound);
	}

	public static Transform FindTransformMap(Transform Tr)
	{
		Transform transform = Tr;
		while (true)
		{
			if (transform.tag == "FieldMap")
			{
				return transform;
			}
			if (transform.parent == null)
			{
				break;
			}
			transform = transform.parent;
		}
		Debug.LogError("FieldMap tag NotFound");
		return null;
	}

	private void OnTriggerEnter2D(Collider2D coll)
	{
		if (CollMove && (bool)coll && coll.gameObject.tag == "Player")
		{
			GoMap();
		}
	}
}
