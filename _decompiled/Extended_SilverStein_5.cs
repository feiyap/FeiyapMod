using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class Extended_SilverStein_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw(2);
		List<Skill> list = new List<Skill>();
		if (MySkill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_SilverStein_5_Ex0) == null)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_SilverStein_5_0, MySkill.Master, MySkill.Master.MyTeam));
		}
		if (MySkill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_SilverStein_5_Ex1) == null)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_SilverStein_5_1, MySkill.Master, MySkill.Master.MyTeam));
		}
		if (MySkill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_SilverStein_5_Ex2) == null)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_SilverStein_5_2, MySkill.Master, MySkill.Master.MyTeam));
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void ExAdd(Skill_Extended Ex)
	{
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			if (item.MySkill.KeyID == MySkill.MySkill.KeyID)
			{
				item.ExtendedAdd_Battle(Ex);
				return;
			}
		}
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item2.MySkill.KeyID == MySkill.MySkill.KeyID)
			{
				item2.ExtendedAdd_Battle(Ex);
				return;
			}
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.MySkill.KeyID == MySkill.MySkill.KeyID)
			{
				skill.ExtendedAdd_Battle(Ex);
				break;
			}
		}
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_SilverStein_5_0)
		{
			MasterAudio.PlaySound("SilverStein_Flear");
			foreach (BattleAlly ally in BattleSystem.instance.AllyList)
			{
				foreach (Buff buff in ally.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: true))
				{
					buff.SelfDestroy();
				}
			}
			ExAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SilverStein_5_Ex0));
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_SilverStein_5_1)
		{
			MasterAudio.PlaySound("SilverStein_Sig");
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if ((object)enemy != null && enemy.istaunt)
				{
					foreach (Buff buff2 in enemy.Buffs)
					{
						if (buff2.BuffData.TauntStat)
						{
							buff2.SelfDestroy();
						}
					}
				}
				else
				{
					enemy.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, enemy);
				}
			}
			ExAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SilverStein_5_Ex1));
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_SilverStein_5_2)
		{
			MasterAudio.PlaySound("SilverStein_Coin");
			BattleSystem.instance.AllyTeam.AP++;
			ExAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SilverStein_5_Ex2));
		}
	}
}
