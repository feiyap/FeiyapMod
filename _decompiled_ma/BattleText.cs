using System.Collections;
using GameDataEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class BattleText : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public PrintText Ptext;

	public Animator Ani;

	private float _WaitSec;

	public void Update()
	{
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
			{
				Click();
			}
		}
		else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]))
		{
			Click();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			Click();
		}
	}

	private void OnDisable()
	{
		SelfDestroy();
	}

	public void SelfDestroy()
	{
		Object.Destroy(base.gameObject);
	}

	public static void InstFieldText(AllyWindow window, string Text)
	{
		InstFieldText(window.TextPos, Text);
	}

	public static IEnumerator InstFieldText_CO(AllyWindow window, string Text)
	{
		yield return FieldSystem.instance.StartCoroutine(InstFieldText_CO(window.TextPos, Text));
	}

	public static IEnumerator InstFieldText_CO(Transform Pos, string Text)
	{
		BattleText component = Misc.UIInst(UIManager.inst.BattleTalkTextUI, Pos).GetComponent<BattleText>();
		component.Ptext.TextInput(Text);
		yield return FieldSystem.instance.StartCoroutine(component.BattleTextOut());
	}

	public static void InstFieldText(Transform Pos, string Text)
	{
		BattleText component = Misc.UIInst(UIManager.inst.BattleTalkTextUI, Pos).GetComponent<BattleText>();
		component.Ptext.TextInput(Text);
		FieldSystem.instance.StartCoroutine(component.BattleTextOut());
	}

	public static BattleText CustomText(Vector3 Pos, string Text)
	{
		BattleText component = Misc.UIInst(UIManager.inst.BattleTalkTextUI, BattleSystem.instance.MainUICanvas.transform).GetComponent<BattleText>();
		component.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
		component.transform.rotation = Quaternion.identity;
		component.transform.position = Pos;
		component.transform.GetComponent<RectTransform>().localPosition -= new Vector3(150f, 0f, 0f);
		component.Ptext.TextInput(Text);
		BattleSystem.instance.BattleWaitList.Remove(component.gameObject);
		return component;
	}

	public static IEnumerator InstBattleText_Co(Vector3 Pos, string Text)
	{
		if (BattleSystem.instance.BattleExtended.Find((PassiveBase a) => a is EventBattle_TrialofTime) == null)
		{
			BattleText component = Misc.UIInst(UIManager.inst.BattleTalkTextUI, GameObject.FindGameObjectWithTag("3DUICanvas").transform).GetComponent<BattleText>();
			component.transform.localScale = new Vector3(1f, 1f, 1f);
			component.transform.rotation = Quaternion.identity;
			component.transform.position = Pos;
			component.Ptext.TextInput(Text);
			yield return component.BattleTextOut();
		}
	}

	public static IEnumerator InstBattleText_Co_NoWait(Vector3 Pos, string Text)
	{
		if (BattleSystem.instance.BattleExtended.Find((PassiveBase a) => a is EventBattle_TrialofTime) == null)
		{
			BattleText component = Misc.UIInst(UIManager.inst.BattleTalkTextUI, GameObject.FindGameObjectWithTag("3DUICanvas").transform).GetComponent<BattleText>();
			component.transform.localScale = new Vector3(1f, 1f, 1f);
			component.transform.rotation = Quaternion.identity;
			component.transform.position = Pos;
			component.Ptext.TextInput(Text);
			BattleSystem.instance.BattleWaitList.Remove(component.gameObject);
			yield return component.BattleTextOut();
		}
	}

	public static IEnumerator InstBattleText_Co(BattleChar EnemyChar, string Text, bool targetlook = false, int PlusYPos = 0, float DelayTime = 0f, bool NoWaitText = false)
	{
		if (BattleSystem.instance.BattleExtended.Find((PassiveBase a) => a is EventBattle_TrialofTime) == null && !EnemyChar.IsDead)
		{
			if (targetlook)
			{
				EnemyChar.TargetLook();
			}
			if (DelayTime != 0f)
			{
				yield return new WaitForSecondsRealtime(DelayTime);
			}
			if (NoWaitText)
			{
				yield return InstBattleText_Co_NoWait((EnemyChar as BattleEnemy).MyUIObject.custom.Head.transform.position + new Vector3(0f, PlusYPos, 0f), Text);
			}
			else
			{
				yield return InstBattleText_Co((EnemyChar as BattleEnemy).MyUIObject.custom.Head.transform.position + new Vector3(0f, PlusYPos, 0f), Text);
			}
		}
	}

	public static IEnumerator InstBattleTextAlly_Co(Vector3 Pos, string Text, bool Event = false)
	{
		if ((Event || !SaveManager.NowData.GameOptions.BattleAllyMute) && !(BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_TutorialBattle1) && !(BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_2_StoryOnly))
		{
			BattleText component = Misc.UIInst(UIManager.inst.BattleTalkTextUI, BattleSystem.instance.MainUICanvas.transform).GetComponent<BattleText>();
			BattleSystem.instance.BattleWaitList.Remove(component.gameObject);
			component.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
			component.transform.rotation = Quaternion.identity;
			component.transform.position = Pos;
			component.transform.GetComponent<RectTransform>().localPosition -= new Vector3(150f, 0f, 0f);
			component.Ptext.TextInput(Text);
			yield return component.BattleTextOut();
		}
	}

	public static IEnumerator InstBattleTextAlly_Co(BattleChar Ally, string Text, bool Event = false)
	{
		if (!Ally.IsDead)
		{
			yield return InstBattleTextAlly_Co(Ally.GetTopPos(), Text, Event);
		}
	}

	public IEnumerator BattleTextOut()
	{
		float WaitNumPlus = 0f;
		yield return new WaitForSecondsRealtime(0.1f);
		if (Ptext.TextString.Length >= 14)
		{
			WaitNumPlus = (Ptext.TextString.Length - 12) / 20;
		}
		while (!Ptext.init || !Ptext.OutEnd)
		{
			yield return new WaitForSecondsRealtime(0.1f);
		}
		yield return StartCoroutine(WaitForSecondSkip(2f + WaitNumPlus));
		End();
	}

	public static IEnumerator InstCampText_Co(Vector3 Pos, string Text, Transform CampTr)
	{
		BattleText component = Misc.UIInst(UIManager.inst.BattleTalkTextUI, CampTr).GetComponent<BattleText>();
		component.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
		component.transform.rotation = Camera.main.transform.rotation;
		component.transform.position = new Vector3(Pos.x - 1f, Pos.y + 2f, Pos.z);
		component.Ptext.TextInput(Text);
		yield return component.BattleTextOut();
	}

	public void End()
	{
		Ani.Play("BattleText_Off");
	}

	public void Click()
	{
		Ptext.TextUI.text = Ptext.TextString;
		_WaitSec = 0f;
	}

	public IEnumerator WaitForSecondSkip(float Second)
	{
		_WaitSec = Second;
		while ((double)_WaitSec > 0.0)
		{
			_WaitSec -= Time.deltaTime;
			yield return null;
		}
		yield return null;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Click();
	}
}
