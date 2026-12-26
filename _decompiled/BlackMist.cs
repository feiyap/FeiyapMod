using UnityEngine;

public class BlackMist : MonoBehaviour
{
	public Animator MistAni;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void MistOn()
	{
		BattleSystem.instance._BattleMapSc.MistOn();
	}
}
