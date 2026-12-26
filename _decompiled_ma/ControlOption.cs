using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using UnityEngine;

public class ControlOption : OptionGen
{
	public static List<GameObject> SettingKeys = new List<GameObject>();

	private List<string> KeyList = new List<string>();

	private Dictionary<EKeyCode, KeyCode> SetKey = new Dictionary<EKeyCode, KeyCode>();

	private Dictionary<EKeyCode, KeyCode> SetMainKey = new Dictionary<EKeyCode, KeyCode>();

	private Dictionary<EKeyCode, KeyCode> SetSubKey = new Dictionary<EKeyCode, KeyCode>();

	public GameObject KeySetPopup;

	public GameObject Main;

	public bool IsClick;

	public int NowIndex;

	public List<ControlOption_PadKey> PadKeyList = new List<ControlOption_PadKey>();

	public List<GameObject> PadKeyObjList = new List<GameObject>();

	private int key = -1;

	public override void Apply()
	{
		Options[0].NowState = 0;
		SaveManager.NowData.GameOptions.PlayerMainKey.Clear();
		SaveManager.NowData.GameOptions.PlayerSubKey.Clear();
		foreach (KeyValuePair<EKeyCode, KeyCode> item in SetMainKey)
		{
			SaveManager.NowData.GameOptions.PlayerMainKey.Add((int)item.Value);
		}
		foreach (KeyValuePair<EKeyCode, KeyCode> item2 in SetSubKey)
		{
			SaveManager.NowData.GameOptions.PlayerSubKey.Add((int)item2.Value);
		}
		foreach (GameObject settingKey in SettingKeys)
		{
			if (settingKey != null)
			{
				settingKey.GetComponent<ControlTooltip>().Init();
			}
		}
		SaveManager.savemanager.Save();
		base.Apply();
	}

	public override void Open()
	{
		base.Open();
		Dictionary<EKeyCode, KeyCode> dictionary = new Dictionary<EKeyCode, KeyCode>();
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			dictionary.Add(EKeyCode.UP, KeyCode.W);
			dictionary.Add(EKeyCode.DOWN, KeyCode.S);
			dictionary.Add(EKeyCode.LEFT, KeyCode.A);
			dictionary.Add(EKeyCode.RIGHT, KeyCode.D);
			dictionary.Add(EKeyCode.JUMP, KeyCode.Space);
			dictionary.Add(EKeyCode.INTERACT, KeyCode.E);
			dictionary.Add(EKeyCode.SUB_UP, KeyCode.UpArrow);
			dictionary.Add(EKeyCode.SUB_DOWN, KeyCode.DownArrow);
			dictionary.Add(EKeyCode.SUB_LEFT, KeyCode.LeftArrow);
			dictionary.Add(EKeyCode.SUB_RIGHT, KeyCode.RightArrow);
			dictionary.Add(EKeyCode.RUN, KeyCode.LeftShift);
			dictionary.Add(EKeyCode.MAP, KeyCode.M);
			dictionary.Add(EKeyCode.CHARINFO, KeyCode.Tab);
			dictionary.Add(EKeyCode.TURNEND, KeyCode.Q);
			dictionary.Add(EKeyCode.BASICSKILL1, KeyCode.F1);
			dictionary.Add(EKeyCode.BASICSKILL2, KeyCode.F2);
			dictionary.Add(EKeyCode.BASICSKILL3, KeyCode.F3);
			dictionary.Add(EKeyCode.BASICSKILL4, KeyCode.F4);
			dictionary.Add(EKeyCode.SKILL1, KeyCode.Alpha1);
			dictionary.Add(EKeyCode.SKILL2, KeyCode.Alpha2);
			dictionary.Add(EKeyCode.SKILL3, KeyCode.Alpha3);
			dictionary.Add(EKeyCode.SKILL4, KeyCode.Alpha4);
			dictionary.Add(EKeyCode.SKILL5, KeyCode.Alpha5);
			dictionary.Add(EKeyCode.SKILL6, KeyCode.Alpha6);
			dictionary.Add(EKeyCode.SKILL7, KeyCode.Alpha7);
			dictionary.Add(EKeyCode.SKILL8, KeyCode.Alpha8);
			dictionary.Add(EKeyCode.SKILL9, KeyCode.Alpha9);
			dictionary.Add(EKeyCode.SKILL0, KeyCode.Alpha0);
			dictionary.Add(EKeyCode.DIALOGUESKIP, KeyCode.LeftControl);
			dictionary.Add(EKeyCode.ESC, KeyCode.Escape);
			dictionary.Add(EKeyCode.WAIT, KeyCode.R);
		}
		else
		{
			dictionary.Add(EKeyCode.UP, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]);
			dictionary.Add(EKeyCode.DOWN, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]);
			dictionary.Add(EKeyCode.LEFT, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]);
			dictionary.Add(EKeyCode.RIGHT, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]);
			dictionary.Add(EKeyCode.JUMP, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[4]);
			dictionary.Add(EKeyCode.INTERACT, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[5]);
			dictionary.Add(EKeyCode.SUB_UP, (KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]);
			dictionary.Add(EKeyCode.SUB_DOWN, (KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]);
			dictionary.Add(EKeyCode.SUB_LEFT, (KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]);
			dictionary.Add(EKeyCode.SUB_RIGHT, (KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]);
			dictionary.Add(EKeyCode.RUN, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]);
			dictionary.Add(EKeyCode.MAP, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[7]);
			dictionary.Add(EKeyCode.CHARINFO, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[8]);
			dictionary.Add(EKeyCode.TURNEND, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[9]);
			dictionary.Add(EKeyCode.BASICSKILL1, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[10]);
			dictionary.Add(EKeyCode.BASICSKILL2, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[11]);
			dictionary.Add(EKeyCode.BASICSKILL3, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[12]);
			dictionary.Add(EKeyCode.BASICSKILL4, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[13]);
			dictionary.Add(EKeyCode.SKILL1, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[14]);
			dictionary.Add(EKeyCode.SKILL2, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[15]);
			dictionary.Add(EKeyCode.SKILL3, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[16]);
			dictionary.Add(EKeyCode.SKILL4, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[17]);
			dictionary.Add(EKeyCode.SKILL5, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[18]);
			dictionary.Add(EKeyCode.SKILL6, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[19]);
			dictionary.Add(EKeyCode.SKILL7, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[20]);
			dictionary.Add(EKeyCode.SKILL8, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[21]);
			dictionary.Add(EKeyCode.SKILL9, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[22]);
			dictionary.Add(EKeyCode.SKILL0, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[23]);
			dictionary.Add(EKeyCode.DIALOGUESKIP, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[24]);
			dictionary.Add(EKeyCode.ESC, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[25]);
			dictionary.Add(EKeyCode.WAIT, (KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[26]);
		}
		SetKey = dictionary;
		KeyList.Clear();
		foreach (KeyValuePair<EKeyCode, KeyCode> item in SetKey)
		{
			if (item.Value == KeyCode.None)
			{
				KeyList.Add("-");
			}
			else
			{
				KeyList.Add("<sprite name=" + item.Value.ToString() + ">");
			}
		}
		List<string> list = new List<string>();
		list.Add("t");
		list.Add("t");
		Options[0].Init("temp", "temp", list, 0, this);
		Options[1].Init(ScriptLocalization.UI_Option_Control.Up, ScriptLocalization.UI_Option_Control.Up + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 0, this);
		Options[2].Init(ScriptLocalization.UI_Option_Control.Down, ScriptLocalization.UI_Option_Control.Down + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 1, this);
		Options[3].Init(ScriptLocalization.UI_Option_Control.Left, ScriptLocalization.UI_Option_Control.Left + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 2, this);
		Options[4].Init(ScriptLocalization.UI_Option_Control.Right, ScriptLocalization.UI_Option_Control.Right + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 3, this);
		Options[5].Init(ScriptLocalization.UI_Option_Control.Jump, ScriptLocalization.UI_Option_Control.Jump + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 4, this);
		Options[6].Init(ScriptLocalization.UI_Option_Control.Interact, ScriptLocalization.UI_Option_Control.Interact + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 5, this);
		Options[7].Init(ScriptLocalization.UI_Option_Control.Up, ScriptLocalization.UI_Option_Control.Up + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 6, this);
		Options[8].Init(ScriptLocalization.UI_Option_Control.Down, ScriptLocalization.UI_Option_Control.Down + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 7, this);
		Options[9].Init(ScriptLocalization.UI_Option_Control.Left, ScriptLocalization.UI_Option_Control.Left + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 8, this);
		Options[10].Init(ScriptLocalization.UI_Option_Control.Right, ScriptLocalization.UI_Option_Control.Right + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 9, this);
		Options[11].Init(ScriptLocalization.UI_Option_Control.Run, ScriptLocalization.UI_Option_Control.Run + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 10, this);
		Options[12].Init(ScriptLocalization.UI_Option_Control.Map, ScriptLocalization.UI_Option_Control.Map + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 11, this);
		Options[13].Init(ScriptLocalization.UI_Option_Control.CharInfo, ScriptLocalization.UI_Option_Control.CharInfo + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 12, this);
		Options[14].Init(ScriptLocalization.UI_Option_Control.TurnEnd, ScriptLocalization.UI_Option_Control.TurnEnd + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, 13, this);
		int num = 1;
		for (int i = 14; i < 18; i++)
		{
			Options[i + 1].Init(ScriptLocalization.UI_Option_Control.BasicSkill + num, ScriptLocalization.UI_Option_Control.BasicSkill + num + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, i, this);
			num++;
		}
		num = 1;
		for (int j = 18; j < 28; j++)
		{
			Options[j + 1].Init(ScriptLocalization.UI_Option_Control.Skill + num, ScriptLocalization.UI_Option_Control.Skill + num + ScriptLocalization.UI_Option_Control.ChangeKey, KeyList, j, this);
			num++;
		}
		Options[0].gameObject.SetActive(value: false);
	}

	public void ChangeKey(int num)
	{
		KeySetPopup.SetActive(value: true);
		IsClick = true;
		BackButton.ButtonAni.SetBool("inter", value: false);
		key = num;
	}

	private void OnGUI()
	{
		Event keyEvent = Event.current;
		if (keyEvent.shift && key != -1)
		{
			if (SetKey.ContainsValue(KeyCode.LeftShift))
			{
				SetKey[SetKey.FirstOrDefault((KeyValuePair<EKeyCode, KeyCode> x) => x.Value == KeyCode.LeftShift).Key] = SetKey[(EKeyCode)key];
				SetKey[(EKeyCode)key] = KeyCode.LeftShift;
			}
			else
			{
				SetKey[(EKeyCode)key] = KeyCode.LeftShift;
			}
			KeyList.Clear();
			foreach (KeyValuePair<EKeyCode, KeyCode> item in SetKey)
			{
				KeyList.Add("<sprite name=" + item.Value.ToString() + ">");
			}
			Options[0].NowState = 1;
			BackButton.ButtonAni.SetBool("inter", value: true);
			UpdateKeyData();
			KeySetPopup.SetActive(value: false);
			IsClick = false;
			key = -1;
		}
		if (!keyEvent.isKey || key == -1 || keyEvent.keyCode == KeyCode.Escape || keyEvent.keyCode == KeyCode.None)
		{
			return;
		}
		if (keyEvent.keyCode == KeyCode.Delete)
		{
			SetKey[(EKeyCode)key] = KeyCode.None;
		}
		else
		{
			if (!UseCode().Contains((int)keyEvent.keyCode))
			{
				return;
			}
			if (SetKey.ContainsValue(keyEvent.keyCode))
			{
				KeyCode keyCode = keyEvent.keyCode;
				SetKey[SetKey.FirstOrDefault((KeyValuePair<EKeyCode, KeyCode> x) => x.Value == keyEvent.keyCode).Key] = SetKey[(EKeyCode)key];
				SetKey[(EKeyCode)key] = keyCode;
			}
			else
			{
				SetKey[(EKeyCode)key] = keyEvent.keyCode;
			}
		}
		KeyList.Clear();
		foreach (KeyValuePair<EKeyCode, KeyCode> item2 in SetKey)
		{
			if (item2.Value == KeyCode.None)
			{
				KeyList.Add("-");
			}
			else
			{
				KeyList.Add("<sprite name=" + item2.Value.ToString() + ">");
			}
		}
		Options[0].NowState = 1;
		BackButton.ButtonAni.SetBool("inter", value: true);
		UpdateKeyData();
		KeySetPopup.SetActive(value: false);
		IsClick = false;
		key = -1;
	}

	private List<int> UseCode()
	{
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(9);
		list.Add(32);
		list.Add(39);
		list.Add(44);
		list.Add(45);
		list.Add(46);
		list.Add(47);
		for (int i = 48; i <= 57; i++)
		{
			list.Add(i);
		}
		list.Add(59);
		list.Add(61);
		list.Add(91);
		list.Add(92);
		list.Add(93);
		list.Add(96);
		for (int j = 97; j <= 122; j++)
		{
			list.Add(j);
		}
		for (int k = 273; k <= 276; k++)
		{
			list.Add(k);
		}
		for (int l = 282; l <= 293; l++)
		{
			list.Add(l);
		}
		list.Add(304);
		list.Add(306);
		list.Add(27);
		return list;
	}

	private void UpdateKeyData()
	{
		SetMainKey.Clear();
		SetSubKey.Clear();
		SetMainKey.Add(EKeyCode.UP, SetKey[EKeyCode.UP]);
		SetMainKey.Add(EKeyCode.DOWN, SetKey[EKeyCode.DOWN]);
		SetMainKey.Add(EKeyCode.LEFT, SetKey[EKeyCode.LEFT]);
		SetMainKey.Add(EKeyCode.RIGHT, SetKey[EKeyCode.RIGHT]);
		SetMainKey.Add(EKeyCode.JUMP, SetKey[EKeyCode.JUMP]);
		SetMainKey.Add(EKeyCode.INTERACT, SetKey[EKeyCode.INTERACT]);
		SetSubKey.Add(EKeyCode.SUB_UP, SetKey[EKeyCode.SUB_UP]);
		SetSubKey.Add(EKeyCode.SUB_DOWN, SetKey[EKeyCode.SUB_DOWN]);
		SetSubKey.Add(EKeyCode.SUB_LEFT, SetKey[EKeyCode.SUB_LEFT]);
		SetSubKey.Add(EKeyCode.SUB_RIGHT, SetKey[EKeyCode.SUB_RIGHT]);
		SetMainKey.Add(EKeyCode.RUN, SetKey[EKeyCode.RUN]);
		SetMainKey.Add(EKeyCode.MAP, SetKey[EKeyCode.MAP]);
		SetMainKey.Add(EKeyCode.CHARINFO, SetKey[EKeyCode.CHARINFO]);
		SetMainKey.Add(EKeyCode.TURNEND, SetKey[EKeyCode.TURNEND]);
		SetMainKey.Add(EKeyCode.BASICSKILL1, SetKey[EKeyCode.BASICSKILL1]);
		SetMainKey.Add(EKeyCode.BASICSKILL2, SetKey[EKeyCode.BASICSKILL2]);
		SetMainKey.Add(EKeyCode.BASICSKILL3, SetKey[EKeyCode.BASICSKILL3]);
		SetMainKey.Add(EKeyCode.BASICSKILL4, SetKey[EKeyCode.BASICSKILL4]);
		SetMainKey.Add(EKeyCode.SKILL1, SetKey[EKeyCode.SKILL1]);
		SetMainKey.Add(EKeyCode.SKILL2, SetKey[EKeyCode.SKILL2]);
		SetMainKey.Add(EKeyCode.SKILL3, SetKey[EKeyCode.SKILL3]);
		SetMainKey.Add(EKeyCode.SKILL4, SetKey[EKeyCode.SKILL4]);
		SetMainKey.Add(EKeyCode.SKILL5, SetKey[EKeyCode.SKILL5]);
		SetMainKey.Add(EKeyCode.SKILL6, SetKey[EKeyCode.SKILL6]);
		SetMainKey.Add(EKeyCode.SKILL7, SetKey[EKeyCode.SKILL7]);
		SetMainKey.Add(EKeyCode.SKILL8, SetKey[EKeyCode.SKILL8]);
		SetMainKey.Add(EKeyCode.SKILL9, SetKey[EKeyCode.SKILL9]);
		SetMainKey.Add(EKeyCode.SKILL0, SetKey[EKeyCode.SKILL0]);
		SetMainKey.Add(EKeyCode.DIALOGUESKIP, SetKey[EKeyCode.DIALOGUESKIP]);
		SetMainKey.Add(EKeyCode.ESC, SetKey[EKeyCode.ESC]);
		SetMainKey.Add(EKeyCode.WAIT, SetKey[EKeyCode.WAIT]);
	}

	public void DefaultSetting()
	{
		Options[0].NowState = 1;
		SetKey.Clear();
		SetKey.Add(EKeyCode.UP, KeyCode.W);
		SetKey.Add(EKeyCode.DOWN, KeyCode.S);
		SetKey.Add(EKeyCode.LEFT, KeyCode.A);
		SetKey.Add(EKeyCode.RIGHT, KeyCode.D);
		SetKey.Add(EKeyCode.JUMP, KeyCode.Space);
		SetKey.Add(EKeyCode.INTERACT, KeyCode.E);
		SetKey.Add(EKeyCode.SUB_UP, KeyCode.UpArrow);
		SetKey.Add(EKeyCode.SUB_DOWN, KeyCode.DownArrow);
		SetKey.Add(EKeyCode.SUB_LEFT, KeyCode.LeftArrow);
		SetKey.Add(EKeyCode.SUB_RIGHT, KeyCode.RightArrow);
		SetKey.Add(EKeyCode.RUN, KeyCode.LeftShift);
		SetKey.Add(EKeyCode.MAP, KeyCode.M);
		SetKey.Add(EKeyCode.CHARINFO, KeyCode.Tab);
		SetKey.Add(EKeyCode.TURNEND, KeyCode.Q);
		SetKey.Add(EKeyCode.BASICSKILL1, KeyCode.F1);
		SetKey.Add(EKeyCode.BASICSKILL2, KeyCode.F2);
		SetKey.Add(EKeyCode.BASICSKILL3, KeyCode.F3);
		SetKey.Add(EKeyCode.BASICSKILL4, KeyCode.F4);
		SetKey.Add(EKeyCode.SKILL1, KeyCode.Alpha1);
		SetKey.Add(EKeyCode.SKILL2, KeyCode.Alpha2);
		SetKey.Add(EKeyCode.SKILL3, KeyCode.Alpha3);
		SetKey.Add(EKeyCode.SKILL4, KeyCode.Alpha4);
		SetKey.Add(EKeyCode.SKILL5, KeyCode.Alpha5);
		SetKey.Add(EKeyCode.SKILL6, KeyCode.Alpha6);
		SetKey.Add(EKeyCode.SKILL7, KeyCode.Alpha7);
		SetKey.Add(EKeyCode.SKILL8, KeyCode.Alpha8);
		SetKey.Add(EKeyCode.SKILL9, KeyCode.Alpha9);
		SetKey.Add(EKeyCode.SKILL0, KeyCode.Alpha0);
		SetKey.Add(EKeyCode.DIALOGUESKIP, KeyCode.LeftControl);
		SetKey.Add(EKeyCode.ESC, KeyCode.Escape);
		SetKey.Add(EKeyCode.WAIT, KeyCode.R);
		KeyList.Clear();
		foreach (KeyValuePair<EKeyCode, KeyCode> item in SetKey)
		{
			KeyList.Add("<sprite name=" + item.Value.ToString() + ">");
		}
	}

	public void ExitBtnClick()
	{
		if (IsClick || KeySetPopup.activeSelf)
		{
			KeySetPopup.SetActive(value: false);
			IsClick = false;
			key = -1;
		}
		else
		{
			Main.SetActive(value: true);
			base.gameObject.SetActive(value: false);
		}
	}

	private void OnEnable()
	{
		if (GamepadManager.IsPad)
		{
			NowIndex = -1;
			PadClick(0);
		}
	}

	private void OnDisable()
	{
		Main.GetComponent<MainOptionMenu>().ChangeToLayout();
	}

	public void PadClick(int index)
	{
		if (NowIndex == index)
		{
			return;
		}
		NowIndex = index;
		foreach (ControlOption_PadKey padKey in PadKeyList)
		{
			padKey.Exit();
		}
		for (int i = 0; i < PadKeyList.Count; i++)
		{
			PadKeyList[i].Exit();
			PadKeyObjList[i].SetActive(value: false);
		}
		PadKeyObjList[index].SetActive(value: true);
		PadKeyList[index].Enter();
	}

	private void PadLeft()
	{
		int nowIndex = NowIndex;
		nowIndex--;
		if (nowIndex < 0)
		{
			nowIndex = 0;
		}
		else
		{
			PadClick(nowIndex);
		}
	}

	private void PadRight()
	{
		int nowIndex = NowIndex;
		nowIndex++;
		if (nowIndex > PadKeyObjList.Count - 1)
		{
			nowIndex = PadKeyObjList.Count - 1;
		}
		else
		{
			PadClick(nowIndex);
		}
	}

	public override void Update()
	{
		base.Update();
		if (GamepadManager.IsPad)
		{
			if (Input.GetKeyDown(GamepadManager.XBOX_LB_KEY))
			{
				PadLeft();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_RB_KEY))
			{
				PadRight();
			}
		}
	}
}
