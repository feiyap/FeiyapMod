using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Queen_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> variable = new List<Skill>
		{
			Skill.TempSkill(GDEItemKeys.Skill_S_Queen_5_0, BChar, BChar.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Queen_5_1, BChar, BChar.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Queen_5_2, BChar, BChar.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Queen_5_3, BChar, BChar.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Queen_5_4, BChar, BChar.MyTeam)
		};
		BattleSystem.instance.AllyTeam.Draw(2);
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(variable.Random(BChar.GetRandomClass().Main, 1), Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.FreeUse = true;
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Queen_5_0)
		{
			foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
			{
				List<Buff> list = new List<Buff>();
				list.AddRange(aliveChar.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true));
				if (list.Count != 0)
				{
					Buff buff = list.Random(BChar.GetRandomClass().Main);
					BChar.ParticleOut(MySkill, Mybutton.Myskill, buff.BChar);
					buff.SelfDestroy();
				}
			}
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Queen_5_1)
		{
			BChar.ParticleOut(MySkill, Mybutton.Myskill, BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main));
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Queen_5_2)
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 250));
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Queen_5_3)
		{
			BattleSystem.instance.AllyTeam.Draw(2);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Queen_5_4)
		{
			BattleSystem.instance.AllyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 100);
		}
	}
}
