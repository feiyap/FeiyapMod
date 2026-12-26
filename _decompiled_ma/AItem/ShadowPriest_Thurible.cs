using GameDataEditor;

namespace AItem;

public class ShadowPriest_Thurible : UseitemBase
{
	private Character Maincharacter;

	public override string DescExtended(string desc)
	{
		if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
		{
			BattleChar battleChar = null;
			foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
			{
				if (@char.Info.KeyData == GDEItemKeys.Character_ShadowPriest)
				{
					battleChar = @char;
				}
			}
			if (battleChar != null)
			{
				if (battleChar.IsDead)
				{
					return desc.Replace("&a", (5 + (int)Misc.PerToNum(battleChar.Info.get_stat.atk, 30f)).ToString());
				}
				return desc.Replace("&a", (5 + (int)Misc.PerToNum(battleChar.GetStat.atk, 30f)).ToString());
			}
			return desc.Replace("&a", 5.ToString());
		}
		CharInput();
		if (Maincharacter != null)
		{
			return desc.Replace("&a", (5 + (int)Misc.PerToNum(Maincharacter.get_stat.atk, 30f)).ToString());
		}
		return desc.Replace("&a", 5.ToString());
	}

	public void CharInput()
	{
		if (Maincharacter != null)
		{
			return;
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (item.KeyData == GDEItemKeys.Character_ShadowPriest)
			{
				Maincharacter = item;
			}
		}
	}

	public override bool Use(Character CharInfo)
	{
		CharInput();
		if (Maincharacter != null)
		{
			CharInfo.HealHP(5 + (int)Misc.PerToNum(Maincharacter.get_stat.atk, 30f));
		}
		else
		{
			CharInfo.HealHP(5);
		}
		return base.Use(CharInfo);
	}
}
