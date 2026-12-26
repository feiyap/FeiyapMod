using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_ShadowPriest_1 : SkillExtended_ShadowPriest
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (base.MainThurible != null && base.MainThurible.ChargeNow >= 1)
		{
			TargetBuff.Clear();
			base.MainThurible.ChargeNow--;
			BuffTag buffTag = new BuffTag();
			buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_ShadowPriest_1_T);
			buffTag.User = BChar;
			TargetBuff.Add(buffTag);
		}
		if (!(Targets[0] is BattleEnemy))
		{
			return;
		}
		if ((Targets[0] as BattleEnemy).istaunt)
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (enemy != Targets[0] && enemy.istaunt)
				{
					Targets.Add(enemy);
				}
			}
			return;
		}
		foreach (BattleEnemy enemy2 in BattleSystem.instance.EnemyList)
		{
			if (enemy2 != Targets[0] && !enemy2.istaunt)
			{
				Targets.Add(enemy2);
			}
		}
	}
}
