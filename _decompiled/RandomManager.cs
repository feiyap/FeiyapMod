using System;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using GameDataEditor;
using UnityEngine;

public static class RandomManager
{
	public static int RandomInt(RandomClass randomclass, int min, int max)
	{
		if (randomclass == null)
		{
			Debug.Log($"randomclass is null,min = {min},max = {max}");
			randomclass = RandomClass.CreateRandomClass();
		}
		return randomclass.RandomInt(min, max);
	}

	public static int RandomInt(string RandomKey, int min, int max)
	{
		return RandomSave.Instance.getRandomClass(RandomKey).RandomInt(min, max);
	}

	public static float RandomFloat(RandomClass randomclass, float min, float max)
	{
		if (randomclass == null)
		{
			Debug.Log($"randomclass is null,min = {min},max = {max}");
			randomclass = RandomClass.CreateRandomClass();
		}
		return randomclass.RandomFloat(min, max);
	}

	public static float RandomFloat(string RandomKey, float min, float max)
	{
		return RandomSave.Instance.getRandomClass(RandomKey).RandomFloat(min, max);
	}

	public static List<GDESkillData> RandomSkill(this List<GDESkillData> variable, Character character, int Num)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		list2.AddRange(variable);
		if (variable != null)
		{
			for (int i = 0; i < Num; i++)
			{
				if (list2.Count >= 1)
				{
					GDESkillData item = list2.RandomSkill(character);
					list2.Remove(item);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static GDESkillData RandomSkill(this List<GDESkillData> variable, Character character)
	{
		if (variable.Count == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		if (RandomSave.Instance.Skills.Count > RandomClassKey.CharacterToIndex(character))
		{
			list = RandomSave.Instance.Skills[RandomClassKey.CharacterToIndex(character)];
		}
		if (list.Count == 0)
		{
			RandomSkillInit(character);
			return variable.RandomSkill(character);
		}
		string Key = list.FirstOrDefault((string key) => variable.Select((GDESkillData data) => data.KeyID).Contains(key));
		if (Key.IsNullOrEmpty())
		{
			RandomSkillInit(character);
			return variable.RandomSkill(character);
		}
		list.Remove(Key);
		return variable.FirstOrDefault((GDESkillData data) => data.KeyID == Key);
	}

	public static void RandomSkillInit(Character character)
	{
		List<string> list = (from data in PlayData.GetMySkills(character.KeyData, Rare: false)
			select data.KeyID).ToList();
		if (list.Count == 0)
		{
			throw new Exception("No Skill for Character " + character.KeyData);
		}
		List<string> list2 = new List<string>();
		for (int num = 0; num < 150; num++)
		{
			int index = RandomInt(RandomClassKey.Skill(character), 0, list.Count);
			list2.Add(list[index]);
		}
		if (RandomSave.Instance.Skills.Count <= RandomClassKey.CharacterToIndex(character))
		{
			RandomSave.Instance.Skills.Add(new List<string>());
			RandomSave.Instance.Skills.Add(new List<string>());
			RandomSave.Instance.Skills.Add(new List<string>());
			RandomSave.Instance.Skills.Add(new List<string>());
		}
		RandomSave.Instance.Skills[RandomClassKey.CharacterToIndex(character)] = list2;
	}

	public static T Random<T>(this List<T> variable, string RandomKey)
	{
		T result = default(T);
		if (variable != null)
		{
			int index = RandomInt(RandomKey, 0, variable.Count);
			if (variable.IsValidIndex(index))
			{
				return variable[index];
			}
		}
		return result;
	}

	public static T Random<T>(this List<T> variable, RandomClass randomClass)
	{
		T result = default(T);
		if (variable != null)
		{
			int index = RandomInt(randomClass, 0, variable.Count);
			if (variable.IsValidIndex(index))
			{
				return variable[index];
			}
		}
		return result;
	}

	public static T Random<T>(this List<T> variable, System.Random random)
	{
		T result = default(T);
		if (variable != null)
		{
			int index = random.Next(0, variable.Count);
			if (variable.IsValidIndex(index))
			{
				return variable[index];
			}
		}
		return result;
	}

	public static List<T> Random<T>(this List<T> variable, string RandomKey, int Num)
	{
		List<T> list = new List<T>();
		List<T> list2 = new List<T>();
		list2.AddRange(variable);
		if (variable != null)
		{
			for (int i = 0; i < Num; i++)
			{
				if (list2.Count >= 1)
				{
					T item = list2.Random(RandomKey);
					list2.Remove(item);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static List<T> Random<T>(this List<T> variable, RandomClass randomClass, int Num)
	{
		List<T> list = new List<T>();
		List<T> list2 = new List<T>();
		list2.AddRange(variable);
		if (variable != null)
		{
			for (int i = 0; i < Num; i++)
			{
				if (list2.Count >= 1)
				{
					T item = list2.Random(randomClass);
					list2.Remove(item);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static List<T> Random<T>(this List<T> variable, System.Random random, int Num)
	{
		List<T> list = new List<T>();
		List<T> list2 = new List<T>();
		list2.AddRange(variable);
		if (variable != null)
		{
			for (int i = 0; i < Num; i++)
			{
				if (list2.Count >= 1)
				{
					T item = list2.Random(random);
					list2.Remove(item);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static T Random<T>(this List<T> variable, string RandomKey, List<T> Except)
	{
		T result = default(T);
		List<T> list = new List<T>();
		if (variable != null)
		{
			list.AddRange(variable);
			if (Except != null)
			{
				foreach (T item in Except)
				{
					list.Remove(item);
				}
			}
		}
		if (list.Count >= 1)
		{
			int index = RandomInt(RandomKey, 0, variable.Count);
			if (list.IsValidIndex(index))
			{
				return list[index];
			}
		}
		return result;
	}

	public static T Random<T>(this List<T> variable, RandomClass randomClass, List<T> Except)
	{
		T result = default(T);
		List<T> list = new List<T>();
		if (variable != null)
		{
			list.AddRange(variable);
			if (Except != null)
			{
				foreach (T item in Except)
				{
					list.Remove(item);
				}
			}
		}
		if (list.Count >= 1)
		{
			int index = RandomInt(randomClass, 0, variable.Count);
			if (list.IsValidIndex(index))
			{
				return list[index];
			}
		}
		return result;
	}

	public static void InsertRandom<T>(this List<T> variable, string RandomKey, T Input)
	{
		if (variable != null)
		{
			int index = RandomInt(RandomKey, 0, variable.Count);
			variable.Insert(index, Input);
		}
	}

	public static void InsertRandom<T>(this List<T> variable, RandomClass randomClass, T Input)
	{
		if (variable != null)
		{
			int index = RandomInt(randomClass, 0, variable.Count);
			variable.Insert(index, Input);
		}
	}

	public static bool RandomPer(string RandomKey, int MaxPer, int Per)
	{
		return RandomInt(RandomKey, 0, MaxPer) < Per;
	}

	public static bool RandomPer(RandomClass randomClass, int MaxPer, int Per)
	{
		return RandomInt(randomClass, 0, MaxPer) < Per;
	}

	public static int RandomListPer(RandomClass randomClass, List<int> PerList)
	{
		int num = 0;
		foreach (int Per in PerList)
		{
			int num2 = Per;
			if (num2 <= 0)
			{
				num2 = 0;
			}
			num += num2;
		}
		int num3 = RandomInt(randomClass, 0, num);
		if (num > 1)
		{
			int num4 = 0;
			int num5 = 0;
			for (int i = 0; i < PerList.Count; i++)
			{
				if (PerList[i] > 0)
				{
					int num6 = PerList[i];
					if (num6 <= 0)
					{
						num6 = 0;
					}
					num5 += num6;
					if (num3 >= num4 && num3 < num5)
					{
						return i;
					}
					num4 += num6;
				}
			}
		}
		return 0;
	}

	public static int RandomListPer(string RandomKey, List<int> PerList)
	{
		int num = 0;
		foreach (int Per in PerList)
		{
			int num2 = Per;
			if (num2 <= 0)
			{
				num2 = 0;
			}
			num += num2;
		}
		int num3 = RandomInt(RandomKey, 0, num);
		if (num > 1)
		{
			int num4 = 0;
			int num5 = 0;
			for (int i = 0; i < PerList.Count; i++)
			{
				if (PerList[i] > 0)
				{
					int num6 = PerList[i];
					if (num6 <= 0)
					{
						num6 = 0;
					}
					num5 += num6;
					if (num3 >= num4 && num3 < num5)
					{
						return i;
					}
					num4 += num6;
				}
			}
		}
		return 0;
	}

	public static List<T> Shuffle<T>(string RandomKey, List<T> shuffle)
	{
		List<T> list = new List<T>();
		while (shuffle.Count > 0)
		{
			T item = shuffle.Random(RandomKey);
			list.Add(item);
			shuffle.Remove(item);
		}
		return list;
	}

	public static List<T> Shuffle<T>(RandomClass randomClass, List<T> shuffle)
	{
		List<T> list = new List<T>();
		while (shuffle.Count > 0)
		{
			T item = shuffle.Random(randomClass);
			list.Add(item);
			shuffle.Remove(item);
		}
		return list;
	}

	public static void NewBattleRandom(int num)
	{
		RandomSave.Instance.getRandomClass(RandomClassKey.InBattle).setCounter(RandomSave.Instance.getRandomClass(RandomClassKey.InBattle).counter + 4 * num + 5);
	}

	public static void NextStage()
	{
		RandomSave.Instance.getRandomClass(RandomClassKey.Enemy).setCounter(100 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.BattleClear).setCounter(100 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.Event).setCounter(150 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.StageChest).setCounter(20 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.Boss).setCounter(20 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.BattleReward).setCounter(100 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.FieldStore).setCounter(100 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.ScrollTeleport).setCounter(200 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.Celestial).setCounter(20 * PlayData.TSavedata.StageNum);
		RandomSave.Instance.getRandomClass(RandomClassKey.InBattle).setCounter(20 * PlayData.TSavedata.StageNum);
	}

	public static int RandomDropToClass(GDERandomDropData RandomData, System.Random rand)
	{
		return RandomListPer(new List<int> { RandomData.NoItem, RandomData.Common, RandomData.UnCommon, RandomData.Rare, RandomData.Unique, RandomData.Legendary }, rand) - 1;
	}

	public static int RandomDropToClass(string RandomKey, GDERandomDropData RandomData)
	{
		return RandomListPer(RandomKey, new List<int> { RandomData.NoItem, RandomData.Common, RandomData.UnCommon, RandomData.Rare, RandomData.Unique, RandomData.Legendary }) - 1;
	}

	public static int RandomListPer(List<int> PerList, System.Random rand)
	{
		int num = 0;
		foreach (int Per in PerList)
		{
			int num2 = Per;
			if (num2 <= 0)
			{
				num2 = 0;
			}
			num += num2;
		}
		int num3 = rand.Next(0, num);
		if (num > 1)
		{
			int num4 = 0;
			int num5 = 0;
			for (int i = 0; i < PerList.Count; i++)
			{
				if (PerList[i] > 0)
				{
					int num6 = PerList[i];
					if (num6 <= 0)
					{
						num6 = 0;
					}
					num5 += num6;
					if (num3 >= num4 && num3 < num5)
					{
						return i;
					}
					num4 += num6;
				}
			}
		}
		return 0;
	}
}
