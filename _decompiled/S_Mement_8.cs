using System.Collections.Generic;
using GameDataEditor;

public class S_Mement_8 : Skill_Extended, IP_LogUpdate, IP_PlayerTurn
{
	public int PlusDmg
	{
		get
		{
			if (BattleSystem.instance == null || BattleSystem.instance.BattleLogs == null || BattleSystem.instance.TurnNum <= 0)
			{
				return 0;
			}
			return (int)((float)(0 + BattleSystem.instance.BattleLogs.getSkills((BattleLog log) => log.Turn >= BattleSystem.instance.TurnNum - 1, (Skill skill) => skill.MySkill.KeyID == GDEItemKeys.Skill_S_Mement_P).Count) * (BChar.GetStat.atk * 0.3f));
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.3f)).ToString()).Replace("&b", SkillBasePlus.Target_BaseDMG.ToString());
	}

	public void LogUpdate(BattleLog log)
	{
		SkillBasePlus.Target_BaseDMG = PlusDmg;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseDMG = PlusDmg;
	}

	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseDMG = PlusDmg;
	}

	public override void HandInit()
	{
		base.HandInit();
		SkillBasePlus.Target_BaseDMG = PlusDmg;
	}

	public void Turn()
	{
		SkillBasePlus.Target_BaseDMG = PlusDmg;
	}
}
