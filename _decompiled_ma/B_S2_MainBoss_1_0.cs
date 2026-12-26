using System.Collections;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_S2_MainBoss_1_0 : Buff, IP_Hit, IP_Dodge, IP_Awake
{
	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar)
		{
			Counter(SP);
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		Counter(SP);
	}

	public void Counter(SkillParticle SP)
	{
		if (!SP.SkillData.PlusHit && SP.SkillData.CounterEnable)
		{
			CastingSkill castingSkill = new CastingSkill();
			castingSkill.skill = Skill.TempSkill(GDEItemKeys.Skill_S_S2_Mainboss_1_0, BChar, BChar.MyTeam);
			castingSkill.Target = SP.UseStatus;
			castingSkill.Usestate = BChar;
			castingSkill.skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.EnemyCounterAttack(castingSkill));
		}
	}

	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(0.5f);
	}

	public void Awake()
	{
		BattleSystem.DelayInput(Wait());
		if (BChar.Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_0)
		{
			BattleSystem.DelayInput(BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_LubySp.Counter_L, targetlook: true));
		}
		else
		{
			BattleSystem.DelayInput(BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_LubySp.Counter_Sp, targetlook: true));
		}
	}
}
