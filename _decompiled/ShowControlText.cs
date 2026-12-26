using TMPro;
using UnityEngine;

public class ShowControlText : MonoBehaviour
{
	public TextMeshProUGUI MyText;

	[Tooltip("상(W)[0] 하(S)[1] 좌(A)[2] 우(D)[3] 점프(SPACE)[4] 상호작용(E)[5] 달리기(L_SHIFT)[6] 맵(M)[7] 캐릭터정보창(TAB)[8]턴 종료(Q)[9] 고정능력 1~4(F1-F4)[10~13] 스킬 1~10(1~0)[14~23]")]
	public int Index;

	public string text;

	public bool UseCustomKey;

	public string customKeyText;

	private bool padmode;

	private void Start()
	{
		if (UseCustomKey)
		{
			if (GamepadManager.IsPad)
			{
				padmode = true;
				MyText.text = ControlTooltip.SpriteText2(text);
			}
			else
			{
				MyText.text = ControlTooltip.SpriteText2(customKeyText);
			}
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			switch (Index)
			{
			case 0:
				text = "XBOX_ARROW_UP";
				break;
			case 1:
				text = "XBOX_ARROW_DOWN";
				break;
			case 2:
				text = "XBOX_ARROW_LEFT";
				break;
			case 3:
				text = "XBOX_ARROW_RIGHT";
				break;
			case 4:
				text = "XBOX_X_KEY";
				break;
			case 5:
				text = "XBOX_A_KEY";
				break;
			case 6:
				text = "XBOX_LB_KEY";
				break;
			case 7:
				text = "XBOX_MENU_KEY";
				break;
			case 8:
				text = "XBOX_VIEW_KEY";
				break;
			case 9:
				text = "XBOX_Y_KEY";
				break;
			case 24:
				text = "XBOX_Y_KEY";
				break;
			case 25:
				text = "XBOX_B_KEY";
				break;
			case 26:
				text = "XBOX_X_KEY";
				break;
			}
		}
		if (GamepadManager.IsPad)
		{
			padmode = true;
			MyText.text = ControlTooltip.SpriteText2(text);
		}
		else
		{
			MyText.text = ControlTooltip.ConvertToString(Index)[0];
		}
	}

	private void Update()
	{
		if (GamepadManager.IsPad != padmode)
		{
			if (GamepadManager.IsPad)
			{
				MyText.text = ControlTooltip.SpriteText2(text);
			}
			else
			{
				MyText.text = ControlTooltip.ConvertToString(Index)[0];
			}
			padmode = GamepadManager.IsPad;
		}
	}
}
