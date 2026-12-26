using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_ShadowPriest_10_LucyDraw : SkillExtended_ShadowPriest
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (base.MainThurible != null)
		{
			bool flag = false;
			if (base.MainThurible != null && base.MainThurible.ChargeNow == base.MainThurible.ChargeMax)
			{
				flag = true;
			}
			if (flag)
			{
				BattleSystem.instance.AllyTeam.Draw(3);
				return;
			}
			for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
			{
				if (BattleSystem.instance.AllyList[i].Info.KeyData == GDEItemKeys.Character_ShadowPriest)
				{
					GameObject gameObject = Misc.UIInst(BattleSystem.instance.AllyList[i].BattleInfo.EffectViewOb);
					if (BattleSystem.instance.AllyList[i].Info.Ally)
					{
						gameObject.transform.position = BattleSystem.instance.AllyList[i].GetPos();
					}
					else
					{
						gameObject.transform.position = BattleSystem.instance.AllyList[i].GetTopPos();
					}
					gameObject.GetComponent<EffectView>().TextOut(BattleSystem.instance.AllyList[i].Info.Ally, ScriptLocalization.CharText_ShadowPriest.Charge);
					break;
				}
			}
			base.MainThurible.ChargeNow++;
			BattleSystem.instance.AllyTeam.Draw(2);
		}
		else
		{
			BattleSystem.instance.AllyTeam.Draw(2);
		}
	}
}
