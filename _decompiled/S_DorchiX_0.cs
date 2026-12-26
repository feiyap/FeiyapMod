using System.Collections.Generic;
using GameDataEditor;

public class S_DorchiX_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		MySkill.MySkill.Name = MySkill.MySkill.Name.Replace("&a", (SaveManager.NowData.DorchiKill + 2).ToString());
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		hit.Damage(BChar, (int)((float)hit.GetStat.maxhp * 0.75f), Cri: false, Pain: true, NOEFFECT: false, 100);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_DorchiX_0_T, BChar);
	}
}
