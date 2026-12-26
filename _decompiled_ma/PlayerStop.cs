using System.Collections.Generic;
using UnityEngine;

public class PlayerStop : MonoBehaviour
{
	public bool Blur;

	public bool CanStatOpen;

	public static bool IsUsing;

	public static bool CanstatOpen;

	public static List<PlayerStop> AllPlayerStops = new List<PlayerStop>();

	private void Start()
	{
	}

	public void OnEnable()
	{
		AllPlayerStops.Add(this);
	}

	public void OnDisable()
	{
		AllPlayerStops.Remove(this);
	}

	private void FixedUpdate()
	{
		if (FieldSystem.instance != null)
		{
			if (FieldSystem.instance.Playercontrol.enabled)
			{
				FieldSystem.instance.Playercontrol.Stop();
			}
			FieldSystem.instance.Playercontrol.enabled = false;
		}
	}

	private void Update()
	{
		IsUsing = true;
		if (CanStatOpen)
		{
			CanstatOpen = true;
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				if (BattleSystem.instance == null && Input.GetKeyDown(KeyCode.Tab) && AllPlayerStops.Find((PlayerStop a) => !a.CanStatOpen) == null)
				{
					UIManager.CharstatOpen();
				}
			}
			else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[8]) && AllPlayerStops.Find((PlayerStop a) => !a.CanStatOpen) == null)
			{
				UIManager.CharstatOpen();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY) && AllPlayerStops.Find((PlayerStop a) => !a.CanStatOpen) == null)
			{
				UIManager.CharstatOpen();
			}
		}
		if (FieldSystem.instance != null)
		{
			if (FieldSystem.instance.Playercontrol.enabled)
			{
				FieldSystem.instance.Playercontrol.Stop();
			}
			FieldSystem.instance.Playercontrol.enabled = false;
		}
	}
}
