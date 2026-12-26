using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DictionaryPrefab : MonoBehaviour
{
	public GameObject UnlockObj;

	public GameObject LockObj;

	public Image BG;

	public Image Icon;

	public Image PercentBG;

	public Image PercentGuage;

	public TextMeshProUGUI Title;

	public DictDesc[] Desc;

	public Text PercentText;

	public Object MainImage;

	public int NowUnlockIndex;

	public string ObjectName;

	public bool Lock;

	public int Index;

	public DictionaryWindow Main;

	public GameObject NewAlarm;

	public Dict_Type type;

	public Dict_Time time;

	public void Over()
	{
		Main.DictionaryOver(Index);
	}

	public void Click()
	{
		Main.DictionaryClick(Index);
	}

	public void Exit()
	{
		Main.DictionaryExit(Index);
	}
}
