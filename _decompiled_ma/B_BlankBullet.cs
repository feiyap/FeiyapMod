using GameDataEditor;

public class B_BlankBullet : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.StackNum >= 8)
		{
			BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 150);
			SelfDestroy();
		}
	}
}
