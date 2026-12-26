using UnityEngine;

public class BattleWait : MonoBehaviour
{
	public void Awake()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.BattleWaitList.Add(base.gameObject);
		}
	}

	public void OnDestroy()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.BattleWaitList.Remove(base.gameObject);
		}
	}
}
