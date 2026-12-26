using System.Collections;
using GameDataEditor;

public class B_OrderofHonor_0 : Buff, IP_Dead
{
	public void Dead()
	{
		base.Usestate_L.BuffAdd(GDEItemKeys.Buff_B_OrderofHonor, base.Usestate_L);
		BattleSystem.DelayInputAfter(SkillADD());
	}

	public IEnumerator SkillADD()
	{
		if (base.Usestate_L.BuffReturn(GDEItemKeys.Buff_B_OrderofHonor).StackNum >= 6 && BattleSystem.instance.EnemyList.Count != 0)
		{
			base.Usestate_L.BuffRemove(GDEItemKeys.Buff_B_OrderofHonor, ForceRemove: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Execution, base.Usestate_L, base.Usestate_L.MyTeam), NotDraw: true);
		}
		yield return null;
	}
}
