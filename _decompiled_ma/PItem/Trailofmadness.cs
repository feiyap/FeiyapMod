using GameDataEditor;

namespace PItem;

public class Trailofmadness : PassiveBase, IP_EnemyAwake
{
	public override void Init()
	{
		base.Init();
	}

	public void EnemyAwake(BattleChar Enemy)
	{
		if (!Enemy.BuffFind(GDEItemKeys.Buff_B_Trailofmadness_E))
		{
			Enemy.BuffAdd(GDEItemKeys.Buff_B_Trailofmadness_E, BattleSystem.instance.DummyChar);
		}
	}
}
