using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TrashButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
	public Animator Ani;

	public bool BeforeMode;

	public Text Num;

	public GameObject Effect;

	private void Update()
	{
		if (BattleSystem.instance == null)
		{
			return;
		}
		Num.text = BattleSystem.instance.AllyTeam.DiscardCount.ToString();
		if (BattleSystem.instance.AllyTeam.DiscardCount == 0)
		{
			Num.transform.parent.gameObject.SetActive(value: false);
			GetComponent<CanvasGroup>().interactable = false;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			Ani.SetBool("Disable", value: true);
		}
		else
		{
			Num.transform.parent.gameObject.SetActive(value: true);
			Ani.SetBool("Disable", value: false);
		}
		Effect.SetActive(GetComponent<CanvasGroup>().interactable);
		if (BattleSystem.instance.WasteMode)
		{
			Ani.SetTrigger("Click");
		}
		if (!BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On && Misc.NullCheck(UIManager.NowActiveUI))
		{
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && !BattleSystem.instance.TargetSelecting)
				{
					BattleSystem.instance.WasteMode = true;
				}
				else if (Input.GetKeyUp(KeyCode.LeftShift) || Input.GetKeyUp(KeyCode.RightShift) || Input.GetKey(KeyCode.Escape))
				{
					BattleSystem.instance.WasteMode = false;
					Ani.SetTrigger("Nomal");
					Ani.ResetTrigger("Click");
				}
			}
			else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]) && !BattleSystem.instance.TargetSelecting)
			{
				BattleSystem.instance.WasteMode = true;
			}
			else if (Input.GetKeyUp((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]) || Input.GetKey(KeyCode.Escape))
			{
				BattleSystem.instance.WasteMode = false;
				Ani.SetTrigger("Nomal");
				Ani.ResetTrigger("Click");
			}
			if (BattleSystem.instance.AllyTeam.DiscardCount == 0 || BattleSystem.instance.AllyTeam.Skills.Count == 0)
			{
				return;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_RB_KEY) && !BattleSystem.instance.TargetSelecting && !GamepadManager.PadDelay)
			{
				GamepadManager.PadDelay = true;
				BattleSystem.instance.WasteMode = !BattleSystem.instance.WasteMode;
				ToolTipWindow.ToolTipDestroy();
				GamepadManager.IsLayoutMode = true;
				if (!BattleSystem.instance.WasteMode)
				{
					Ani.SetTrigger("Nomal");
					Ani.ResetTrigger("Click");
					GamepadManager.Remove(BattleSystem.instance.BattleLayout["WasteLayout"]);
				}
				else
				{
					GamepadManager.Add(BattleSystem.instance.BattleLayout["WasteLayout"]);
					GamepadManager.ChangeLayout(BattleSystem.instance.BattleLayout["WasteLayout"]);
				}
			}
			else if (Input.GetKey(GamepadManager.XBOX_B_KEY))
			{
				BattleSystem.instance.WasteMode = false;
				GamepadManager.Remove(BattleSystem.instance.BattleLayout["WasteLayout"]);
				Ani.SetTrigger("Nomal");
				Ani.ResetTrigger("Click");
			}
		}
		if (BeforeMode != BattleSystem.instance.WasteMode)
		{
			if (BattleSystem.instance.WasteMode)
			{
				BattleSystem.instance.TargetSelectCancel();
				SkillButton[] componentsInChildren = BattleSystem.instance.ActWindow.Window.GetComponentsInChildren<SkillButton>();
				foreach (SkillButton skillButton in componentsInChildren)
				{
					if (skillButton.CanWaste)
					{
						skillButton.WasteButton.GetComponent<Animator>().Play("TrashButton_On");
					}
				}
			}
			else
			{
				SkillButton[] componentsInChildren = BattleSystem.instance.ActWindow.Window.GetComponentsInChildren<SkillButton>();
				foreach (SkillButton skillButton2 in componentsInChildren)
				{
					if (skillButton2.CanWaste)
					{
						skillButton2.WasteButton.GetComponent<Animator>().Play("TrashButton_Off");
					}
				}
			}
		}
		BeforeMode = BattleSystem.instance.WasteMode;
	}

	public void Quit()
	{
		BattleSystem.instance.WasteMode = false;
		Ani.SetTrigger("Nomal");
		Ani.ResetTrigger("Click");
	}

	public void WasteAfter()
	{
		SkillButton[] componentsInChildren = BattleSystem.instance.ActWindow.Window.GetComponentsInChildren<SkillButton>();
		foreach (SkillButton skillButton in componentsInChildren)
		{
			if (skillButton.CanWaste != skillButton.BeforeWaste && !skillButton.CanWaste)
			{
				skillButton.WasteButton.GetComponent<Animator>().Play("TrashButton_Off");
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			BattleSystem.instance.WasteMode = !BattleSystem.instance.WasteMode;
			if (!BattleSystem.instance.WasteMode)
			{
				Ani.SetTrigger("Nomal");
				Ani.ResetTrigger("Click");
			}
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
