using GameDataEditor;

namespace EItem;

public class MessiahbladesPrototype : EquipBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = 2f;
		PlusStat.hit = 5f;
		PlusStat.dod = 5f;
	}

	public void Turn()
	{
		Skill skill = new Skill();
		skill.Init(new GDESkillData(GDEItemKeys.Skill_S_MessiahbladesPrototype), BChar, BChar.MyTeam);
		skill.NotCount = true;
		skill.isExcept = true;
		skill.AutoDelete = 1;
		BChar.MyTeam.Add(skill.CloneSkill(), NotDraw: true);
	}
}
