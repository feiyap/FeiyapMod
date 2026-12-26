using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Mewlist;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityStandardAssets.ImageEffects;

public class BattleMap : MonoBehaviour
{
	public GameObject MonsterPos;

	public Material SkyBox;

	public Color Overlay;

	public float Intensity;

	public Light Sun;

	public Light CloudSun;

	public bool Reload;

	public bool UseSkyColor;

	public Color SkyColor;

	public Color EquatorColor;

	public Color GroundColor;

	public List<MassiveCloudsProfile> Profiles;

	public PostProcessingProfile PostProcessingProfile;

	private Texture2D OverlayTexture;

	public Transform SunShafts;

	public bool ObjectCameraSunShaft;

	public Cubemap Reflaction_Cubemap;

	public float intensityMulti;

	public bool FieldPrefab;

	[HideInInspector]
	public ScreenOverlay Cam_Overlay;

	public SunShafts Cam_SunShaft;

	public PostProcessingBehaviour Cam_Post;

	public MassiveClouds Cam_Clouds;

	private void Start()
	{
		if (BattleSystem.instance != null)
		{
			Cam_Overlay = BattleSystem.instance.ObjectCamera.GetComponent<ScreenOverlay>();
			Cam_Post = BattleSystem.instance.battlecamera.mainCam.GetComponent<PostProcessingBehaviour>();
			Cam_Clouds = BattleSystem.instance.battlecamera.mainCam.GetComponent<MassiveClouds>();
		}
		else if (FieldSystem.instance != null)
		{
			Cam_Post = FieldSystem.instance.MainCamera.GetComponent<PostProcessingBehaviour>();
			Cam_Clouds = FieldSystem.instance.MainCamera.GetComponent<MassiveClouds>();
		}
	}

	private void Update()
	{
		if (!Reload)
		{
			Reload = true;
			if (BattleSystem.instance != null)
			{
				if (OverlayTexture == null)
				{
					OverlayTexture = new Texture2D(1, 1, TextureFormat.ARGB32, mipChain: false);
				}
				OverlayTexture.SetPixel(0, 0, Overlay);
				OverlayTexture.Apply();
				if (Cam_Overlay != null)
				{
					Cam_Overlay.texture = OverlayTexture;
					Cam_Overlay.intensity = Intensity;
				}
				if (SunShafts != null && Cam_SunShaft != null)
				{
					if (ObjectCameraSunShaft)
					{
						Cam_SunShaft = BattleSystem.instance.ObjectCamera.GetComponent<SunShafts>();
					}
					else
					{
						Cam_SunShaft = BattleSystem.instance.battlecamera.mainCam.GetComponent<SunShafts>();
					}
					Cam_SunShaft.enabled = true;
					Cam_SunShaft.sunTransform = SunShafts;
				}
			}
			if (PostProcessingProfile != null)
			{
				Cam_Post.enabled = true;
				Cam_Post.profile = PostProcessingProfile;
			}
			if (Profiles != null && Profiles.Count != 0)
			{
				StartCoroutine(Cloud());
			}
			else
			{
				Cam_Clouds.enabled = false;
			}
			StartCoroutine(DelayUPdate());
		}
		if (RenderSettings.skybox != SkyBox)
		{
			RenderSettings.skybox = SkyBox;
			if (BattleSystem.instance != null && FieldSystem.instance != null)
			{
				FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Skybox;
			}
		}
		if (UseSkyColor && RenderSettings.ambientSkyColor != SkyColor)
		{
			RenderSettings.ambientMode = AmbientMode.Trilight;
			RenderSettings.ambientSkyColor = SkyColor;
			RenderSettings.ambientEquatorColor = EquatorColor;
			RenderSettings.ambientGroundColor = GroundColor;
			RenderSettings.reflectionIntensity = intensityMulti;
		}
	}

	public IEnumerator DelayUPdate()
	{
		if (!FieldPrefab)
		{
			while (!(SceneManager.GetActiveScene().name == "Battle"))
			{
				yield return new WaitForSecondsRealtime(0.2f);
			}
		}
		if (Reflaction_Cubemap != null)
		{
			RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
			RenderSettings.customReflection = Reflaction_Cubemap;
			Debug.Log("cubemap");
		}
		RenderSettings.reflectionIntensity = intensityMulti;
	}

	public IEnumerator Cloud()
	{
		yield return new WaitForFixedUpdate();
		Cam_Clouds.enabled = true;
		yield return new WaitForSecondsRealtime(0.2f);
		Cam_Clouds.SetProfiles(new List<MassiveCloudsProfile> { Profiles[0] });
		if (CloudSun != null)
		{
			Cam_Clouds.SunSource = CloudSun;
		}
	}

	public void MistOn()
	{
		Sun.intensity = 0.4f;
		SaveManager.savemanager.MainAudio.DOSetFloat("BGMCutoff", 2600f, 1f);
		if (!BattleSystem.instance.BossBattle)
		{
			SaveManager.savemanager.MainAudio.DOSetFloat("BGMPitch", 0.93f, 1f);
		}
	}
}
