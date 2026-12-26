using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Red_R2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.AllyTeam.AliveChars_Vanish);
		list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars_Vanish);
		foreach (BattleChar item in list.FindAll((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_B_TW_Red_3_T)))
		{
			item.BuffReturn(GDEItemKeys.Buff_B_TW_Red_3_T).BuffData.MaxStack = 3;
		}
		BattleSystem.DelayInput(Del());
	}

	public IEnumerator Del()
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_TW_Red_3_T, BChar);
		}
		yield break;
	}
}
