using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Golem_P_1 : Skill_Extended
{
	public override void Init()
	{
		MySkill.AutoDelete = 1;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Golem_Ex_1).Particle_Path;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.Disposable)
			{
				continue;
			}
			foreach (Character item2 in PlayData.TSavedata.Party)
			{
				if (!item2.Incapacitated && item.User == item2.KeyData)
				{
					list.Add(item);
					break;
				}
			}
		}
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < 3; i++)
		{
			if (list.Count == 0)
			{
				continue;
			}
			GDESkillData gDESkillData = list.Random(BChar.GetRandomClass().Main);
			Skill skill = null;
			foreach (BattleChar aliveChar in BChar.MyTeam.GetAliveChars())
			{
				if (gDESkillData.User == aliveChar.Info.KeyData)
				{
					skill = Skill.TempSkill(gDESkillData.Key, aliveChar, BChar.MyTeam);
					skill._AP--;
					skill.isExcept = true;
					break;
				}
			}
			if (skill == null)
			{
				i--;
				continue;
			}
			list.Remove(gDESkillData);
			list2.Add(skill);
		}
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy.BuffFind(GDEItemKeys.Buff_B_Golem_P))
			{
				if (!(enemy.BuffReturn(GDEItemKeys.Buff_B_Golem_P) as P_Golem_0).golemSkillFlag)
				{
					BattleSystem.DelayInput(BattleText.InstBattleText_Co(enemy.MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy.Golem_0));
					(enemy.BuffReturn(GDEItemKeys.Buff_B_Golem_P) as P_Golem_0).golemSkillFlag = true;
				}
				break;
			}
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		BChar.MyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}
