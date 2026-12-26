using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class P_S2_MainBoss_1_Left : P_S2_MainBoss_1, IP_SkillUse_Target, IP_PlayerTurn_1, IP_BattleStart_Ones, IP_EnemyAttackScene
{
	private bool skill_add;

	public BattleChar RightChar
	{
		get
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_1)
				{
					return enemy;
				}
			}
			return null;
		}
	}

	public void Turn1()
	{
		if (!skill_add)
		{
			skill_add = true;
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S2_MainBoss_1_Lucy_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		Skill skill = new Skill();
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item.MySkill.KeyID == GDEItemKeys.Skill_S_S2_MainBoss_1_Lucy_0)
			{
				skill = item;
				break;
			}
		}
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			if (item2.MySkill.KeyID == GDEItemKeys.Skill_S_S2_MainBoss_1_Lucy_0)
			{
				skill = item2;
				break;
			}
		}
		if (skill.Master != null)
		{
			BattleSystem.instance.AllyTeam.ForceDrawF(skill);
		}
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		hit.BuffAdd(GDEItemKeys.Buff_B_S2_Mainboss_1_LeftDebuff, BChar);
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (Ins.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Trisha) == null)
		{
			BattleSystem.DelayInput(BattleText.InstBattleText_Co((RightChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_LubySp.Battlestart_0));
			BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_LubySp.Battlestart_1));
			return;
		}
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((RightChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_LubySp.Trisha_0));
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_LubySp.Trisha_1));
		BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(Ins.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Trisha), "......"));
	}

	public IEnumerator EnemyAttackScene(Skill UseSkill, List<BattleChar> Targets)
	{
		if (UseSkill.MySkill.KeyID == GDEItemKeys.Skill_S_S2_Mainboss_1_Left_3)
		{
			yield return BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_LubySp.Phase2);
		}
	}
}
