using GameDataEditor;

namespace EItem;

public class FlameDarkSword : EquipBase, IP_SkillUse_Target
{
	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (SP.TargetChar.Count == 1 && SP.LastHit && !SP.SkillData.PlusHit && SP.SkillData.IsDamage && RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 50))
		{
			Skill skill = new Skill();
			skill.PlusHit = true;
			skill.Init(new GDESkillData(GDEItemKeys.Skill_S_FlameDarkSword), SP.UseStatus, BChar.MyTeam);
			SP.UseStatus.ParticleOut(skill, hit);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 20;
		PlusStat.hit = 5f;
		PlusPerStat.MaxHP = -10;
	}
}
