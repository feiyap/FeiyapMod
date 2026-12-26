using System;

namespace ChronoArkMod;

public static class Singleton<T>
{
	private static T _instance;

	private static readonly object LockObject = new object();

	public static T Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (LockObject)
				{
					if (_instance == null)
					{
						_instance = Activator.CreateInstance<T>();
					}
				}
			}
			return _instance;
		}
	}

	public static void Destory()
	{
		_instance = default(T);
	}
}
