using UnityEngine;

public class TutorialBattleUI : MonoBehaviour
{
	public Animator MainAnimator;

	public Animator TextAnimator;

	public GameObject Uipri;

	public GameObject UITextani;

	private void Start()
	{
		MainAnimator = Object.Instantiate(Uipri, BattleSystem.instance.MainUICanvas.transform).GetComponent<Animator>();
		TextAnimator = Object.Instantiate(UITextani, BattleSystem.instance.MainUICanvas.transform).GetComponent<Animator>();
	}

	private void Update()
	{
	}

	public void AniChange(string Aniname)
	{
		MainAnimator.Play(Aniname);
	}

	public void TextAniChange(string Aniname)
	{
		TextAnimator.Play(Aniname);
	}
}
