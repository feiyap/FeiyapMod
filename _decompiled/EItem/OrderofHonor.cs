using GameDataEditor;

namespace EItem;

public class OrderofHonor : EquipBase, IP_PlayerTurn
{
	public override void Init()
	{
		PlusStat.atk = 1f;
		PlusStat.reg = 1f;
		PlusStat.crihit = 5;
		base.Init();
	}

	public void Turn()
	{
		if (BattleSystem.instance.EnemyList.Count != 0 && BChar.BuffFind(GDEItemKeys.Buff_B_OrderofHonor) && BChar.BuffReturn(GDEItemKeys.Buff_B_OrderofHonor).StackNum >= 5)
		{
			BChar.BuffRemove(GDEItemKeys.Buff_B_OrderofHonor, ForceRemove: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Execution, BChar, BChar.MyTeam), NotDraw: true);
		}
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_OrderofHonor_0, BChar);
		}
	}
}
