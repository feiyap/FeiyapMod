using GameDataEditor;

namespace PItem;

public class BrightShield : PassiveBase
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.Info.IsGetStatActive() && aliveChar.GetStat.Strength && !aliveChar.BuffFind(GDEItemKeys.Buff_B_BrightShield))
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_BrightShield, aliveChar);
			}
		}
	}
}
