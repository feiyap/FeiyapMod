using GameDataEditor;

public class B_Phoenix_4 : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (BattleChar @char in BChar.BattleInfo.AllyTeam.Chars)
		{
			if (!@char.IsDead && !@char.BuffFind(GDEItemKeys.Buff_B_Phoenix_4_T))
			{
				@char.BuffAdd(GDEItemKeys.Buff_B_Phoenix_4_T, BChar);
			}
		}
	}
}
