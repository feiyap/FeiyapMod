using System.Collections;
using System.Text;
using DG.Tweening;
using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;

public class LoopNumberScene : MonoBehaviour
{
	public TextMeshProUGUI TextNum;

	public CanvasGroup MainTextCanvas;

	public TextMeshProUGUI DDayTextNum;

	public CanvasGroup DdayCanvas;

	public UI MainUICompo;

	[HideInInspector]
	public int MaxNum = 3000;

	public float MaxTime;

	public float PosY;

	public int DDayNum;

	public int DDayEndNum;

	public CanvasGroup MainCanvas;

	private void Start()
	{
	}

	public void Init1()
	{
		int num = SaveManager.LoopNum + SaveManager.NowData.TryNum - 1;
		MaxNum = 2500 + num;
		DDayNum = 171532;
		DDayEndNum = 153899;
		StringBuilder stringBuilder = new StringBuilder();
		int num2 = MaxNum - num;
		for (int i = 0; i < num2; i++)
		{
			float num3 = Misc.NumToPer(num2, i);
			if (num3 <= 80f && num3 >= 20f)
			{
				int num4 = num2 % 10000 / 1000;
				int num5 = num2 % 100000 / 10000;
				for (int j = 0; j < num4; j++)
				{
					i += 6;
				}
				for (int k = 0; k < num5; k++)
				{
					i += 63;
				}
				if (num3 <= 60f && num3 >= 40f)
				{
					for (int l = 0; l < num4; l++)
					{
						i += 2;
					}
					for (int m = 0; m < num5; m++)
					{
						i += 32;
					}
				}
			}
			stringBuilder.Append(MaxNum - i);
			stringBuilder.Append("\n");
		}
		TextNum.text = stringBuilder.ToString();
		SaveManager.NowData.LoopNum += 2500;
		StartCoroutine(NumLoopStart(60));
	}

	public void Init2()
	{
		int num = SaveManager.LoopNum + SaveManager.NowData.TryNum - 1;
		MaxNum = 22000 + num;
		DDayNum = 153899;
		DDayEndNum = 7;
		StringBuilder stringBuilder = new StringBuilder();
		int num2 = MaxNum - num;
		for (int i = 0; i < num2; i++)
		{
			float num3 = Misc.NumToPer(num2, i);
			if (num3 <= 80f && num3 >= 20f)
			{
				int num4 = num2 % 10000 / 1000;
				int num5 = num2 % 100000 / 10000;
				for (int j = 0; j < num4; j++)
				{
					i += 6;
				}
				for (int k = 0; k < num5; k++)
				{
					i += 102;
				}
				if (num3 <= 60f && num3 >= 40f)
				{
					for (int l = 0; l < num4; l++)
					{
						i += 2;
					}
					for (int m = 0; m < num5; m++)
					{
						i += 51;
					}
				}
			}
			stringBuilder.Append(MaxNum - i);
			stringBuilder.Append("\n");
		}
		TextNum.text = stringBuilder.ToString();
		SaveManager.NowData.LoopNum += 22000;
		StartCoroutine(NumLoopStart(-30));
	}

	private void Update()
	{
		DDayTextNum.text = "D - " + DDayNum;
	}

	public IEnumerator NumLoopStart(int YMove)
	{
		yield return new WaitForSeconds(1.5f);
		SaveManager.savemanager.Save();
		TextNum.transform.DOLocalMoveY(0f - TextNum.rectTransform.rect.yMax + (float)YMove, 9f).SetEase(Ease.InOutQuint);
		MasterAudio.PlaySound("Loop_LongWhoosh");
		yield return new WaitForSeconds(1f);
		base.transform.parent.DOShakePosition(1f, 1f, 20, 90f, snapping: false, fadeOut: false);
		yield return new WaitForSeconds(1f);
		base.transform.parent.DOShakePosition(1f, 4f, 20, 90f, snapping: false, fadeOut: false);
		yield return new WaitForSeconds(1f);
		base.transform.parent.DOShakePosition(1f, 8f, 20, 90f, snapping: false, fadeOut: false);
		yield return new WaitForSeconds(1f);
		base.transform.parent.DOShakePosition(1f, 20f, 20, 90f, snapping: false, fadeOut: false);
		yield return new WaitForSeconds(1f);
		base.transform.parent.DOShakePosition(4f, 20f, 20);
		yield return new WaitForSeconds(5f);
		MainTextCanvas.DOFade(0f, 1f);
		yield return new WaitForSeconds(1f);
		DdayCanvas.DOFade(1f, 1f);
		yield return new WaitForSeconds(1f);
		DOTween.To(() => DDayNum, delegate(int x)
		{
			DDayNum = x;
		}, DDayEndNum, 1f);
		MasterAudio.PlaySound("Loop_DCounting");
		yield return new WaitForSeconds(3f);
		FieldSystem.GoLucyStartRoom(dontfadein: true);
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		MainCanvas.DOFade(0f, 1f);
		yield return new WaitForSeconds(1f);
		MainUICompo.Delete();
	}
}
