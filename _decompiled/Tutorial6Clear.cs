using UnityEngine;

public class Tutorial6Clear : MonoBehaviour
{
	public Animator MyAni;

	private void Update()
	{
		if (BattleSystem.instance.EnemyCheck)
		{
			MyAni.Play("Tutorial_Off");
		}
	}
}
