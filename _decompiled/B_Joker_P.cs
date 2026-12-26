using UnityEngine;

public class B_Joker_P : Buff
{
	private Animator JokerPAni;

	public override void Init()
	{
		base.Init();
		if (JokerPAni != null)
		{
			JokerPAni.SetInteger("Stack", base.StackNum);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BE != null && JokerPAni == null)
		{
			JokerPAni = BE.GetComponent<Animator>();
			JokerPAni.SetInteger("Stack", base.StackNum);
		}
	}
}
