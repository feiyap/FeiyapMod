using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class CloneCameraEffect : MonoBehaviour
{
	public ScreenOverlay Overlay;

	private void Start()
	{
		if (Overlay != null)
		{
			ScreenOverlay component = BattleSystem.instance.ObjectCamera.GetComponent<ScreenOverlay>();
			Overlay.blendMode = component.blendMode;
			Overlay.intensity = component.intensity;
			Overlay.texture = component.texture;
		}
	}

	private void Update()
	{
	}
}
