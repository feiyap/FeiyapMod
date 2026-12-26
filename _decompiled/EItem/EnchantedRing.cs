using GameDataEditor;

namespace EItem;

public class EnchantedRing : EquipBase, IP_PlayerTurn, IP_BattleStart_Ones, IP_TurnEnd
{
	public bool flag;

	public void BattleStart(BattleSystem Ins)
	{
		flag = false;
	}

	public override void Init()
	{
		PlusStat.dod = 4f;
	}

	public void Turn()
	{
		if (!flag)
		{
			int per = 50;
			if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, per))
			{
				BattleSystem.DelayInput(BattleSystem.instance.ForceAction(Skill.TempSkill(GDEItemKeys.Skill_S_EnchantedRing, BChar.MyTeam.DummyCharAlly, BChar.MyTeam), BChar, UseButton: false, Debuff: false, Quick: true));
			}
		}
	}

	public void TurnEnd()
	{
		flag = false;
	}
}
