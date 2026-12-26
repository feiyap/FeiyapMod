using System.Collections.Generic;
using GameDataEditor;

public class Ai_King : AI
{
	public int Phase = 1;

	public bool Skill_0_Useflag;

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_S4_King_P2Start)
		{
			foreach (Buff buff in BChar.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false))
			{
				buff.SelfDestroy();
			}
			return 0;
		}
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_S4_King_P2_0)
		{
			return 99;
		}
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_S4_King_P2_1)
		{
			if (!BChar.BuffFind(GDEItemKeys.Buff_B_S4_King_P2_P))
			{
				foreach (Buff buff2 in BChar.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false))
				{
					buff2.SelfDestroy();
				}
				return 0;
			}
			return 1;
		}
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_S4_King_P2Start_0)
		{
			foreach (Buff buff3 in BChar.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false))
			{
				buff3.SelfDestroy();
			}
			return 0;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (Phase == 1)
		{
			try
			{
				if (BChar.BuffFind(GDEItemKeys.Buff_B_S4_King_P2Start_S) || BChar.SkillQueue.Find((CastingSkill a) => a.skill.MySkill.KeyID == GDEItemKeys.Skill_S_S4_King_P2Start) != null)
				{
					return null;
				}
			}
			catch
			{
			}
			if (BChar.BuffFind(GDEItemKeys.Buff_B_S4_King_P1_Half))
			{
				return BChar.Skills[3];
			}
			List<Skill> list = new List<Skill>();
			list.Add(BChar.Skills[1]);
			list.Add(BChar.Skills[2]);
			switch (ActionCount)
			{
			case 1:
				if (!Skill_0_Useflag && BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == GDEItemKeys.Enemy_S4_King_minion_0) == null)
				{
					Skill_0_Useflag = true;
				}
				return list[0];
			case 0:
				if (BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == GDEItemKeys.Enemy_S4_King_minion_0) == null && Skill_0_Useflag)
				{
					Skill_0_Useflag = false;
					return BChar.Skills[0];
				}
				return list[1];
			default:
				return list.Random(BChar.GetRandomClass().SkillSelect);
			}
		}
		if (Phase == 2)
		{
			if (BChar.BuffFind(GDEItemKeys.Buff_B_S4_King_P2Start_S) || BChar.SkillQueue.Find((CastingSkill a) => a.skill.MySkill.KeyID == GDEItemKeys.Skill_S_S4_King_P2Start) != null)
			{
				return null;
			}
			if (BChar.BuffFind(GDEItemKeys.Buff_B_S4_King_Last))
			{
				return null;
			}
			if (ActionCount == 0)
			{
				return BChar.Skills[5];
			}
			return BChar.Skills[4];
		}
		return null;
	}
}
