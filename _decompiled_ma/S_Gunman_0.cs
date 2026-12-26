using System.Collections.Generic;
using GameDataEditor;

public class S_Gunman_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> list = new List<BattleChar>();
		if (BattleSystem.instance.AllyList.Count == 2 || BattleSystem.instance.AllyList.Count == 1)
		{
			list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		}
		else if (BattleSystem.instance.AllyList.Count >= 3)
		{
			int num = 0;
			for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
			{
				if (BattleSystem.instance.AllyTeam.AliveChars[i] == Targets[0])
				{
					num = i;
				}
			}
			List<BattleAlly> allyList = BattleSystem.instance.AllyList;
			new List<BattleChar>();
			if (num != 0)
			{
				list.Add(allyList[num - 1]);
			}
			else
			{
				list.Add(allyList[allyList.Count - 1]);
			}
			if (allyList.Count > num + 1)
			{
				list.Add(allyList[num + 1]);
			}
			else
			{
				list.Add(allyList[0]);
			}
		}
		List<Skill> list2 = new List<Skill>();
		foreach (BattleChar item in list)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_0_2, BChar, BChar.MyTeam);
			if (item.BuffFind(GDEItemKeys.Buff_B_SR_GunmanBoss_P_1))
			{
				Skill_Extended skill_Extended = new Skill_Extended();
				skill_Extended.PlusPerStat.Damage = 66 * item.BuffReturn(GDEItemKeys.Buff_B_SR_GunmanBoss_P_1).StackNum;
				skill.ExtendedAdd(skill_Extended);
			}
			Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_0_1, item, item.MyTeam);
			(skill2.ExtendedFind("S_Gunman_0_1") as S_Gunman_0_1).Damage = skill.TargetDamage;
			list2.Add(skill2);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, "", back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_0_2, BChar, BChar.MyTeam);
		if (Mybutton.Myskill.Master.BuffFind(GDEItemKeys.Buff_B_SR_GunmanBoss_P_1))
		{
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.PlusPerStat.Damage = 66 * Mybutton.Myskill.Master.BuffReturn(GDEItemKeys.Buff_B_SR_GunmanBoss_P_1).StackNum;
			skill.ExtendedAdd(skill_Extended);
		}
		BChar.ParticleOut(skill, Mybutton.Myskill.Master);
		Mybutton.Myskill.Master.BuffAdd(GDEItemKeys.Buff_B_SR_GunmanBoss_P_1, BChar);
	}
}
