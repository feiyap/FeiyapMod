using GameDataEditor;

namespace Curse;

public class Curse_morale_low : EquipCurse, IP_PlayerTurn
{
	public void Turn()
	{
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 50))
		{
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(Skill.TempSkill(GDEItemKeys.Skill_S_Curse_morale_low, BChar.MyTeam.DummyCharAlly, BChar.MyTeam), BChar, UseButton: false, Debuff: false, Quick: true));
		}
	}
}
