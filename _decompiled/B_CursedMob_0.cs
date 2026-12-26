using GameDataEditor;

public class B_CursedMob_0 : B_CursedMob
{
	public override void Init()
	{
		BChar.Info.PlusActCount.Add(1);
		base.Init();
		BChar.Info.Name = "<color=red>" + new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_CursedMob_0).Name + " " + BChar.Info.Name + "</color>";
	}

	public override void Uncurse()
	{
		base.Uncurse();
		if (BChar.Info.PlusActCount.Count >= 1)
		{
			BChar.Info.PlusActCount.RemoveAt(BChar.Info.PlusActCount.Count - 1);
		}
		for (int num = BattleSystem.instance.EnemyCastSkills.Count - 1; num >= 0; num--)
		{
			if (BattleSystem.instance.EnemyCastSkills[num].Usestate == BChar)
			{
				BattleSystem.instance.EnemyCastSkills.RemoveAt(num);
				break;
			}
		}
	}
}
