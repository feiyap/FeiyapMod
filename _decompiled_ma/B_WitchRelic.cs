using GameDataEditor;
using PItem;

public class B_WitchRelic : Buff
{
	public WitchRelic Main;

	public override void Init()
	{
		base.Init();
		if (base.StackNum == 2)
		{
			Main?.ShinyEffect();
			SelfDestroy();
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_WitchRelic, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
	}
}
