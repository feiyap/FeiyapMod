using System.Collections;
using GameDataEditor;
using UnityEngine;

public class FieldScriptOut : MonoBehaviour
{
	private enum EText
	{
		Idle,
		GetItem,
		Potion_N,
		Potion_P
	}

	private float _WaitSec;

	public bool _OneWaitOut;

	private string GetBattleText(GDECharacterData charData, EText type)
	{
		string result = "";
		if (CharacterSkinData.SkinCheck(charData))
		{
			switch (type)
			{
			case EText.Idle:
				if (CharacterSkinData.GetSkinData(charData).Text_Field_Idle != null && CharacterSkinData.GetSkinData(charData).Text_Field_Idle.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Field_Idle.Random();
				}
				break;
			case EText.GetItem:
				if (CharacterSkinData.GetSkinData(charData).Text_Field_GetItem != null && CharacterSkinData.GetSkinData(charData).Text_Field_GetItem.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Field_GetItem.Random();
				}
				break;
			case EText.Potion_N:
				if (CharacterSkinData.GetSkinData(charData).Text_Field_Potion_N != null && CharacterSkinData.GetSkinData(charData).Text_Field_Potion_N.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Field_Potion_N.Random();
				}
				break;
			case EText.Potion_P:
				if (CharacterSkinData.GetSkinData(charData).Text_Field_Potion_P != null && CharacterSkinData.GetSkinData(charData).Text_Field_Potion_P.Count != 0)
				{
					result = CharacterSkinData.GetSkinData(charData).Text_Field_Potion_P.Random();
				}
				break;
			}
		}
		return result;
	}

	private void OnEnable()
	{
		if (!PlayData.StoryPart && PlayData.GameStarted)
		{
			StartCoroutine(WaitTime());
		}
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	public void WaitTimeInit()
	{
		_WaitSec = 25f;
	}

	public IEnumerator WaitTime()
	{
		while (true)
		{
			yield return StartCoroutine(WaitForSecondSkip(40f));
			while (!(FieldSystem.instance.Playercontrol.Movevec != Vector2.zero))
			{
				yield return new WaitForFixedUpdate();
			}
			Character character = PlayData.TSavedata.Party.Random();
			if (character != null && !character.Incapacitated && character.GetData.Text_Field_Idle != null && character.GetData.Text_Field_Idle.Count != 0 && FieldSystem.instance.MainUICanvas.GetComponent<CanvasGroup>().alpha != 0f && character.GetAllyWindow != null && character.GetAllyWindow.gameObject.activeInHierarchy)
			{
				string text = GetBattleText(character.GetData, EText.Idle);
				if (text.IsEmpty())
				{
					text = character.GetData.Text_Field_Idle.Random();
				}
				BattleText.InstFieldText(character.GetAllyWindow.TextPos, text);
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

	public void Text_Potion_N(Character Char)
	{
		try
		{
			if (Misc.RandomPer(100, 66))
			{
				string text = GetBattleText(Char.GetData, EText.Potion_N);
				if (text.IsEmpty())
				{
					text = Char.GetData.Text_Field_Potion_N.Random();
				}
				BattleText.InstFieldText(Char.GetAllyWindow.TextPos, text);
			}
		}
		catch
		{
		}
	}

	public void Text_Potion_P(Character Char)
	{
		try
		{
			if (Misc.RandomPer(100, 66))
			{
				string text = GetBattleText(Char.GetData, EText.Potion_P);
				if (text.IsEmpty())
				{
					text = Char.GetData.Text_Field_Potion_P.Random();
				}
				BattleText.InstFieldText(Char.GetAllyWindow.TextPos, text);
			}
		}
		catch
		{
		}
	}

	public void Text_GetItem()
	{
		try
		{
			Character character = PlayData.TSavedata.Party.Random();
			if (character.GetData.Text_Field_GetItem != null && character.GetData.Text_Field_GetItem.Count != 0)
			{
				string text = GetBattleText(character.GetData, EText.Potion_P);
				if (text.IsEmpty())
				{
					text = character.GetData.Text_Field_GetItem.Random();
				}
				BattleText.InstFieldText(character.GetAllyWindow.TextPos, text);
			}
		}
		catch
		{
		}
	}
}
