using ChronoArkMod.ModData;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UserModePrefab : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public UserModeUI Main;

	public GameObject CheckObj;

	public TextMeshProUGUI ModeName;

	public ModInfo ModeData;

	public int index;

	public bool ModOn
	{
		get
		{
			return CheckObj.activeSelf;
		}
		set
		{
			CheckObj.SetActive(value);
		}
	}

	public void Init(ModInfo data)
	{
		ModeData = data;
		ModeName.text = data.Title;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Main.ModeClick(index);
	}
}
