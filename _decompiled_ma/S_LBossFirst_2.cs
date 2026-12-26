using System.Collections.Generic;
using GameDataEditor;

public class S_LBossFirst_2 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!(aliveChar.Info.KeyData == GDEItemKeys.Character_Phoenix) || aliveChar.HP >= 0)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_2_Plus, aliveChar, aliveChar.MyTeam);
				(skill.ExtendedFind("S_LBossFirst_2_Plus") as S_LBossFirst_2_Plus).Char = BChar;
				list.Add(skill);
			}
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, "", back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_2_Plus_Hit, BChar, BChar.MyTeam);
		BChar.ParticleOut(skill, Mybutton.Myskill.Master);
		Mybutton.Myskill.Master.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_2_T, BChar);
	}
}
