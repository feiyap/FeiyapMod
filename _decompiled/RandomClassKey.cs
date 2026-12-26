public static class RandomClassKey
{
	public static string Map0 = "Map0";

	public static string Map1 = "Map1";

	public static string Map2 = "Map2";

	public static string Map3 = "Map3";

	public static string Map4 = "Map4";

	public static string Map5 = "Map5";

	public static string Map6 = "Map6";

	public static string Relic0 = "Relic0";

	public static string Relic1 = "Relic1";

	public static string Equip0 = "Equip0";

	public static string Equip1 = "Equip1";

	public static string Equip2 = "Equip2";

	public static string Equip3 = "Equip3";

	public static string Equip4 = "Equip4";

	public static string Equip5 = "Equip5";

	public static string Active = "Active";

	public static string Passive = "Passive";

	public static string Potions = "Potions";

	public static string Scroll = "Scroll";

	public static string Consume = "Consume";

	public static string HighTierReward = "HighTierReward";

	public static string LucyRare = "LucyRare";

	public static string PublicSkill = "PublicSkill";

	public static string LucyDraw = "LucyDraw";

	public static string AllSkill = "AllSkill";

	public static string Skill0 = "Skill0";

	public static string Skill1 = "Skill1";

	public static string Skill2 = "Skill2";

	public static string Skill3 = "Skill3";

	public static string RareSkill0 = "RareSkill0";

	public static string RareSkill1 = "RareSkill1";

	public static string RareSkill2 = "RareSkill2";

	public static string RareSkill3 = "RareSkill3";

	public static string Party = "Party";

	public static string Enemy = "Enemy";

	public static string Event = "Event";

	public static string Boss = "Boss";

	public static string EnforceWeak = "EnforceWeak";

	public static string Enforce = "Enforce";

	public static string Enchant = "Enchant";

	public static string CursedEnchant = "CursedEnchant";

	public static string Curse = "Curse";

	public static string BattleReward = "BattleReward";

	public static string BattleClear = "BattleClear";

	public static string StageChest = "StageChest";

	public static string CrimsonBattle = "CrimsonBattle";

	public static string CrimsonChest1 = "CrimsonChest1";

	public static string CrimsonChest2 = "CrimsonChest2";

	public static string JarShareEvents = "JarShareEvents";

	public static string FieldStore = "FieldStore";

	public static string Stage6Reward = "Stage6Reward";

	public static string InBattle = "InBattle";

	public static string ScrollTeleport = "ScrollTeleport";

	public static string Celestial = "Celestial";

	public static string Specialpackage = "Specialpackage";

	public static string Map
	{
		get
		{
			if (PlayData.TSavedata != null)
			{
				return $"Map{PlayData.TSavedata.StageNum}";
			}
			return Map0;
		}
	}

	public static string GetEnforce(bool weak)
	{
		if (weak)
		{
			return EnforceWeak;
		}
		return Enforce;
	}

	public static string Equip(int classnum)
	{
		return $"Equip{classnum}";
	}

	public static string CrimsonChest(int ChestNum)
	{
		return $"CrimsonChest{ChestNum}";
	}

	public static string Skill(int index)
	{
		return $"Skill{index}";
	}

	public static string RareSkill(int index)
	{
		return $"RareSkill{index}";
	}

	public static string Skill(Character character, bool Rare = false)
	{
		int num = CharacterToIndex(character);
		if (num >= 0)
		{
			if (Rare)
			{
				return RareSkill(num);
			}
			return Skill(num);
		}
		return AllSkill;
	}

	public static int CharacterToIndex(Character character)
	{
		return PlayData.TSavedata.Party.IndexOf(character);
	}
}
