using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamepadManager : MonoBehaviour
{
	public enum AxisKeyCode
	{
		XBOX_LSTICK_UP,
		XBOX_LSTICK_DOWN,
		XBOX_LSTICK_LEFT,
		XBOX_LSTICK_RIGHT,
		XBOX_ARROW_UP,
		XBOX_ARROW_DOWN,
		XBOX_ARROW_LEFT,
		XBOX_ARROW_RIGHT,
		XBOX_LT,
		XBOX_RT
	}

	public delegate void ItemDel(ItemBase item);

	public enum EInputType
	{
		KEY,
		PAD
	}

	private class IndexComparer : IComparer<PadLayout>
	{
		public int Compare(PadLayout x, PadLayout y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			if (x.Index < y.Index)
			{
				return -1;
			}
			if (x.Index > y.Index)
			{
				return 1;
			}
			return 0;
		}
	}

	public static readonly KeyCode XBOX_A_KEY = KeyCode.JoystickButton0;

	public static readonly KeyCode XBOX_B_KEY = KeyCode.JoystickButton1;

	public static readonly KeyCode XBOX_X_KEY = KeyCode.JoystickButton2;

	public static readonly KeyCode XBOX_Y_KEY = KeyCode.JoystickButton3;

	public static readonly KeyCode XBOX_LB_KEY = KeyCode.JoystickButton4;

	public static readonly KeyCode XBOX_RB_KEY = KeyCode.JoystickButton5;

	public static readonly KeyCode XBOX_VIEW_KEY = KeyCode.JoystickButton6;

	public static readonly KeyCode XBOX_MENU_KEY = KeyCode.JoystickButton7;

	public static readonly KeyCode XBOX_LSTICK_KEY = KeyCode.JoystickButton8;

	public static readonly KeyCode XBOX_RSTICK_KEY = KeyCode.JoystickButton9;

	public static float XBOX_X_AXIS_LSTICK;

	public static float XBOX_Y_AXIS_LSTICK;

	public static float XBOX_X_AXIS_RSTICK;

	public static float XBOX_Y_AXIS_RSTICK;

	public static float XBOX_X_ARROW;

	public static float XBOX_Y_ARROW;

	public static bool PadDelay;

	public static float XBOX_LT_KEY;

	public static float XBOX_RT_KEY;

	private static float HoldingTime;

	public static bool IsLayoutMode = false;

	public ItemDel ItemSelectDel;

	public static bool LayoutStop = false;

	public static bool PauseOn = false;

	public static bool IsCursorMode = false;

	public static bool CursorStop = false;

	public static bool LayoutClickStop = false;

	public static bool ItemMoveOn = false;

	public static bool GamepadWait = false;

	public const float LeastKeyValue = 0.65f;

	public static EInputType NowType;

	private EInputType PrevType;

	public static GamepadManager inst = null;

	private static List<PadLayout> Layouts = new List<PadLayout>();

	private static List<PadLayout> TempLayouts = new List<PadLayout>();

	public static PadBox _PadBox;

	private static PadLayout NowLayout;

	private static PadLayout PrevLayout;

	private static int LayoutIndex;

	private static int TargetIndex;

	public static VirtualCursor _VCursor;

	public static float CursorSpeed = 5f;

	public static bool PadOn => SaveManager.NowData.GameOptions.GamepadOn;

	public static bool IsPad => NowType == EInputType.PAD;

	public static bool IsPadKeyDown
	{
		get
		{
			if (!Input.GetKeyDown(XBOX_A_KEY) && !Input.GetKeyDown(XBOX_X_KEY) && !Input.GetKeyDown(XBOX_B_KEY))
			{
				return Input.GetKeyDown(XBOX_Y_KEY);
			}
			return true;
		}
	}

	public static bool IsPadDetect
	{
		get
		{
			if (!Input.GetKeyDown(XBOX_A_KEY) && !Input.GetKeyDown(XBOX_B_KEY) && !Input.GetKeyDown(XBOX_X_KEY) && !Input.GetKeyDown(XBOX_Y_KEY) && !Input.GetKeyDown(XBOX_LB_KEY) && !Input.GetKeyDown(XBOX_RB_KEY) && !Input.GetKeyDown(XBOX_VIEW_KEY) && !Input.GetKeyDown(XBOX_MENU_KEY) && !Input.GetKeyDown(XBOX_LSTICK_KEY) && !Input.GetKeyDown(XBOX_RSTICK_KEY) && XBOX_X_AXIS_LSTICK != 1f && XBOX_X_AXIS_LSTICK != -1f && XBOX_Y_AXIS_LSTICK != 1f && XBOX_Y_AXIS_LSTICK != -1f && XBOX_X_AXIS_RSTICK != 1f && XBOX_X_AXIS_RSTICK != -1f && XBOX_Y_AXIS_RSTICK != -1f && XBOX_Y_AXIS_RSTICK != 1f && XBOX_LT_KEY != 1f && XBOX_RT_KEY != 1f && XBOX_X_ARROW != 1f && XBOX_X_ARROW != -1f && XBOX_Y_ARROW != 1f)
			{
				return XBOX_Y_ARROW == -1f;
			}
			return true;
		}
	}

	public static int LayoutMax
	{
		get
		{
			if (Layouts.Count > 0)
			{
				return Layouts.Count;
			}
			return 2;
		}
	}

	public static int TargetMax
	{
		get
		{
			if (Layouts.Count > 0 && Layouts[LayoutIndex].Targets.Count > 0)
			{
				return Layouts[LayoutIndex].Targets.Count - 1;
			}
			return 0;
		}
	}

	public static bool GetAxisDown(AxisKeyCode keycode)
	{
		if (PadDelay)
		{
			return false;
		}
		if (!PadOn)
		{
			return false;
		}
		switch (keycode)
		{
		case AxisKeyCode.XBOX_LSTICK_UP:
			if (Input.GetAxis("PadY_L") > 0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_LSTICK_DOWN:
			if (Input.GetAxis("PadY_L") < -0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_LSTICK_LEFT:
			if (Input.GetAxis("PadX_L") < -0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_LSTICK_RIGHT:
			if (Input.GetAxis("PadX_L") > 0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_ARROW_UP:
			if (Input.GetAxisRaw("PadArrowY") > 0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_ARROW_RIGHT:
			if (Input.GetAxisRaw("PadArrowX") > 0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_ARROW_DOWN:
			if (Input.GetAxisRaw("PadArrowY") < -0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_ARROW_LEFT:
			if (Input.GetAxisRaw("PadArrowX") < -0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_LT:
			if (Input.GetAxisRaw("Pad_LT") > 0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		case AxisKeyCode.XBOX_RT:
			if (Input.GetAxisRaw("Pad_RT") > 0.65f)
			{
				PadDelay = true;
				return true;
			}
			break;
		}
		return false;
	}

	public static bool IsTargetNotItemWithKey(KeyCode key)
	{
		if (Input.GetKeyDown(key))
		{
			return !NowLayout.TargetType.Equals(typeof(ItemSlot));
		}
		return false;
	}

	public static bool IsTargetNotItem()
	{
		return !NowLayout.TargetType.Equals(typeof(ItemSlot));
	}

	public static bool IsTarget_NoItem_or_ItemIsNull()
	{
		bool flag;
		try
		{
			flag = NowLayout.Targets[TargetIndex].GetComponent<ItemSlot>().Item == null;
		}
		catch
		{
			flag = false;
		}
		return !NowLayout.TargetType.Equals(typeof(ItemSlot)) || flag;
	}

	private void Awake()
	{
		if (inst != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (inst == null)
		{
			inst = this;
		}
		UnityEngine.Object.DontDestroyOnLoad(this);
	}

	private void Update()
	{
		if (!PadOn)
		{
			NowType = EInputType.KEY;
			IsCursorMode = false;
			IsLayoutMode = false;
			LayoutStop = false;
			if (_PadBox != null)
			{
				ToolTipWindow.ToolTipDestroy();
				NowLayout = null;
				PrevLayout = null;
				UnityEngine.Object.Destroy(_PadBox.gameObject);
			}
			if (PrevType == EInputType.PAD)
			{
				PrevType = EInputType.KEY;
				ControlTooltip.AllControlTooltip.ForEach(delegate(ControlTooltip v)
				{
					v.Init();
				});
				ToolTipWindow.ToolTipDestroy();
			}
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
			return;
		}
		XBOX_X_AXIS_LSTICK = Input.GetAxis("PadX_L");
		XBOX_Y_AXIS_LSTICK = Input.GetAxis("PadY_L");
		XBOX_X_AXIS_RSTICK = Input.GetAxis("PadX_R");
		XBOX_Y_AXIS_RSTICK = Input.GetAxis("PadY_R");
		XBOX_LT_KEY = Input.GetAxisRaw("Pad_LT");
		XBOX_RT_KEY = Input.GetAxisRaw("Pad_RT");
		if (IsPadDetect)
		{
			NowType = EInputType.PAD;
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
			if (PrevType == EInputType.KEY)
			{
				PrevType = EInputType.PAD;
				ControlTooltip.AllControlTooltip.ForEach(delegate(ControlTooltip v)
				{
					v.Init();
				});
				ToolTipWindow.ToolTipDestroy();
			}
		}
		else if (Input.anyKeyDown)
		{
			NowType = EInputType.KEY;
			IsCursorMode = false;
			IsLayoutMode = false;
			LayoutStop = false;
			if (_PadBox != null)
			{
				ToolTipWindow.ToolTipDestroy();
				NowLayout = null;
				PrevLayout = null;
				UnityEngine.Object.Destroy(_PadBox.gameObject);
			}
			if (PrevType == EInputType.PAD)
			{
				PrevType = EInputType.KEY;
				ControlTooltip.AllControlTooltip.ForEach(delegate(ControlTooltip v)
				{
					v.Init();
				});
				ToolTipWindow.ToolTipDestroy();
			}
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
		if (IsCursorMode && (Input.GetKeyDown(XBOX_A_KEY) || Input.GetKeyDown(XBOX_X_KEY) || Input.GetKeyDown(XBOX_Y_KEY) || Input.GetKeyDown(XBOX_LB_KEY) || Input.GetKeyDown(XBOX_RB_KEY) || Input.GetKeyDown(XBOX_VIEW_KEY) || Input.GetKeyDown(XBOX_MENU_KEY) || Input.GetKeyDown(XBOX_LSTICK_KEY) || XBOX_X_AXIS_LSTICK == 1f || XBOX_X_AXIS_LSTICK == -1f || XBOX_Y_AXIS_LSTICK == 1f || XBOX_Y_AXIS_LSTICK == -1f || XBOX_LT_KEY == 1f || XBOX_RT_KEY == 1f || XBOX_X_ARROW == 1f || XBOX_X_ARROW == -1f || XBOX_Y_ARROW == 1f || XBOX_Y_ARROW == -1f))
		{
			IsCursorMode = false;
			if (!LayoutStop)
			{
				if (Layouts.Count > 0)
				{
					IsLayoutMode = true;
				}
				else
				{
					IsLayoutMode = false;
				}
			}
			if ((bool)_VCursor)
			{
				UnityEngine.Object.Destroy(_VCursor.gameObject);
			}
		}
		if (XBOX_X_AXIS_LSTICK > 0.65f && IsLayoutMode)
		{
			XBOX_X_ARROW = 1f;
		}
		else if (XBOX_X_AXIS_LSTICK < -0.65f && IsLayoutMode)
		{
			XBOX_X_ARROW = -1f;
		}
		else
		{
			XBOX_X_ARROW = Input.GetAxisRaw("PadArrowX");
		}
		if (XBOX_Y_AXIS_LSTICK > 0.65f && IsLayoutMode)
		{
			XBOX_Y_ARROW = 1f;
		}
		else if (XBOX_Y_AXIS_LSTICK < -0.65f && IsLayoutMode)
		{
			XBOX_Y_ARROW = -1f;
		}
		else
		{
			XBOX_Y_ARROW = Input.GetAxisRaw("PadArrowY");
		}
		if (XBOX_RT_KEY == 0f && XBOX_LT_KEY == 0f && XBOX_X_ARROW == 0f && XBOX_Y_ARROW == 0f && Mathf.Abs(XBOX_X_AXIS_LSTICK) < 0.65f && Mathf.Abs(XBOX_Y_AXIS_LSTICK) < 0.65f)
		{
			PadDelay = false;
			HoldingTime = 0f;
		}
		if (PadDelay)
		{
			HoldingTime += Time.deltaTime;
		}
		if (HoldingTime >= 0.4f)
		{
			PadDelay = false;
			HoldingTime = 0.3f;
		}
		InputAction();
	}

	public static VirtualCursor InstantiateCursor()
	{
		if (UIManager.inst != null)
		{
			VirtualCursor component = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Pad/VirtualCursor"), UIManager.inst.MainCanvas.transform).GetComponent<VirtualCursor>();
			component.transform.SetAsLastSibling();
			return component;
		}
		if (UnityEngine.Object.FindObjectOfType<MainSceneScript>() != null)
		{
			VirtualCursor component2 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Pad/VirtualCursor"), UnityEngine.Object.FindObjectOfType<MainSceneScript>().MainCanvas.transform).GetComponent<VirtualCursor>();
			component2.transform.SetAsLastSibling();
			return component2;
		}
		VirtualCursor component3 = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Pad/VirtualCursor")).GetComponent<VirtualCursor>();
		component3.transform.SetAsLastSibling();
		return component3;
	}

	public static PadBox InstantiateBox(Transform _Parent, Vector2 _Scale)
	{
		PadBox component = UnityEngine.Object.Instantiate(Resources.Load("Pad/PadBox") as GameObject, _Parent).GetComponent<PadBox>();
		component.GetComponent<RectTransform>().sizeDelta = _Scale;
		component.Move(Vector2.zero, _Scale);
		return component;
	}

	public static void ItemMoveSet()
	{
		TempLayouts.AddRange(Layouts);
		Layouts = TempLayouts.Where((PadLayout v) => v.TargetType.Equals(typeof(ItemSlot))).ToList();
	}

	public static void ItemMoveEnd()
	{
		if (TempLayouts.Count != 0)
		{
			Layouts.Clear();
			Layouts.AddRange(TempLayouts);
			TempLayouts.Clear();
		}
	}

	public static void LayoutReset()
	{
		Layouts.Clear();
		IsLayoutMode = false;
		LayoutStop = false;
		NowLayout = null;
		PrevLayout = null;
		ListClear();
		SetTargetIndex(0);
		if (_PadBox != null)
		{
			UnityEngine.Object.Destroy(_PadBox.gameObject);
		}
		if (_VCursor != null)
		{
			UnityEngine.Object.Destroy(_VCursor.gameObject);
		}
	}

	public static List<PadLayout> GetList()
	{
		return Layouts;
	}

	public static void AddRange(List<PadLayout> p)
	{
		Layouts.AddRange(p);
	}

	public static void ListClear()
	{
		Layouts.Clear();
	}

	public static PadLayout Get()
	{
		return NowLayout;
	}

	public static void Set(PadLayout p)
	{
		NowLayout = p;
	}

	public static void SetPrev(PadLayout p)
	{
		PrevLayout = p;
	}

	public static RectTransform GetTarget()
	{
		if (NowLayout == null)
		{
			Debug.Log("Layout Null");
			return null;
		}
		if (NowLayout.Targets == null)
		{
			Debug.Log("Target Null");
			return null;
		}
		if (TargetIndex >= NowLayout.Targets.Count)
		{
			Debug.Log("Target 0");
			return null;
		}
		return NowLayout.Targets[TargetIndex];
	}

	public static void Add(PadLayout p, bool change = false)
	{
		Layouts.Add(p);
		if (IsLayoutMode && change)
		{
			inst.StartCoroutine(inst.Co_ChangeLayout(p));
		}
		Layouts.Sort(new IndexComparer());
	}

	public static void AddTo(PadLayout p, int index, bool change = false)
	{
		Layouts.Insert(index, p);
		if (IsLayoutMode && change)
		{
			inst.StartCoroutine(inst.Co_ChangeLayout(p));
		}
		Layouts.Sort(new IndexComparer());
	}

	public static void AlwaysAdd(PadLayout p)
	{
		if (!Find(p))
		{
			Add(p);
		}
	}

	public static void MaintainLayout(PadLayout p)
	{
		if (NowLayout != p)
		{
			ChangeLayout(p, IndexChange: true);
		}
	}

	public static void RemoveOne(PadLayout p)
	{
		if (Layouts.Find((PadLayout a) => a == p) != null)
		{
			Layouts.Remove(p);
		}
	}

	public static void Remove(int index)
	{
		Layouts.RemoveAt(index);
		RefreshList();
	}

	public static void Remove(PadLayout p)
	{
		if (Layouts.Find((PadLayout a) => a == p) != null)
		{
			Layouts.Remove(p);
			RefreshList();
		}
	}

	public static void Remove(List<PadLayout> p)
	{
		bool flag = false;
		foreach (PadLayout i in p)
		{
			if (Layouts.Find((PadLayout a) => a == i) != null)
			{
				flag = true;
				Layouts.Remove(i);
			}
		}
		if (flag)
		{
			RefreshList();
		}
	}

	public static int GetIndex(PadLayout p)
	{
		int result = 0;
		for (int i = 0; i < Layouts.Count; i++)
		{
			if (Layouts[i] != null && Layouts[i].Index == p.Index)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static bool Find(PadLayout p)
	{
		bool result = false;
		if (Layouts.Find((PadLayout a) => a == p) != null)
		{
			result = true;
		}
		return result;
	}

	public static List<PadLayout> FindWithLayoutType(Type type)
	{
		List<PadLayout> list = new List<PadLayout>();
		foreach (PadLayout layout in Layouts)
		{
			if (layout != null && layout.LayoutType.Equals(type))
			{
				list.Add(layout);
				break;
			}
		}
		return list;
	}

	public static List<PadLayout> FindWithTargetType(Type type)
	{
		List<PadLayout> list = new List<PadLayout>();
		foreach (PadLayout layout in Layouts)
		{
			if (layout.TargetType.Equals(type))
			{
				list.Add(layout);
				break;
			}
		}
		return list;
	}

	public static bool TypeExist(params Type[] types)
	{
		bool result = false;
		foreach (Type type in types)
		{
			foreach (PadLayout layout in Layouts)
			{
				if (layout != null && type.Equals(layout.LayoutType))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static bool TypeExistTargetType(params Type[] types)
	{
		bool result = false;
		foreach (Type type in types)
		{
			foreach (PadLayout layout in Layouts)
			{
				if (layout != null && type.Equals(layout.TargetType))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private static IEnumerator Co_RefreshTarget()
	{
		yield return null;
		yield return null;
		yield return null;
		foreach (PadLayout layout in Layouts)
		{
			if (layout == null || layout.Targets.Count == 0)
			{
				continue;
			}
			List<RectTransform> list = new List<RectTransform>();
			foreach (RectTransform target in layout.Targets)
			{
				if ((bool)target)
				{
					list.Add(target);
				}
			}
			if (list.Count > 0)
			{
				layout.Targets = list;
			}
		}
	}

	public static void RefreshTarget()
	{
		inst.StartCoroutine(Co_RefreshTarget());
	}

	public static void RefreshList()
	{
		List<PadLayout> list = new List<PadLayout>();
		for (int i = 0; i < Layouts.Count; i++)
		{
			bool flag = false;
			if (Layouts[i] == null || list.Contains(Layouts[i]))
			{
				continue;
			}
			if (Layouts[i].DontDestroy)
			{
				flag = true;
			}
			for (int j = 0; j < Layouts[i].Targets.Count; j++)
			{
				if ((bool)Layouts[i].Targets[j])
				{
					flag = true;
					break;
				}
			}
			if (flag && Layouts[i] != null)
			{
				list.Add(Layouts[i]);
			}
		}
		list.Sort(new IndexComparer());
		Layouts.Clear();
		Layouts = list;
		if (PrevLayout != null && Find(PrevLayout))
		{
			ChangeLayout(PrevLayout, IndexChange: true);
		}
		else if (BattleSystem.instance != null)
		{
			if (BattleSystem.instance.BattleLayout != null && BattleSystem.instance.BattleLayout.Count > 0 && BattleSystem.instance.BattleLayout["SkillLayout"] != null)
			{
				if (BattleSystem.instance.BattleLayout["SkillLayout"].Targets.Count > 0 && !TypeExist(typeof(RewardInven), typeof(UnlockWindow)))
				{
					ChangeLayout(BattleSystem.instance.BattleLayout["SkillLayout"], IndexChange: true);
				}
				else
				{
					ChangeLayout(inst.GetFirstLayout());
				}
			}
		}
		else if (Layouts.Count > 0)
		{
			ChangeLayout(inst.GetLastLayout());
		}
	}

	private IEnumerator Co_ChangeLayout(PadLayout p, bool IndexChange = false)
	{
		yield return null;
		ChangeLayout(p, IndexChange);
	}

	public static void ChangeLayout(PadLayout p, bool IndexChange = false)
	{
		if (p == null)
		{
			return;
		}
		if (NowLayout != null && NowLayout.Targets.Count > 0)
		{
			foreach (RectTransform target in NowLayout.Targets)
			{
				if ((bool)target)
				{
					if (target.GetComponent<IPointerExitHandler>() != null)
					{
						target.GetComponent<IPointerExitHandler>().OnPointerExit(null);
					}
					if (target.GetComponent<EventTrigger>() != null)
					{
						target.GetComponent<EventTrigger>().OnPointerExit(null);
					}
					if (target.GetComponent<Button>() != null)
					{
						target.GetComponent<Button>().OnPointerExit(null);
					}
					if (target.GetComponent<ButtonHighliteV2>() != null)
					{
						target.GetComponent<ButtonHighliteV2>().OnPointerExit(null);
					}
					if (target.GetComponent<ButtonHighlite>() != null)
					{
						target.GetComponent<ButtonHighlite>().OnPointerExit(null);
					}
				}
			}
		}
		if (BattleSystem.instance != null && NowLayout == BattleSystem.instance.SkillBuffLayout)
		{
			TargetIndex = BattleSystem.instance.buffIndex;
		}
		PrevLayout = NowLayout;
		NowLayout = p;
		if (ItemMoveOn && !NowLayout.TargetType.Equals(typeof(ItemSlot)))
		{
			inst.ItemActReset();
		}
		if (Layouts.Count > 1)
		{
			Type type = (Type)NowLayout.LayoutType;
			if (type.BaseType.Equals(typeof(UI)) && !Convert.ToBoolean(type.GetMember("GetThisActive")[0].MemberType))
			{
				ChangeLayout(Next: true);
				return;
			}
		}
		if (IndexChange)
		{
			for (int i = 0; i < Layouts.Count; i++)
			{
				if (Layouts[i] == p)
				{
					LayoutIndex = i;
					break;
				}
			}
		}
		if (NowLayout.ForceTargetFirst)
		{
			TargetIndex = 0;
		}
		ToolTipWindow.ToolTipDestroy();
		inst.StartCoroutine(inst.Co_MoveAfterAct(TargetIndex, SizeChange: false));
	}

	public static void ChangeLayout(bool Next, bool Force = false, int RepeatNum = 0)
	{
		if (Layouts.Count <= 1)
		{
			return;
		}
		if (!NowLayout.CanChangeLayout && !Force)
		{
			if (TargetIndex < 0)
			{
				TargetIndex = 0;
			}
			else if (TargetIndex > NowLayout.Targets.Count - 1)
			{
				TargetIndex = NowLayout.Targets.Count - 1;
			}
			inst.MoveAfterAct(TargetIndex, NowLayout.SizeChange);
			return;
		}
		if (Next)
		{
			if (!NowLayout.CanChangeLayoutNext && !Force)
			{
				TargetIndex = NowLayout.Targets.Count - 1;
				inst.MoveAfterAct(TargetIndex, NowLayout.SizeChange);
				return;
			}
			LayoutIndex++;
			if (LayoutIndex > Layouts.Count - 1)
			{
				LayoutIndex = 0;
			}
			TargetIndex = 0;
		}
		else
		{
			if (!NowLayout.CanChangeLayoutPrev && !Force)
			{
				TargetIndex = 0;
				inst.MoveAfterAct(TargetIndex, NowLayout.SizeChange);
				return;
			}
			LayoutIndex--;
			if (LayoutIndex < 0)
			{
				LayoutIndex = Layouts.Count - 1;
			}
			TargetIndex = Layouts[LayoutIndex].Targets.Count - 1;
		}
		int num = RepeatNum;
		if (Layouts[LayoutIndex].Targets.Count == 0 && Layouts.Count > num)
		{
			num++;
			ChangeLayout(Next, Force: false, num);
		}
		else
		{
			ChangeLayout(Layouts[LayoutIndex], IndexChange: true);
		}
	}

	public static void ChangeLayout(int index, bool IndexChange = true)
	{
		if (index > Layouts.Count - 1)
		{
			index = Layouts.Count - 1;
		}
		ChangeLayout(Layouts[index], IndexChange);
	}

	public static Vector2 InputWithScaledRadialDeadZone(float horizontalInput, float verticalInput, float deadzone)
	{
		Vector2 vector = new Vector2(horizontalInput, verticalInput);
		if (vector.magnitude < deadzone)
		{
			return Vector2.zero;
		}
		return vector.normalized * ((vector.magnitude - deadzone) / (1f - deadzone));
	}

	public static void SetTargetIndex(int s)
	{
		TargetIndex = s;
	}

	public static int GetTargetIndex()
	{
		return TargetIndex;
	}

	public PadLayout GetFirstLayout()
	{
		PadLayout result = null;
		foreach (PadLayout layout in Layouts)
		{
			if (layout != null)
			{
				result = layout;
				break;
			}
		}
		return result;
	}

	public PadLayout GetLastLayout()
	{
		PadLayout result = null;
		for (int num = Layouts.Count - 1; num >= 0; num--)
		{
			if (Layouts[num] != null && Layouts[num].Targets.Count != 0)
			{
				result = Layouts[num];
				break;
			}
		}
		return result;
	}

	private bool CheckTargetsNull()
	{
		if (Layouts.Count == 0)
		{
			return true;
		}
		foreach (PadLayout layout in Layouts)
		{
			if (layout == null)
			{
				return true;
			}
			foreach (RectTransform target in layout.Targets)
			{
				if (!target)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void PadBoxDelete()
	{
		if (_PadBox != null)
		{
			ToolTipWindow.ToolTipDestroy();
			NowLayout = null;
			PrevLayout = null;
			UnityEngine.Object.Destroy(_PadBox.gameObject);
		}
	}

	public void ItemActReset()
	{
		_PadBox.ItemData.enddrag(Leftbutton: true);
		ItemMoveOn = false;
		ItemMoveEnd();
	}

	private void InputAction()
	{
		if (!IsPad)
		{
			IsCursorMode = false;
			if (_VCursor != null)
			{
				UnityEngine.Object.Destroy(_VCursor.gameObject);
			}
			IsLayoutMode = false;
			if (_PadBox != null)
			{
				UnityEngine.Object.Destroy(_PadBox.gameObject);
			}
			return;
		}
		if (Input.GetKeyDown(XBOX_MENU_KEY))
		{
			IsCursorMode = false;
			if (UIManager.inst != null)
			{
				if (PauseOn)
				{
					if ((bool)UIManager.NowActiveUI)
					{
						UIManager.NowActiveUI.Delete();
					}
					PauseOn = false;
					return;
				}
				if (!UIManager.inst.PauseWindowOpenCheck() && (!PlayData.GameStarted || SaveManager.NowData.ViewReti || PlayData.StoryPart || PlayData.TempBattleTeam.AliveChars.Count != 1))
				{
					UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PauseUI, AddressableLoadManager.ManageType.None);
					PauseOn = true;
				}
			}
		}
		if (!IsPad)
		{
			IsCursorMode = false;
		}
		if (!CursorStop)
		{
			if (Mathf.Abs(XBOX_X_AXIS_RSTICK) >= 0.65f && Mathf.Abs(XBOX_Y_AXIS_RSTICK) >= 0.65f && IsPad)
			{
				if (UnityEngine.Object.FindObjectOfType<OptionSetting>() != null || UnityEngine.Object.FindObjectOfType<PauseWindow>() != null)
				{
					IsCursorMode = false;
					if (_VCursor != null)
					{
						UnityEngine.Object.Destroy(_VCursor.gameObject);
					}
					return;
				}
				IsCursorMode = true;
				if (IsLayoutMode && NowLayout != null)
				{
					foreach (RectTransform target2 in NowLayout.Targets)
					{
						if (target2.GetComponent<IPointerExitHandler>() != null)
						{
							target2.GetComponent<IPointerExitHandler>().OnPointerExit(null);
						}
						if (target2.GetComponent<EventTrigger>() != null)
						{
							target2.GetComponent<EventTrigger>().OnPointerExit(null);
						}
						if (target2.GetComponent<Button>() != null)
						{
							target2.GetComponent<Button>().OnPointerExit(null);
						}
						if (target2.GetComponent<ButtonHighliteV2>() != null)
						{
							target2.GetComponent<ButtonHighliteV2>().OnPointerExit(null);
						}
						if (target2.GetComponent<ButtonHighlite>() != null)
						{
							target2.GetComponent<ButtonHighlite>().OnPointerExit(null);
						}
					}
				}
			}
			if (IsCursorMode)
			{
				IsLayoutMode = false;
				if (_PadBox != null)
				{
					UnityEngine.Object.Destroy(_PadBox.gameObject);
				}
				if (Input.GetKeyDown(XBOX_B_KEY))
				{
					IsCursorMode = false;
					IsLayoutMode = false;
				}
				if (_VCursor == null)
				{
					_VCursor = InstantiateCursor();
					if ((bool)_PadBox)
					{
						UnityEngine.Object.Destroy(_PadBox.gameObject);
					}
				}
				else
				{
					float x = ((Mathf.Abs(XBOX_X_AXIS_RSTICK) > 0.25f) ? XBOX_X_AXIS_RSTICK : 0f);
					float y = ((Mathf.Abs(XBOX_Y_AXIS_RSTICK) > 0.25f) ? XBOX_Y_AXIS_RSTICK : 0f);
					_VCursor.transform.Translate(new Vector3(x, y) * CursorSpeed * Time.deltaTime, Space.Self);
					RectTransform component = _VCursor.GetComponent<RectTransform>();
					Vector2 sizeDelta = component.sizeDelta;
					Vector2 vector = ((!(UIManager.inst != null)) ? new Vector2(1920f, 1080f) : UIManager.inst.MainCanvas.GetComponent<CanvasScaler>().referenceResolution);
					Vector2 vector2 = component.localPosition;
					float min = 0f - (vector.x / 2f - sizeDelta.x / 2f);
					float max = vector.x / 2f - sizeDelta.x / 2f;
					float min2 = 0f - (vector.y / 2f - sizeDelta.y / 2f);
					float max2 = vector.y / 2f - sizeDelta.y / 2f;
					vector2.x = Mathf.Clamp(vector2.x, min, max);
					vector2.y = Mathf.Clamp(vector2.y, min2, max2);
					component.localPosition = vector2;
				}
				if (_VCursor == null)
				{
					IsCursorMode = false;
					IsLayoutMode = false;
				}
			}
			else if ((bool)_VCursor)
			{
				UnityEngine.Object.Destroy(_VCursor.gameObject);
				return;
			}
		}
		else if ((bool)_VCursor)
		{
			UnityEngine.Object.Destroy(_VCursor.gameObject);
			return;
		}
		if (UIManager.inst != null && UIManager.GetIsdialogue && FindWithLayoutType(typeof(PauseWindow)).Count == 0)
		{
			IsLayoutMode = false;
			if (_PadBox != null)
			{
				ToolTipWindow.ToolTipDestroy();
				NowLayout = null;
				PrevLayout = null;
				UnityEngine.Object.Destroy(_PadBox.gameObject);
			}
		}
		else
		{
			if (LayoutStop || (FieldSystem.instance != null && FieldSystem.instance.MiniMap.MapMode))
			{
				return;
			}
			if (Input.GetKeyDown(XBOX_B_KEY) && ItemMoveOn)
			{
				ItemActReset();
			}
			bool flag = XBOX_RT_KEY == 1f;
			bool flag2 = XBOX_LT_KEY == 1f;
			if ((flag || flag2) && !PadDelay)
			{
				PadDelay = true;
				if (UIManager.inst != null && !UIManager.inst.CharstatUI.activeInHierarchy && TypeExist(typeof(CharStatV4)))
				{
					ListClear();
				}
				if (StageSystem.instance != null && (StageSystem.instance.enabled || UnityEngine.Object.FindObjectOfType<MasterSDMap2>() != null) && !TypeExist(typeof(FriendShipUI), typeof(SelectGiftUI), typeof(FriendShipVendingUI), typeof(CharSelectMainUIV2)) && !TypeExistTargetType(typeof(BattleEnemy)) && PartyInventory.Ins != null)
				{
					PartyInventory.Ins.PassiveLayoutUpdate = true;
					if (!Find(PartyInventory.Ins.InvenLayout) && PartyInventory.Ins.InvenLayout != null)
					{
						Add(PartyInventory.Ins.InvenLayout);
						PartyInventory.Ins.PassiveLayoutUpdate = true;
					}
				}
				if (CheckTargetsNull())
				{
					RefreshList();
				}
				if (Layouts.Count == 0)
				{
					return;
				}
				if (IsLayoutMode)
				{
					if (flag)
					{
						ChangeLayout(Next: true, NowLayout.ChangeOnlyLTRT);
						return;
					}
					if (flag2)
					{
						ChangeLayout(Next: false, NowLayout.ChangeOnlyLTRT);
						return;
					}
				}
				IsLayoutMode = true;
			}
			if (FieldSystem.instance != null && FieldSystem.instance.Playercontrol.enabled && BattleSystem.instance == null && Input.GetKeyDown(XBOX_B_KEY))
			{
				ToolTipWindow.ToolTipDestroy();
				IsLayoutMode = false;
			}
			if (BattleSystem.instance != null && IsPad && !IsCursorMode && BattleSystem.instance.ActWindow.On && BattleSystem.instance.BattleLayout.ContainsKey("SkillLayout") && BattleSystem.instance.BattleLayout["SkillLayout"].Targets.Count > 0)
			{
				IsLayoutMode = true;
			}
			if (!IsLayoutMode)
			{
				PadBoxDelete();
				return;
			}
			if (_PadBox == null)
			{
				TargetIndex = 0;
				if (StageSystem.instance != null && StageSystem.instance.enabled && BattleSystem.instance == null)
				{
					if (NowLayout == null || !Find(NowLayout))
					{
						if (Find(PartyInventory.Ins.InvenLayout) && (flag || flag2))
						{
							NowLayout = PartyInventory.Ins.InvenLayout;
						}
						else if (Find(PrevLayout))
						{
							NowLayout = PrevLayout;
						}
						else
						{
							NowLayout = GetFirstLayout();
						}
					}
				}
				else if (BattleSystem.instance != null && BattleSystem.instance.BattleLayout.ContainsKey("SkillLayout") && !TypeExist(typeof(RewardInven)))
				{
					if (BattleSystem.instance.BattleLayout["SkillLayout"].Targets.Count > 0)
					{
						NowLayout = BattleSystem.instance.BattleLayout["SkillLayout"];
					}
				}
				else if (BattleSystem.instance != null && TypeExist(typeof(RewardInven)))
				{
					NowLayout = Layouts.Where((PadLayout v) => v.LayoutType.Equals(typeof(RewardInven))).LastOrDefault();
				}
				else
				{
					NowLayout = GetFirstLayout();
				}
				if (NowLayout == null)
				{
					return;
				}
				LayoutIndex = GetIndex(NowLayout);
				if (NowLayout.Targets.Count > 0)
				{
					if (NowLayout.Size == Vector2.zero)
					{
						_PadBox = InstantiateBox(NowLayout.Targets[0], new Vector2(80f, 80f));
					}
					else
					{
						_PadBox = InstantiateBox(NowLayout.Targets[0], NowLayout.Size);
					}
					if (NowLayout.UseBox)
					{
						_PadBox.image.color = new Color(1f, 1f, 1f, 1f);
					}
					else
					{
						_PadBox.image.color = new Color(1f, 1f, 1f, 0f);
					}
					_PadBox.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
				}
				if ((bool)_VCursor)
				{
					IsCursorMode = false;
					UnityEngine.Object.Destroy(_VCursor.gameObject);
				}
				MoveAfterAct(0, NowLayout.SizeChange);
			}
			if (!NowLayout.CanMoveThroughManager)
			{
				return;
			}
			if (!PadDelay)
			{
				_ = NowLayout.Targets.Count % NowLayout.ColumnNum;
				if (XBOX_X_ARROW == -1f || Input.GetKeyDown(KeyCode.A))
				{
					if (NowLayout.OnlyMoveVertical)
					{
						return;
					}
					PadDelay = true;
					if (NowLayout.ColumnNum > 1)
					{
						if (TargetIndex % NowLayout.ColumnNum == 0)
						{
							if ((TargetIndex == 0 || NowLayout.ChangeLayoutToColumn) && NowLayout.CanChangeLayoutPrev && NowLayout.CanChangeLayout)
							{
								ChangeLayout(Next: false);
							}
							else if (NowLayout.PageChangeNum != 0)
							{
								TargetIndex -= NowLayout.PageChangeNum;
								if (TargetIndex < 0)
								{
									TargetIndex += NowLayout.PageChangeNum;
								}
								MoveAfterAct(TargetIndex, NowLayout.SizeChange);
							}
							return;
						}
						TargetIndex--;
						if (TargetIndex < 0)
						{
							if (Layouts.Count == 1)
							{
								TargetIndex = 0;
							}
							else
							{
								ChangeLayout(Next: false);
							}
							return;
						}
					}
					else
					{
						TargetIndex -= NowLayout.ColumnNum;
						if (TargetIndex < 0 || NowLayout.ChangeLayoutToColumn)
						{
							if (Layouts.Count == 1)
							{
								TargetIndex += NowLayout.ColumnNum;
							}
							else
							{
								ChangeLayout(Next: false);
							}
							return;
						}
					}
					MoveAfterAct(TargetIndex, NowLayout.SizeChange);
				}
				else if (XBOX_X_ARROW == 1f || Input.GetKeyDown(KeyCode.D))
				{
					if (NowLayout.OnlyMoveVertical)
					{
						return;
					}
					PadDelay = true;
					if (NowLayout.ColumnNum > 1)
					{
						if (TargetIndex % NowLayout.ColumnNum == NowLayout.ColumnNum - 1)
						{
							if ((TargetIndex == NowLayout.Targets.Count - 1 || NowLayout.ChangeLayoutToColumn) && NowLayout.CanChangeLayoutNext && NowLayout.CanChangeLayout)
							{
								ChangeLayout(Next: true);
							}
							else if (NowLayout.PageChangeNum != 0)
							{
								TargetIndex += NowLayout.PageChangeNum;
								if (TargetIndex >= NowLayout.Targets.Count)
								{
									TargetIndex -= NowLayout.PageChangeNum;
								}
								MoveAfterAct(TargetIndex, NowLayout.SizeChange);
							}
							return;
						}
						TargetIndex++;
						if (TargetIndex > NowLayout.Targets.Count - 1)
						{
							if (Layouts.Count == 1)
							{
								TargetIndex = NowLayout.Targets.Count - 1;
							}
							else
							{
								ChangeLayout(Next: true);
							}
							return;
						}
					}
					else
					{
						TargetIndex += NowLayout.ColumnNum;
						if (TargetIndex > NowLayout.Targets.Count - 1 || NowLayout.ChangeLayoutToColumn)
						{
							if (Layouts.Count == 1)
							{
								TargetIndex -= NowLayout.ColumnNum;
							}
							else
							{
								ChangeLayout(Next: true);
							}
							return;
						}
					}
					MoveAfterAct(TargetIndex, NowLayout.SizeChange);
				}
				else if (XBOX_Y_ARROW == -1f || Input.GetKeyDown(KeyCode.S))
				{
					if (NowLayout.OnlyMoveHorizontal)
					{
						return;
					}
					PadDelay = true;
					if (NowLayout.ColumnNum > 1)
					{
						TargetIndex += NowLayout.ColumnNum;
						if (TargetIndex > NowLayout.Targets.Count - 1 || NowLayout.ChangeLayoutToRow)
						{
							if (!NowLayout.CanChangeLayout || !NowLayout.CanChangeLayoutNext)
							{
								TargetIndex -= NowLayout.ColumnNum;
							}
							else if (Layouts.Count == 1)
							{
								TargetIndex -= NowLayout.ColumnNum;
							}
							else
							{
								ChangeLayout(Next: true);
							}
							return;
						}
					}
					else
					{
						TargetIndex++;
						if (TargetIndex > NowLayout.Targets.Count - 1 || NowLayout.ChangeLayoutToRow)
						{
							if (!NowLayout.CanChangeLayout || !NowLayout.CanChangeLayoutNext)
							{
								TargetIndex--;
							}
							else if (Layouts.Count == 1)
							{
								TargetIndex = NowLayout.Targets.Count - 1;
							}
							else
							{
								ChangeLayout(Next: true);
							}
							return;
						}
					}
					MoveAfterAct(TargetIndex, NowLayout.SizeChange);
				}
				else if (XBOX_Y_ARROW == 1f || Input.GetKeyDown(KeyCode.W))
				{
					if (NowLayout.OnlyMoveHorizontal)
					{
						return;
					}
					PadDelay = true;
					if (NowLayout.ColumnNum > 1)
					{
						TargetIndex -= NowLayout.ColumnNum;
						if (TargetIndex < 0 || NowLayout.ChangeLayoutToRow)
						{
							if (!NowLayout.CanChangeLayout || !NowLayout.CanChangeLayoutPrev)
							{
								TargetIndex += NowLayout.ColumnNum;
							}
							else if (Layouts.Count == 1)
							{
								TargetIndex += NowLayout.ColumnNum;
							}
							else
							{
								ChangeLayout(Next: false);
							}
							return;
						}
					}
					else
					{
						TargetIndex--;
						if (TargetIndex < 0 || NowLayout.ChangeLayoutToRow)
						{
							if (!NowLayout.CanChangeLayout || !NowLayout.CanChangeLayoutPrev)
							{
								TargetIndex++;
							}
							else if (Layouts.Count == 1)
							{
								TargetIndex = 0;
							}
							else
							{
								ChangeLayout(Next: false);
							}
							return;
						}
					}
					MoveAfterAct(TargetIndex, NowLayout.SizeChange);
				}
			}
			bool flag3 = (Input.GetKeyDown(XBOX_A_KEY) || Input.GetKeyDown(KeyCode.E)) && !LayoutClickStop;
			if (Input.GetKeyDown(XBOX_Y_KEY) && NowLayout.TargetType.Equals(typeof(ItemSlot)))
			{
				flag3 = true;
			}
			if (!flag3)
			{
				return;
			}
			ToolTipWindow.ToolTipDestroy();
			if (NowLayout != null && TargetIndex > NowLayout.Targets.Count - 1)
			{
				TargetIndex = NowLayout.Targets.Count - 1;
			}
			RectTransform target = GetTarget();
			if (target == null || !target.gameObject.activeSelf)
			{
				return;
			}
			if (TargetIndex > NowLayout.Targets.Count - 1)
			{
				TargetIndex = NowLayout.Targets.Count - 1;
			}
			if (NowLayout.TargetType.Equals(typeof(ItemSlot)) && target.GetComponent<ItemSlot>().Item != null)
			{
				target.GetComponent<ItemSlot>().Item.GetComponent<ItemObject>().PadUse();
				return;
			}
			if (target.GetComponent<Button>() != null && target.GetComponent<Button>().onClick != null)
			{
				target.GetComponent<Button>().onClick.Invoke();
				return;
			}
			bool flag4 = false;
			bool flag5 = false;
			if (target.GetComponent<EventTrigger>() != null)
			{
				target.GetComponent<EventTrigger>().OnPointerDown(null);
				flag4 = true;
			}
			if (target.GetComponentInChildren<EventTrigger>() != null && !flag4)
			{
				target.GetComponentInChildren<EventTrigger>().OnPointerDown(null);
			}
			if (target.GetComponent<EventTrigger>() != null)
			{
				target.GetComponent<EventTrigger>().OnPointerClick(null);
				flag5 = true;
			}
			if (target.GetComponentInChildren<EventTrigger>() != null && !flag5)
			{
				target.GetComponentInChildren<EventTrigger>().OnPointerClick(null);
			}
		}
	}

	private IEnumerator Co_MoveAfterAct(int index, bool SizeChange)
	{
		yield return null;
		MoveAfterAct(index, SizeChange);
	}

	public void MoveAfterAct(int index, bool SizeChange)
	{
		if (_PadBox == null)
		{
			return;
		}
		if (NowLayout == null)
		{
			NowLayout = PrevLayout;
		}
		if (NowLayout == null)
		{
			NowLayout = PartyInventory.Ins.InvenLayout;
		}
		if (index < 0)
		{
			index = 0;
		}
		if (index > NowLayout.Targets.Count - 1)
		{
			index = NowLayout.Targets.Count - 1;
		}
		if (PartyInventory.Ins != null && NowLayout == PartyInventory.Ins.InvenLayout)
		{
			TargetIndex = index;
		}
		TargetIndex = Mathf.Min(TargetIndex, NowLayout.Targets.Count - 1);
		if (TargetIndex < 0 && PartyInventory.Ins != null)
		{
			ChangeLayout(PartyInventory.Ins.InvenLayout, IndexChange: true);
			TargetIndex = 0;
		}
		if (NowLayout.UseBox)
		{
			if (NowLayout.Size == Vector2.zero)
			{
				_PadBox.Move(NowLayout.Targets[TargetIndex], size: true, NowLayout.Pos);
			}
			else
			{
				_PadBox.Move(NowLayout.Targets[TargetIndex], NowLayout.Size, NowLayout.Pos);
			}
		}
		else
		{
			_PadBox.image.color = new Color(1f, 1f, 1f, 0f);
			if (NowLayout.Size == Vector2.zero)
			{
				_PadBox.MoveForce(NowLayout.Targets[TargetIndex], size: true, NowLayout.Pos);
			}
			else
			{
				_PadBox.MoveForce(NowLayout.Targets[TargetIndex], NowLayout.Size, NowLayout.Pos);
			}
		}
		ToolTipWindow.ToolTipDestroy();
		if (!IsLayoutMode)
		{
			return;
		}
		foreach (RectTransform item in NowLayout.Targets.Where((RectTransform a) => a != null))
		{
			if (item.GetComponent<IPointerExitHandler>() != null)
			{
				item.GetComponent<IPointerExitHandler>().OnPointerExit(null);
			}
			if (item.GetComponent<EventTrigger>() != null)
			{
				item.GetComponent<EventTrigger>().OnPointerExit(null);
			}
			if (item.GetComponent<Button>() != null)
			{
				item.GetComponent<Button>().OnPointerExit(null);
			}
			if (item.GetComponent<ButtonHighliteV2>() != null)
			{
				item.GetComponent<ButtonHighliteV2>().OnPointerExit(null);
			}
			if (item.GetComponent<ButtonHighlite>() != null)
			{
				item.GetComponent<ButtonHighlite>().OnPointerExit(null);
			}
		}
		RectTransform target = GetTarget();
		if (target == null)
		{
			return;
		}
		if (target.GetComponent<EventTrigger>() != null)
		{
			target.GetComponent<EventTrigger>().OnPointerEnter(null);
		}
		if (target.GetComponent<Button>() != null)
		{
			target.GetComponent<Button>().OnPointerEnter(null);
		}
		if (target.GetComponent<ButtonHighliteV2>() != null)
		{
			target.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
		}
		if (target.GetComponent<ButtonHighlite>() != null)
		{
			target.GetComponent<ButtonHighlite>().OnPointerEnter(null);
		}
		if (NowLayout.OverChangeToClick)
		{
			bool flag = false;
			bool flag2 = false;
			if (target.GetComponent<EventTrigger>() != null)
			{
				target.GetComponent<EventTrigger>().OnPointerDown(null);
				flag = true;
			}
			if (target.GetComponentInChildren<EventTrigger>() != null && !flag)
			{
				target.GetComponentInChildren<EventTrigger>().OnPointerDown(null);
			}
			if (target.GetComponent<EventTrigger>() != null)
			{
				target.GetComponent<EventTrigger>().OnPointerClick(null);
				flag2 = true;
			}
			if (target.GetComponentInChildren<EventTrigger>() != null && !flag2)
			{
				target.GetComponentInChildren<EventTrigger>().OnPointerClick(null);
			}
		}
		if (!NowLayout.IgnoreTooltip)
		{
			bool flag3 = false;
			if (target.GetComponent<SimpleTooltip>() != null && target.GetComponent<SimpleTooltip>().enabled && target.gameObject.activeInHierarchy)
			{
				target.GetComponent<SimpleTooltip>().OnPointerEnter(null);
				flag3 = true;
			}
			if (target.GetComponentInChildren<SimpleTooltip>() != null && !flag3 && target.GetComponentInChildren<SimpleTooltip>().enabled && target.GetComponentInChildren<SimpleTooltip>().gameObject.activeInHierarchy)
			{
				target.GetComponentInChildren<SimpleTooltip>().OnPointerEnter(null);
			}
		}
	}
}
