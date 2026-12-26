using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Mewlist;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityStandardAssets.ImageEffects;

public class StageMapChange : MonoBehaviour
{
	public Material SkyBox;

	public MassiveCloudsProfile CloudProfile;

	public float minPosX = -10f;

	public float maxPosX = 10f;

	public float minPosY = -10f;

	public float maxPosY = 10f;

	public bool Orthographic;

	public float OrthographicSize = 5f;

	public Color FogColor = new Color(0f, 0f, 0f, 1f);

	public Color Overlay;

	public Color SkyColor;

	public float Intensity;

	public Vector3 Pos = new Vector3(0f, 2f, 0f);

	public Vector3 Angle = new Vector3(-15f, 0f, 0f);

	public float BlurDistance;

	public float BlurredCorners;

	public float ChromaticAb;

	public float Vignet;

	public float BloomIntensity;

	public float BloomThreshold;

	public bool VisualStage;

	public bool RunDisable;

	public int MoveSpeed;

	public Color PlayerLightColor = new Color(1f, 1f, 1f, 0.7f);

	public bool PlayerLightOn = true;

	public float PlayerLightRadius = 10f;

	public bool Test;

	private Texture2D OverlayTexture;

	[SoundGroup]
	public string BGMSound;

	public float BGMVolme;

	[SoundGroup]
	public string AmbiSound;

	public float AmbiVolme;

	public string MapName;

	public PostProcessingProfile PostProfile;

	public Transform[] PlayerArrivePositions;

	private ScreenOverlay camoverlay;

	private VignetteAndChromaticAberration camvignette;

	private CameraOptionSetting camoption;

	public void Start()
	{
		base.transform.SetParent(FieldSystem.instance.FieldMap.transform);
	}

	private void OnDrawGizmos()
	{
	}

	public void MapSound()
	{
		if (BGMSound != "")
		{
			List<SoundGroupVariation> allPlayingVariationsInBus = MasterAudio.GetAllPlayingVariationsInBus("BGM");
			if (allPlayingVariationsInBus.Count != 0)
			{
				if (allPlayingVariationsInBus[0].SoundGroupName == BGMSound)
				{
					allPlayingVariationsInBus[0].AdjustVolume(BGMVolme);
					MasterAudio.FadeBusToVolume("BGM", 1f, 0.5f);
				}
				else
				{
					MasterAudio.StopBus("BGM");
					MasterAudio.StopBus("BGM");
					FieldSystem.instance.StartCoroutine(PlayBGM(BGMSound, BGMVolme));
					MasterAudio.FadeBusToVolume("BGM", 1f, 0.5f);
				}
			}
			else
			{
				FieldSystem.instance.StartCoroutine(PlayBGM(BGMSound, BGMVolme));
				MasterAudio.FadeBusToVolume("BGM", 1f, 0.5f);
			}
		}
		if (!(AmbiSound != ""))
		{
			return;
		}
		List<SoundGroupVariation> allPlayingVariationsInBus2 = MasterAudio.GetAllPlayingVariationsInBus("Ambi");
		if (allPlayingVariationsInBus2.Count != 0)
		{
			if (allPlayingVariationsInBus2[0].SoundGroupName == AmbiSound)
			{
				allPlayingVariationsInBus2[0].AdjustVolume(AmbiVolme);
				MasterAudio.FadeBusToVolume("Ambi", 1f, 0.5f);
			}
			else
			{
				MasterAudio.StopBus("Ambi");
				FieldSystem.instance.StartCoroutine(PlayBGM(AmbiSound, AmbiVolme));
				MasterAudio.FadeBusToVolume("Ambi", 1f, 0.5f);
			}
		}
		else
		{
			FieldSystem.instance.StartCoroutine(PlayBGM(AmbiSound, AmbiVolme));
			MasterAudio.FadeBusToVolume("Ambi", 1f, 0.5f);
		}
	}

	public IEnumerator PlayBGM(string BGMName, float Volume)
	{
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		MasterAudio.PlaySound(BGMName, Volume);
	}

	public void UpdateCam(FieldSystem Inst)
	{
		Inst.BlockCamera.backgroundColor = FogColor;
		Inst.LightCamera.backgroundColor = FogColor;
		Inst.CameraPos = Pos + new Vector3(0f, 0f, 9f);
		Inst.CameraAngle = Angle;
		if (camoverlay == null)
		{
			camoverlay = Inst.MainCamera.GetComponent<ScreenOverlay>();
		}
		if (OverlayTexture == null)
		{
			OverlayTexture = new Texture2D(1, 1, TextureFormat.ARGB32, mipChain: false);
		}
		OverlayTexture.SetPixel(0, 0, Overlay);
		OverlayTexture.Apply();
		camoverlay.texture = OverlayTexture;
		camoverlay.intensity = Intensity;
		foreach (Camera fieldCamera in Inst.FieldCameras)
		{
			fieldCamera.orthographic = Orthographic;
			fieldCamera.orthographicSize = OrthographicSize;
		}
		if (VisualStage)
		{
			Inst.BlockLight.sortingLayerName = "Fog";
			StageSystem.instance.LightStop();
		}
		else
		{
			Inst.BlockLight.sortingLayerName = "Block";
		}
		Inst.Playercontrol.Light.LightColor = PlayerLightColor;
		Inst.Playercontrol.Light.LightOn = PlayerLightOn;
		Inst.Playercontrol.Light.Radius = PlayerLightRadius;
		if (camvignette == null)
		{
			camvignette = Inst.MainCamera.GetComponent<VignetteAndChromaticAberration>();
		}
		camvignette.blurSpread = BlurredCorners;
		if (BlurDistance != 0f)
		{
			camvignette.blurDistance = BlurDistance;
		}
		camvignette.chromaticAberration = ChromaticAb;
		camvignette.intensity = Vignet;
		if (camoption == null)
		{
			camoption = Inst.MainCamera.GetComponent<CameraOptionSetting>();
		}
		BloomAndFlares mainBloom = camoption.MainBloom;
		if (mainBloom != null)
		{
			if (BloomIntensity != 0f)
			{
				mainBloom.bloomIntensity = BloomIntensity;
			}
			if (BloomThreshold != 0f)
			{
				mainBloom.bloomThreshold = BloomThreshold;
			}
		}
		if (PostProfile != null)
		{
			if (camoption.postprocessing.profile != PostProfile)
			{
				camoption.postprocessing.profile = PostProfile;
				camoption.SetPostProcessing = true;
			}
		}
		else
		{
			camoption.SetPostProcessing = false;
		}
	}
}
