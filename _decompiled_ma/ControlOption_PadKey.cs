using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlOption_PadKey : MonoBehaviour
{
	public Image BG;

	public TextMeshProUGUI Desc;

	public ControlOption Main;

	public int Index;

	public void Enter()
	{
		BG.GetComponent<RectTransform>().DOSizeDelta(new Vector2(160f, 40f), 0.1f);
		Desc.color = Color.black;
	}

	public void Exit()
	{
		if (Main.NowIndex != Index)
		{
			BG.GetComponent<RectTransform>().DOSizeDelta(new Vector2(160f, 0f), 0.1f);
			Desc.color = Color.white;
		}
	}

	public void Click()
	{
		if (Main.NowIndex != Index)
		{
			Main.PadClick(Index);
		}
	}
}
