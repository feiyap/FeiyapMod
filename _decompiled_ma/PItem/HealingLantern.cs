using GameDataEditor;

namespace PItem;

public class HealingLantern : PassiveItemBase, IP_SomeOneDead
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		if (DeadChar.Info.Ally)
		{
			return;
		}
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_Neardeath))
			{
				flag = true;
				ally.Heal(BattleSystem.instance.DummyChar, 1 - ally.HP, Cri: false);
			}
		}
		if (flag)
		{
			ShinyEffect();
		}
	}
}
