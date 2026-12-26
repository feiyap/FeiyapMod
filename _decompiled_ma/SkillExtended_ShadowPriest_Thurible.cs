using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_ShadowPriest_Thurible : Skill_Extended
{
	private BattleChar Maincharacter;

	public int HealNum;

	public bool SpecialTargetChange
	{
		get
		{
			bool result = false;
			foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
			{
				if (aliveChar.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_13_T))
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", HealNum.ToString());
	}

	public override void Init()
	{
		if (Maincharacter == null)
		{
			BattleChar battleChar = BattleSystem.instance.AllyTeam.Chars.Find((BattleChar bc) => bc.Info.KeyData == GDEItemKeys.Character_ShadowPriest);
			if (battleChar == null)
			{
				HealNum = 5;
			}
			else
			{
				Maincharacter = battleChar;
				HealNum = 5 + (int)Misc.PerToNum(Maincharacter.Info.get_stat.atk, 30f);
			}
		}
		IsHeal = true;
		SkillBasePlus.Target_BaseHeal = HealNum;
		if (SpecialTargetChange)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_onetarget);
		}
		else
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (SpecialTargetChange && !Targets[0].Info.Ally)
		{
			IsHeal = false;
			IsDamage = true;
			SkillBasePlus.Target_BaseDMG = (int)((double)HealNum * 1.5);
			PlusSkillPerStat.Heal = -99999;
			SkillBasePlus.Target_BaseHeal = 0;
		}
	}
}
