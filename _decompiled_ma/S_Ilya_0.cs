using System.Collections;
using GameDataEditor;
using UnityEngine;

public class S_Ilya_0 : SkillExtedned_IlyaP, IP_SkillUseHand_Team
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void IlyaWaste()
	{
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BChar, MySkill, Debuff: false, Quick: true, UseButton: false));
		BattleSystem.DelayInput(Draw());
	}

	public IEnumerator Draw()
	{
		if (!MySkill.isExcept)
		{
			bool flag = false;
			foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
			{
				if (skill.CharinfoSkilldata == MySkill.CharinfoSkilldata)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._ForceDrawList(MySkill.CharinfoSkilldata, null, Force: true));
			}
		}
		else
		{
			int num = -1;
			for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count; i++)
			{
				if (BattleSystem.instance.AllyTeam.Skills_UsedDeck[i].CharinfoSkilldata == MySkill.CharinfoSkilldata)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				BattleSystem.instance.AllyTeam.Skills_UsedDeck.RemoveAt(num);
			}
			else
			{
				for (int j = 0; j < BattleSystem.instance.AllyTeam.Skills_Deck.Count; j++)
				{
					if (BattleSystem.instance.AllyTeam.Skills_Deck[j].CharinfoSkilldata == MySkill.CharinfoSkilldata)
					{
						BattleSystem.instance.AllyTeam.Skills_Deck.RemoveAt(j);
						break;
					}
				}
			}
		}
		yield return null;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (flag)
		{
			PlusSkillStat.cri = 100f;
			NotCount = true;
			SkillParticleOn();
		}
	}

	public override void HandInit()
	{
		base.HandInit();
		flag = true;
		PlusSkillStat.cri = 100f;
		NotCount = true;
		SkillParticleOn();
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill != MySkill)
		{
			BattleSystem.DelayInputAfter(Delay());
		}
	}

	public IEnumerator Delay()
	{
		yield return new WaitForFixedUpdate();
		flag = false;
		PlusSkillStat.cri = 0f;
		NotCount = false;
		SkillParticleOff();
	}
}
