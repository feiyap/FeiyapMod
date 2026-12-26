using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Leryn_9 : Buff, IP_BeforeHit
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BeforeHit(SkillParticle SP, int DMG, bool Cri)
	{
		BattleSystem.instance.EffectDelaysAfter.Enqueue(Del(DMG));
	}

	private IEnumerator Del(int Dmg)
	{
		yield return new WaitForFixedUpdate();
		if (Dmg >= 1 && BattleSystem.instance.AllyTeam.Skills.Count <= 4)
		{
			BattleSystem.instance.AllyTeam.Draw(Drawinput);
		}
	}

	public void Drawinput(Skill skill)
	{
		skill.AutoDelete = 1;
	}
}
