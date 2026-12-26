using DarkTonic.MasterAudio;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WaitButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
	public Animator Ani;

	public bool BeforeMode;

	public Text Num;

	public GameObject Effect;

	public GameObject ManaObj;

	public Image Icon;

	public TextMeshProUGUI ManaText;

	private void Update()
	{
		if (BattleSystem.instance == null)
		{
			return;
		}
		Num.text = BattleSystem.instance.AllyTeam.WaitCount.ToString();
		if (BattleSystem.instance.AllyTeam.WaitCount == 0 && BattleSystem.instance.AllyTeam.AP == 0)
		{
			Num.transform.parent.gameObject.SetActive(value: false);
			GetComponent<CanvasGroup>().interactable = false;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			Ani.SetBool("Disable", value: true);
			ManaObj.SetActive(value: false);
			Num.gameObject.SetActive(value: true);
			Icon.color = Color.white;
			ManaText.color = Color.white;
		}
		else if (BattleSystem.instance.AllyTeam.WaitCount > 0 || BattleSystem.instance.AllyTeam.AP > 0)
		{
			if (BattleSystem.instance.AllyTeam.WaitCount > 0)
			{
				Num.gameObject.SetActive(value: true);
				Num.transform.parent.gameObject.SetActive(value: true);
				Ani.SetBool("Disable", value: false);
				ManaObj.SetActive(value: false);
				Icon.color = Color.white;
				ManaText.color = Color.white;
			}
			else if (BattleSystem.instance.AllyTeam.WaitCount == 0 && BattleSystem.instance.AllyTeam.AP > 0 && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_LucyC) == null)
			{
				Num.gameObject.SetActive(value: false);
				ManaObj.SetActive(value: true);
				Ani.SetBool("Disable", value: false);
				Icon.color = Color.red;
				ManaText.color = Color.red;
			}
		}
		Effect.SetActive(GetComponent<CanvasGroup>().interactable);
		if (!BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On && Misc.NullCheck(UIManager.NowActiveUI))
		{
			if (Input.GetKeyDown(KeyCode.R))
			{
				WaitAct();
			}
			if (!GamepadManager.LayoutStop && Input.GetKeyDown(GamepadManager.XBOX_Y_KEY) && GamepadManager.IsTarget_NoItem_or_ItemIsNull())
			{
				WaitAct();
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			WaitAct();
		}
	}

	public void WaitAct()
	{
		if (BattleSystem.instance != null && BattleSystem.instance.TargetSelecting)
		{
			BattleSystem.instance.TargetSelectCancel();
		}
		if (BattleSystem.instance.ActWindow.On && BattleSystem.instance.AllyTeam.WaitCount >= 1)
		{
			BattleSystem.instance.AllyTeam.WaitCount--;
			BattleSystem.instance.AllyTeam.TurnUseWaitNum++;
			BattleSystem.instance.AllyTeam.TurnActionNum++;
			MasterAudio.PlaySound("WaitButton");
			foreach (IP_WaitButton item in BattleSystem.instance.IReturn<IP_WaitButton>())
			{
				item?.UseWaitButton();
			}
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyTurn(EndButton: false));
		}
		else
		{
			if (!BattleSystem.instance.ActWindow.On || BattleSystem.instance.AllyTeam.AP < 1 || PlayData.TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_LucyC) != null)
			{
				return;
			}
			BattleSystem.instance.AllyTeam.AP--;
			BattleSystem.instance.AllyTeam.TurnUseWaitNum++;
			BattleSystem.instance.AllyTeam.TurnActionNum++;
			MasterAudio.PlaySound("WaitButton");
			foreach (IP_WaitButton item2 in BattleSystem.instance.IReturn<IP_WaitButton>())
			{
				item2?.UseWaitButton();
			}
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyTurn(EndButton: false));
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (!BattleSystem.instance.WasteMode)
		{
			Ani.SetTrigger("Click");
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!BattleSystem.instance.WasteMode)
		{
			Ani.ResetTrigger("Nomal");
			Ani.SetTrigger("Over");
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!BattleSystem.instance.WasteMode)
		{
			Ani.SetTrigger("Nomal");
		}
	}
}
