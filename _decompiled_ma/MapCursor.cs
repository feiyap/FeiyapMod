using UnityEngine;

public class MapCursor : MonoBehaviour
{
	public Map_Teleport Main;

	public Collider2D Coll;

	private GameObject CollHex;

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.GetComponent<MiniHex>() != null)
		{
			CollHex = collision.gameObject;
			collision.GetComponent<MiniHex>().OnPointerEnter();
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		if (CollHex != null)
		{
			CollHex.GetComponent<MiniHex>().OnPointerExit();
			CollHex = null;
		}
	}

	private void Update()
	{
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.E) && CollHex != null)
			{
				CollHex.GetComponent<MiniHex>().OnPointerClick();
			}
		}
		else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]) && CollHex != null)
		{
			CollHex.GetComponent<MiniHex>().OnPointerClick();
		}
		if ((Input.GetKeyDown(GamepadManager.XBOX_A_KEY) || Input.GetKeyDown(GamepadManager.XBOX_RSTICK_KEY)) && CollHex != null)
		{
			CollHex.GetComponent<MiniHex>().OnPointerClick();
		}
	}

	private void OnEnable()
	{
		Main.HexPointerReset();
	}

	private void OnDisable()
	{
		Main.HexPointerReset();
	}
}
