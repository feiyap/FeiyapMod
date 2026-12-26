using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class TargetSelect : MonoBehaviour
{
	public Vector3 TargetPos;

	private Vector3 CF;

	private bool saveally = true;

	private Transform NowParant;

	public MonoBehaviour MainScript;

	private int PadIndex;

	public PadLayout p;

	private void Start()
	{
		NowParant = base.gameObject.transform.parent;
		if (BattleSystem.instance == null)
		{
			List<AllyWindow> list = new List<AllyWindow>();
			list = FieldSystem.instance.PartyWindow.FindAll((AllyWindow a) => a.gameObject.activeSelf);
			p = new PadLayout
			{
				UseBox = false,
				Index = GamepadManager.LayoutMax,
				CanChangeLayout = false,
				ColumnNum = list.Count,
				LayoutType = typeof(TargetSelect),
				TargetType = typeof(AllyWindow),
				CanMoveThroughManager = false
			};
			foreach (AllyWindow item in list)
			{
				p.Targets.Add(item.GetComponent<RectTransform>());
			}
		}
		else if (BattleSystem.instance.TargetSelecting)
		{
			List<BattleAlly> list2 = new List<BattleAlly>();
			list2 = BattleSystem.instance.AllyList.FindAll((BattleAlly a) => a.gameObject.activeSelf);
			p = new PadLayout
			{
				UseBox = false,
				Index = GamepadManager.LayoutMax,
				CanChangeLayout = false,
				ColumnNum = list2.Count,
				LayoutType = typeof(TargetSelect),
				TargetType = typeof(BattleAlly),
				CanMoveThroughManager = false
			};
			foreach (BattleAlly item2 in list2)
			{
				p.Targets.Add(item2.GetComponent<RectTransform>());
			}
		}
		if (p != null)
		{
			GamepadManager.Add(p);
		}
		if (!GamepadManager.IsPad)
		{
			return;
		}
		if (BattleSystem.instance != null)
		{
			if (!BattleSystem.instance.TargetSelecting)
			{
				return;
			}
			int num = 0;
			if (BattleSystem.instance.Targets.Count > BattleSystem.instance.PadTargetIndex)
			{
				num = BattleSystem.instance.PadTargetIndex;
			}
			GamepadManager.SetTargetIndex(num);
			if (p != null)
			{
				GamepadManager.ChangeLayout(p, IndexChange: true);
			}
			if (BattleSystem.instance.SelectedSkill != null)
			{
				PadIndex = num - 1;
				if (BattleSystem.instance.Targets[num] is BattleChar && (BattleSystem.instance.Targets.Count <= num || !BattleSystem.IsSelect((BattleChar)BattleSystem.instance.Targets[num], BattleSystem.instance.SelectedSkill)))
				{
					PadIndex = -1;
				}
				RightMove();
			}
		}
		else if (p != null)
		{
			GamepadManager.ChangeLayout(p, IndexChange: true);
			GamepadManager.SetTargetIndex(0);
		}
		ToolTipWindow.ToolTipDestroy();
	}

	private void Update()
	{
		base.transform.position = Vector3.SmoothDamp(base.transform.position, TargetPos, ref CF, 0.07f);
		if (FieldSystem.instance != null && BattleSystem.instance == null && !FieldSystem.instance.TargetSelecting)
		{
			Object.Destroy(base.gameObject);
		}
		if (FieldSystem.instance != null && FieldSystem.instance.TargetSelecting)
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 0f);
		}
		if (!(MainScript != null))
		{
			return;
		}
		if (BattleSystem.instance == null)
		{
			int count = FieldSystem.instance.PartyWindow.Count;
			for (int i = 0; i < count; i++)
			{
				if (FieldSystem.instance.PartyWindow[i] == MainScript)
				{
					PadIndex = i;
					break;
				}
			}
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
			{
				MainScript.SendMessage("Click", SendMessageOptions.DontRequireReceiver);
				ToolTipWindow.ToolTipDestroy();
			}
			if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
			{
				MainScript.SendMessage("RightMove", SendMessageOptions.DontRequireReceiver);
			}
			if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
			{
				MainScript.SendMessage("LeftMove", SendMessageOptions.DontRequireReceiver);
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]))
			{
				MainScript.SendMessage("Click", SendMessageOptions.DontRequireReceiver);
				ToolTipWindow.ToolTipDestroy();
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]))
			{
				MainScript.SendMessage("RightMove", SendMessageOptions.DontRequireReceiver);
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]))
			{
				MainScript.SendMessage("LeftMove", SendMessageOptions.DontRequireReceiver);
			}
		}
		if (GamepadManager.IsPad)
		{
			PadInput();
		}
	}

	private void PadInput()
	{
		if (BattleSystem.instance != null && !BattleSystem.instance.TargetSelecting)
		{
			return;
		}
		if (p != null && GamepadManager.Get() != p)
		{
			GamepadManager.ChangeLayout(p, IndexChange: true);
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT))
		{
			MainScript.SendMessage("RightMove", SendMessageOptions.DontRequireReceiver);
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT))
		{
			MainScript.SendMessage("LeftMove", SendMessageOptions.DontRequireReceiver);
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_UP) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_UP))
		{
			if (MainScript is SkillButton)
			{
				MainScript.SendMessage("LeftMove", SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				MainScript.SendMessage("UpMove", SendMessageOptions.DontRequireReceiver);
			}
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_DOWN) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_DOWN))
		{
			if (MainScript is SkillButton)
			{
				MainScript.SendMessage("RightMove", SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				MainScript.SendMessage("DownMove", SendMessageOptions.DontRequireReceiver);
			}
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			MainScript.SendMessage("Click", SendMessageOptions.DontRequireReceiver);
			ToolTipWindow.ToolTipDestroy();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			GamepadManager.Remove(p);
			if (BattleSystem.instance != null)
			{
				BattleSystem.instance.TargetSelectCancel();
			}
			else if (FieldSystem.instance != null)
			{
				FieldSystem.instance.Cancel();
			}
		}
	}

	public void Init(Vector3 Pos, bool Ally, MonoBehaviour MainScrip)
	{
		base.transform.position = Pos;
		TargetPos = Pos;
		MainScript = MainScrip;
	}

	public void NewPos(Vector3 Pos, bool Ally, MonoBehaviour MainScrip)
	{
		MainScript = MainScrip;
		TargetPos = Pos;
		if (saveally != Ally)
		{
			if (Ally)
			{
				base.gameObject.transform.SetParent(TargetSelects.ThisObject.transform);
			}
			else
			{
				base.gameObject.transform.SetParent(TargetSelects.TargetSelect3D.transform);
			}
			saveally = Ally;
			Misc.UIInit(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		GamepadManager.Remove(p);
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.ActWindow.Enemystatv.deleteView();
			BattleSystem.instance.ActWindow.STT.deleteView();
			TargetSelects.ControlTargetClear();
			if (!BattleSystem.instance.TargetSelecting)
			{
				TargetSelects.Clear();
			}
		}
	}

	private void LeftMove()
	{
		if (BattleSystem.instance == null)
		{
			PadIndex--;
			if (PadIndex < 0)
			{
				PadIndex = FieldSystem.instance.PartyWindow.Count - 1;
			}
			NewPos(FieldSystem.instance.PartyWindow[PadIndex].TargetSelectPos.position, Ally: true, FieldSystem.instance.PartyWindow[PadIndex]);
		}
		else if (BattleSystem.instance.SelectedSkill == null || (!(BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_enemy) && !(BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_ally)))
		{
			PadIndex--;
			if (PadIndex < 0)
			{
				PadIndex = BattleSystem.instance.Targets.Count - 1;
			}
			if (BattleSystem.instance.Targets[0] is SkillButton)
			{
				NewPos((BattleSystem.instance.Targets[PadIndex] as SkillButton).TargetPos.position, Ally: true, BattleSystem.instance.Targets[PadIndex]);
			}
			else if (BattleSystem.instance.Targets[PadIndex] is BattleAlly)
			{
				NewPos((BattleSystem.instance.Targets[PadIndex] as BattleAlly).GetTopPos(), Ally: true, BattleSystem.instance.Targets[PadIndex]);
				(BattleSystem.instance.Targets[PadIndex] as BattleAlly).PointerEnter();
			}
			else
			{
				NewPos((BattleSystem.instance.Targets[PadIndex] as BattleEnemy).GetTopPos(), Ally: false, BattleSystem.instance.Targets[PadIndex]);
				(BattleSystem.instance.Targets[PadIndex] as BattleEnemy).TargetLook();
				(BattleSystem.instance.Targets[PadIndex] as BattleEnemy).PointerEnter();
			}
		}
	}

	private void RightMove()
	{
		if (BattleSystem.instance == null)
		{
			PadIndex++;
			if (PadIndex > FieldSystem.instance.PartyWindow.Count - 1)
			{
				PadIndex = 0;
			}
			NewPos(FieldSystem.instance.PartyWindow[PadIndex].TargetSelectPos.position, Ally: true, FieldSystem.instance.PartyWindow[PadIndex]);
		}
		else if (BattleSystem.instance.SelectedSkill == null || (!(BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_enemy) && !(BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_ally)))
		{
			PadIndex++;
			if (PadIndex > BattleSystem.instance.Targets.Count - 1)
			{
				PadIndex = 0;
			}
			if (BattleSystem.instance.Targets[0] is SkillButton)
			{
				NewPos((BattleSystem.instance.Targets[PadIndex] as SkillButton).TargetPos.position, Ally: true, BattleSystem.instance.Targets[PadIndex]);
			}
			else if (BattleSystem.instance.Targets[PadIndex] is BattleAlly)
			{
				NewPos((BattleSystem.instance.Targets[PadIndex] as BattleAlly).GetTopPos(), Ally: true, BattleSystem.instance.Targets[PadIndex]);
				(BattleSystem.instance.Targets[PadIndex] as BattleAlly).PointerEnter();
			}
			else
			{
				NewPos((BattleSystem.instance.Targets[PadIndex] as BattleEnemy).GetTopPos(), Ally: false, BattleSystem.instance.Targets[PadIndex]);
				(BattleSystem.instance.Targets[PadIndex] as BattleEnemy).TargetLook();
				(BattleSystem.instance.Targets[PadIndex] as BattleEnemy).PointerEnter();
			}
		}
	}
}
