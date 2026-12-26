using UnityEngine;

public class Tutorial5Clear : MonoBehaviour
{
	public Animator MyAni;

	private void Update()
	{
		if (BattleSystem.instance != null && BattleSystem.instance.SelectedSkill != null)
		{
			MyAni.Play("Tutorial_Off");
		}
	}
}
