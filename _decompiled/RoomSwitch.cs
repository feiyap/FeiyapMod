using UnityEngine;

public class RoomSwitch : MonoBehaviour
{
	public bool LightOut;

	public Animator LightAni;

	public DLight Lamp;

	public StageMapChange Map;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Use()
	{
		LightOut = !LightOut;
		if (LightOut)
		{
			LightAni.Play("LightOff");
			Map.FogColor = new Color(0f, 0f, 0f, 0.8f);
			Lamp.LightOn = false;
			Map.Intensity = 0.35f;
		}
		else
		{
			LightAni.Play("LightOn");
			Map.FogColor = new Color(0f, 0f, 0f, 0.5f);
			Lamp.LightOn = true;
			Map.Intensity = 0f;
		}
	}

	private void OnEnable()
	{
		LightAni.speed = 99f;
		if (LightOut)
		{
			LightAni.Play("LightOff");
			Map.FogColor = new Color(0f, 0f, 0f, 0.8f);
			Lamp.LightOn = false;
			Map.Intensity = 0.35f;
		}
		else
		{
			LightAni.Play("LightOn");
			Map.FogColor = new Color(0f, 0f, 0f, 0.5f);
			Lamp.LightOn = true;
			Map.Intensity = 0f;
		}
		LightAni.speed = 1f;
	}
}
