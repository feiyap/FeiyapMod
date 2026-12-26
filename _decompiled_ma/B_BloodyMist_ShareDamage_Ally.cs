using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class B_BloodyMist_ShareDamage_Ally : B_ProgramMaster_LucyMain_Ally
{
	public override IEnumerator ShareDamage(int dmg, List<BattleChar> AllyList)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		AddressableLoadManager.Instantiate("Assets/GDEDatas/Particle/ShareDamage.prefab", AddressableLoadManager.ManageType.Character).transform.position = BChar.GetPos();
		int num = (dmg + 15) / AllyList.Count;
		if (num == 0)
		{
			num = 1;
		}
		foreach (BattleChar Ally in AllyList)
		{
			GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
			gameObject.transform.position = Ally.GetPos();
			gameObject.GetComponent<EffectView>().TextOut(Ally.Info.Ally, ScriptLocalization.UI.PainShare);
			Ally.Damage(BattleSystem.instance.DummyChar, num, Cri: false, Pain: true);
		}
	}
}
