using System.Linq;
using GameDataEditor;

public class P_FanaticBoss_Summon : Buff, IP_Dead
{
	public void Dead()
	{
		BattleChar battleChar = new BattleChar();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.NullCheck() && aliveChar.Info != null && aliveChar.Info.Equip != null && aliveChar.Info.Equip.Any((ItemBase q) => q != null && q.itemkey == GDEItemKeys.Item_Equip_Torch_FanaticBoss))
			{
				battleChar = aliveChar;
			}
		}
		if (!battleChar.NullCheck())
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Torch_Bonus, battleChar, battleChar.MyTeam), NotDraw: true);
		}
	}
}
