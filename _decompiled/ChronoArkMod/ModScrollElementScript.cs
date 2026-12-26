using ChronoArkMod.ModData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod;

public class ModScrollElementScript : MonoBehaviour
{
	public ModUI Main;

	public GameObject CheckObj;

	public TextMeshProUGUI ModeName;

	public ModInfo modInfo;

	public int index;

	public Toggle isEnabledTog;

	public Sprite chosenbox;

	public Sprite Nchosenbox;

	public Image Box;

	public void Set(string modId)
	{
		ModInfo modInfo = ModManager.getModInfo(modId);
		ModeName.text = modInfo.Title;
		this.modInfo = modInfo;
		bool flag = ModManager.IsModEnabled(modId);
		isEnabledTog.isOn = flag;
		CheckObj.SetActive(flag);
		isEnabledTog.onValueChanged.RemoveAllListeners();
		isEnabledTog.onValueChanged.AddListener(delegate(bool isOn)
		{
			Debug.Log(modId + isOn);
			Main.SetModEnabled(modId, isOn);
			Main.OnModsScrollItemClicked(modInfo.id);
			CheckObj.SetActive(isOn);
		});
	}

	public void OnPointerClick()
	{
		Main.OnModsScrollItemClicked(modInfo.id);
	}

	public void Update()
	{
		if (Main._curModId == modInfo.id)
		{
			Box.sprite = chosenbox;
			if (GamepadManager.IsPad && Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
			{
				isEnabledTog.onValueChanged.Invoke(!CheckObj.activeSelf);
			}
		}
	}
}
