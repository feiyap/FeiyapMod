using System.Collections;
using GameDataEditor;
using UnityEngine;

public class P_Hein : Passive_Char, IP_Kill, IP_BattleStart_Ones
{
	private bool AttackFlag;

	public void BattleStart(BattleSystem Ins)
	{
		AttackFlag = false;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void KillEffect(SkillParticle SP)
	{
		if (!(SP.SkillKey == GDEItemKeys.Skill_S_Execution) && !(SP.SkillKey == GDEItemKeys.Skill_S_StraightFlush_0) && SP.UseStatus == BChar && !AttackFlag)
		{
			AttackFlag = true;
			Skill skill = SP.SkillData.CloneSkill(Perfect: true);
			Extended_Hein_P extended_Hein_P = new Extended_Hein_P();
			extended_Hein_P.PassiveUseNum = 0;
			if (SP.SkillData.ExtendedFind("Extended_Hein_P") != null)
			{
				extended_Hein_P.PassiveUseNum = (SP.SkillData.ExtendedFind("Extended_Hein_P") as Extended_Hein_P).PassiveUseNum;
			}
			if (skill.ExtendedFind("Extended_Hein_P") == null)
			{
				skill.ExtendedAdd(extended_Hein_P);
			}
			extended_Hein_P.PassiveUseNum++;
			if (skill.ExtendedFind("Extended_Hein_P") != null)
			{
				(skill.ExtendedFind("Extended_Hein_P") as Extended_Hein_P).PassiveUseNum = extended_Hein_P.PassiveUseNum;
			}
			if (SP.SkillData.ExtendedFind("Extended_Hein_P_Text") == null)
			{
				Extended_Hein_P_Text extended = new Extended_Hein_P_Text();
				skill.ExtendedAdd(extended);
			}
			skill.NotCount = true;
			skill.AP = 0;
			skill.Counting = -99;
			bool allyKill = false;
			if (SP.TargetChar.Count >= 1)
			{
				allyKill = SP.TargetChar[0].Info.Ally;
			}
			BattleSystem.DelayInput(PassiveAttack(skill, allyKill));
		}
	}

	public IEnumerator PassiveAttack(Skill AttackSkill, bool allyKill)
	{
		yield return new WaitForSeconds(0.2f);
		AttackFlag = false;
		if (!allyKill && BattleSystem.instance.EnemyList.Count != 0)
		{
			yield return BattleSystem.instance.ForceAction(AttackSkill, BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: false, Quick: true);
		}
		else if (allyKill && BattleSystem.instance.EnemyList.Count != 0)
		{
			yield return BattleSystem.instance.ForceAction(AttackSkill, BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: false, Quick: true);
		}
	}
}
