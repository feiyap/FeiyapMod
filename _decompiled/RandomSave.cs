using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;
using UnityEngine;

public class RandomSave
{
	public List<List<string>> Skills = new List<List<string>>();

	public List<RandomClass> randomList = new List<RandomClass>();

	public List<string> ExtraRandomKeys = new List<string>();

	private List<string> _randomKeyList = new List<string>();

	public int _seed;

	public RandomClass BaseRandomClass;

	public static RandomSave Instance => PlayData.TSavedata.randomSave;

	public List<string> randomKeyList
	{
		get
		{
			if (_randomKeyList.Count == 0)
			{
				_randomKeyList = (from field in typeof(RandomClassKey).GetFields()
					select field.Name).ToList();
			}
			List<string> list = new List<string>();
			list.AddRange(_randomKeyList);
			list.AddRange(ExtraRandomKeys);
			return list;
		}
	}

	[XmlIgnore]
	public int seed
	{
		get
		{
			if (_seed == 0)
			{
				SetRandom();
			}
			return _seed;
		}
		set
		{
			SetRandom(value);
		}
	}

	public RandomClass getRandomClass(string key)
	{
		if (randomList.Count == 0)
		{
			SetRandom();
		}
		int num = randomKeyList.IndexOf(key);
		if (num == -1)
		{
			RandomClass randomClass = RandomClass.CreateRandomClass(seed, key);
			setRandomClass(key, randomClass);
			return randomClass;
		}
		return randomList[num];
	}

	public void setRandomClass(string key, RandomClass randomClass)
	{
		int num = randomKeyList.IndexOf(key);
		if (num == -1)
		{
			ExtraRandomKeys.Add(key);
			randomList.Add(randomClass);
		}
		else
		{
			randomList[num] = randomClass;
		}
	}

	public void SetRandom()
	{
		_seed = Random.Range(0, int.MaxValue);
		SetRandom(_seed);
	}

	public void SetRandom(int Seed)
	{
		_seed = Seed;
		randomList.Clear();
		_randomKeyList.Clear();
		ExtraRandomKeys.Clear();
		BaseRandomClass = RandomClass.CreateRandomClass(_seed);
		foreach (string randomKey in randomKeyList)
		{
			_ = randomKey;
			randomList.Add(RandomClass.CreateRandomClass(BaseRandomClass));
		}
	}
}
