using System.Collections;
using DG.Tweening;
using UnityEngine;

public class BattleBlackBackground : MonoBehaviour
{
	public SpriteRenderer MainImage;

	public float Nowalpha;

	public Color NowColor;

	public BattleChar WhoSkill;

	public bool NowUsed;

	public bool Direct;

	private void Start()
	{
		Nowalpha = 0f;
		NowColor = new Color(0f, 0f, 0f, 0f);
	}

	public void FixedUpdate()
	{
		NowColor.a = Nowalpha;
		MainImage.color = NowColor;
		if (Direct || NowUsed || !(BattleSystem.instance != null) || Nowalpha == 0f)
		{
			return;
		}
		if (BattleSystem.instance.Particles.Count != 0 && WhoSkill != null)
		{
			if (BattleSystem.instance.Particles.Find((SkillParticle a) => WhoSkill != null && a.UseStatus == WhoSkill) == null)
			{
				SetBackground(0f, 1.5f, null);
			}
		}
		else
		{
			SetBackground(0f, 1.5f, null);
		}
	}

	public void SetBackground(float TargetAlpha, float Time, BattleChar WhoSkillt)
	{
		DOTween.To(() => Nowalpha, delegate(float x)
		{
			Nowalpha = x;
		}, TargetAlpha, Time);
		WhoSkill = WhoSkillt;
		NowUsed = true;
		StartCoroutine(TimeWait(Time));
	}

	public void SetBackgroundDirect(float TargetAlpha, float Time)
	{
		DOTween.To(() => Nowalpha, delegate(float x)
		{
			Nowalpha = x;
		}, TargetAlpha, Time);
		Direct = true;
		StartCoroutine(TimeWait(Time));
	}

	public void SetBackgroundDirectOff()
	{
		Direct = false;
	}

	public IEnumerator TimeWait(float Time)
	{
		yield return new WaitForSecondsRealtime(Time);
		NowUsed = false;
	}
}
