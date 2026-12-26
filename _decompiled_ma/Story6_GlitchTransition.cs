using UnityEngine;

public class Story6_GlitchTransition : MonoBehaviour
{
	public Animator Crack;

	public int CrackAniNum;

	public Story6_MeetCrackMatarial MainMatar;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void GlitchTrans()
	{
		UIManager.inst.UIcameraAni.Play("UI_Story_GlitchScenetransition");
	}

	public void CrackInt()
	{
		if (Crack == null)
		{
			MainMatar = UIManager.inst.TextDialogue.MovingCutsc.GetComponent<Story6_Link>().MainLink[0].GetComponent<Story6_MeetCrackMatarial>();
			Crack = UIManager.inst.TextDialogue.MovingCutsc.GetComponent<Story6_Link>().MainLink[1].GetComponent<Animator>();
		}
		CrackAniNum++;
		Crack.SetInteger("New Int", CrackAniNum);
	}
}
