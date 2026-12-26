using System;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;
using UnityEngine;

public class RandomClass
{
	public int counter;

	public int seed;

	[XmlIgnore]
	private System.Random _random;

	[XmlIgnore]
	private System.Random random
	{
		get
		{
			if (_random == null)
			{
				init();
			}
			return _random;
		}
	}

	public void init()
	{
		_random = new System.Random(seed);
		for (int i = 0; i < counter; i++)
		{
			_random.Next();
		}
	}

	public static RandomClass CreateRandomClass()
	{
		return new RandomClass
		{
			seed = UnityEngine.Random.Range(0, int.MaxValue),
			counter = UnityEngine.Random.Range(0, 100)
		};
	}

	public static RandomClass CreateRandomClass(int seed)
	{
		return new RandomClass
		{
			seed = seed
		};
	}

	public static int GenerateSeedFromText(string text)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToInt32(sHA.ComputeHash(Encoding.UTF8.GetBytes(text)), 0);
	}

	public static RandomClass CreateRandomClass(int seed, string key)
	{
		return new RandomClass
		{
			seed = GenerateSeedFromText(seed + key)
		};
	}

	public static RandomClass CreateRandomClass(RandomClass baseRandomClass)
	{
		return new RandomClass
		{
			seed = RandomManager.RandomInt(baseRandomClass, 0, int.MaxValue)
		};
	}

	public static RandomClass CreateRandomClass(int seed, int counter)
	{
		return new RandomClass
		{
			seed = seed,
			counter = counter
		};
	}

	public RandomClass Copy()
	{
		return CreateRandomClass(seed, counter);
	}

	public void setCounter(int targetCounter)
	{
		if (counter < targetCounter)
		{
			int num = targetCounter - counter;
			for (int i = 0; i < num; i++)
			{
				RandomBool();
			}
		}
		else
		{
			Debug.LogError("ERROR: Counter is already larger than target counter!");
		}
	}

	public int RandomInt(int maxvalue)
	{
		CounterPlus();
		return random.Next(maxvalue);
	}

	public int RandomInt(int minvalue, int maxvalue)
	{
		CounterPlus();
		return random.Next(minvalue, maxvalue);
	}

	public bool RandomBool()
	{
		CounterPlus();
		return (random.Next() & 1) != 0;
	}

	public void CounterPlus()
	{
		counter++;
	}

	public double RandomDouble(double minvalue = 0.0, double maxvalue = 1.0)
	{
		CounterPlus();
		return random.NextDouble() * (maxvalue - minvalue) + minvalue;
	}

	public float RandomFloat(float minvalue = 0f, float maxvalue = 1f)
	{
		CounterPlus();
		return (float)random.NextDouble() * (maxvalue - minvalue) + minvalue;
	}

	public bool RandomBool(float chance)
	{
		CounterPlus();
		return random.NextDouble() < (double)chance;
	}
}
