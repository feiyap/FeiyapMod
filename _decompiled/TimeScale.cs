using UnityEngine;

public class TimeScale : MonoBehaviour
{
	public Animator ani;

	public float TimeS;

	public bool Hard;

	private void Start()
	{
	}

	private void Update()
	{
		Hard = false;
		Time.timeScale = TimeS;
	}

	public void NomalHit()
	{
		if (!Hard && !ani.GetCurrentAnimatorStateInfo(0).IsName("HitHard"))
		{
			ani.Play("HitNomal");
		}
	}

	public void DeadelyHit()
	{
		ani.Play("HitHard");
		Hard = true;
	}

	public void HitAlly()
	{
		if (!Hard && !ani.GetCurrentAnimatorStateInfo(0).IsName("HitHard"))
		{
			ani.Play("HitEnemy");
		}
	}
}
