using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class BattleCharScriptOut : MonoBehaviour
{
	private enum EText
	{
		Idle,
		ND,
		AllyND,
		Kill,
		Start,
		Cri,
		Healed
	}

	private float _WaitSec;

	public bool _OneWaitOut;

	public bool KillCriOne;

	private void Start()
	{
		StartCoroutine(WaitTime());
	}

	private void Update()
	{
		if (BattleSystem.instance == null)
		{
			StopAllCoroutines();
		}
	}

	private string GetBattleText(GDECharacterData charData, EText type)
	{
		string result = "";
		if (CharacterSkinData.SkinCheck(charData))
		{
			switch (type)
			{
			case EText.Idle:
				if (CharacterSkinData.GetSkinData(charData).Text_Battle_Idle != null && CharacterSkinData.GetSkinData(charData).Text_Battle_Idle.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Battle_Idle.Random();
				}
				break;
			case EText.ND:
				if (CharacterSkinData.GetSkinData(charData).Text_Battle_ND != null && CharacterSkinData.GetSkinData(charData).Text_Battle_ND.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Battle_ND.Random();
				}
				break;
			case EText.AllyND:
				if (CharacterSkinData.GetSkinData(charData).Text_Battle_AllyND != null && CharacterSkinData.GetSkinData(charData).Text_Battle_AllyND.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Battle_AllyND.Random();
				}
				break;
			case EText.Kill:
				if (CharacterSkinData.GetSkinData(charData).Text_Battle_Kill != null && CharacterSkinData.GetSkinData(charData).Text_Battle_Kill.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Battle_Kill.Random();
				}
				break;
			case EText.Start:
				if (CharacterSkinData.GetSkinData(charData).Text_Battle_Start != null && CharacterSkinData.GetSkinData(charData).Text_Battle_Start.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Battle_Start.Random();
				}
				break;
			case EText.Cri:
				if (CharacterSkinData.GetSkinData(charData).Text_Battle_Cri != null && CharacterSkinData.GetSkinData(charData).Text_Battle_Cri.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Battle_Cri.Random();
				}
				break;
			case EText.Healed:
				if (CharacterSkinData.GetSkinData(charData).Text_Battle_Healed != null && CharacterSkinData.GetSkinData(charData).Text_Battle_Healed.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Battle_Healed.Random();
				}
				break;
			}
		}
		return result;
	}

	public void WaitTimeInit()
	{
		_WaitSec = 15f;
	}

	public IEnumerator WaitTime()
	{
		while (true)
		{
			yield return StartCoroutine(WaitForSecondSkip(15f));
			if (_OneWaitOut)
			{
				continue;
			}
			_OneWaitOut = true;
			bool flag = false;
			foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
			{
				if (@char.IsDead || @char.HP <= 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			BattleChar battleChar = BattleSystem.instance.AllyTeam.AliveChars.Random();
			if (battleChar.Info.GetData.Text_Battle_Idle != null && battleChar.Info.GetData.Text_Battle_Idle.Count != 0)
			{
				string text = GetBattleText(battleChar.Info.GetData, EText.Idle);
				if (text.IsEmpty())
				{
					text = battleChar.Info.GetData.Text_Battle_Idle.Random();
				}
				yield return BattleText.InstBattleTextAlly_Co(battleChar.GetTopPos(), text);
			}
		}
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

	public void LowHP(BattleChar Char)
	{
		try
		{
			if (Char.Info.GetData.Text_Battle_ND != null && Char.Info.GetData.Text_Battle_ND.Count != 0)
			{
				string text = GetBattleText(Char.Info.GetData, EText.ND);
				if (text.IsEmpty())
				{
					text = Char.Info.GetData.Text_Battle_ND.Random();
				}
				StartCoroutine(BattleText.InstBattleTextAlly_Co(Char.GetTopPos(), text));
			}
		}
		catch
		{
		}
	}

	public void LowHPAlly()
	{
		try
		{
			List<BattleChar> list = new List<BattleChar>();
			foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
			{
				if (aliveChar.HP > 1)
				{
					list.Add(aliveChar);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			BattleChar battleChar = list.Random();
			if (battleChar.Info.GetData.Text_Battle_AllyND != null && battleChar.Info.GetData.Text_Battle_AllyND.Count != 0 && battleChar.HP > 1)
			{
				string text = GetBattleText(battleChar.Info.GetData, EText.AllyND);
				if (text.IsEmpty())
				{
					text = battleChar.Info.GetData.Text_Battle_AllyND.Random();
				}
				StartCoroutine(BattleText.InstBattleTextAlly_Co(battleChar.GetTopPos(), text));
			}
		}
		catch
		{
		}
	}

	public void Text_Kill(BattleChar ally)
	{
		if (ally.IsDead || KillCriOne)
		{
			return;
		}
		try
		{
			bool flag = false;
			foreach (BattleChar @char in ally.MyTeam.Chars)
			{
				if (@char.IsDead || @char.HP <= 0)
				{
					flag = true;
				}
			}
			if (!flag && ally.Info.GetData.Text_Battle_Kill != null && ally.Info.GetData.Text_Battle_Kill.Count != 0 && Misc.RandomPer(100, 66))
			{
				KillCriOne = true;
				string text = GetBattleText(ally.Info.GetData, EText.Kill);
				if (text.IsEmpty())
				{
					text = ally.Info.GetData.Text_Battle_Kill.Random();
				}
				StartCoroutine(BattleText.InstBattleTextAlly_Co(ally.GetTopPos(), text));
			}
		}
		catch
		{
		}
	}

	public void Text_Cri(BattleChar ally)
	{
		if (ally.IsDead || KillCriOne)
		{
			return;
		}
		try
		{
			bool flag = false;
			foreach (BattleChar @char in ally.MyTeam.Chars)
			{
				if (@char.IsDead || @char.HP <= 0)
				{
					flag = true;
				}
			}
			if (!flag && ally.Info.GetData.Text_Battle_Cri != null && ally.Info.GetData.Text_Battle_Cri.Count != 0 && Misc.RandomPer(100, 66))
			{
				KillCriOne = true;
				string text = GetBattleText(ally.Info.GetData, EText.Cri);
				if (text.IsEmpty())
				{
					text = ally.Info.GetData.Text_Battle_Cri.Random();
				}
				StartCoroutine(BattleText.InstBattleTextAlly_Co(ally.GetTopPos(), text));
			}
		}
		catch
		{
		}
	}

	public void Text_BattleStart()
	{
		if (BattleSystem.instance.BossBattle)
		{
			return;
		}
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.IsDead || ally.HP <= 0)
			{
				return;
			}
		}
		try
		{
			BattleAlly battleAlly = BattleSystem.instance.AllyList.Random();
			if (battleAlly.Info.GetData.Text_Battle_Start != null && battleAlly.Info.GetData.Text_Battle_Start.Count != 0 && Misc.RandomPer(100, 66))
			{
				string text = GetBattleText(battleAlly.Info.GetData, EText.Start);
				if (text.IsEmpty())
				{
					text = battleAlly.Info.GetData.Text_Battle_Start.Random();
				}
				StartCoroutine(BattleText.InstBattleTextAlly_Co(battleAlly.GetTopPos(), text));
			}
		}
		catch
		{
		}
	}

	public void Text_Healed(BattleChar ally)
	{
		try
		{
			if (!ally.BuffFind(GDEItemKeys.Buff_B_S3_Pope_P_2) && ally.Info.GetData.Text_Battle_Healed != null && ally.Info.GetData.Text_Battle_Healed.Count != 0 && Misc.RandomPer(100, 75))
			{
				string text = GetBattleText(ally.Info.GetData, EText.Healed);
				if (text.IsEmpty())
				{
					text = ally.Info.GetData.Text_Battle_Healed.Random();
				}
				StartCoroutine(BattleText.InstBattleTextAlly_Co(ally.GetTopPos(), text));
			}
		}
		catch
		{
		}
	}
}
