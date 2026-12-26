using UnityEngine;

public class B_LucyStory_Witch_HeinBuff : Buff, IP_DeadResist
{
	public bool DeadResist()
	{
		GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
		gameObject.transform.position = BChar.GetPos();
		gameObject.GetComponent<EffectView>().HeldOut(ally: true);
		return true;
	}
}
