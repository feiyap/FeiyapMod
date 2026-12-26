using GameDataEditor;

namespace PItem;

public class TankRelic : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == BattleSystem.instance.FogTurn)
		{
			ShinyEffect();
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_TankRelic, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
			skill.FreeUse = true;
			skill.PlusHit = true;
			BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BattleSystem.instance.AllyTeam.LucyChar, skill, Debuff: false, Quick: true, UseButton: false));
		}
	}
}
