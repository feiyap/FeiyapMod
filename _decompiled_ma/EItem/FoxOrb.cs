using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace EItem;

public class FoxOrb : EquipBase, IP_Kill
{
	public override void Init()
	{
		PlusPerStat.MaxHP = -20;
		PlusStat.cri = -10f;
		OnePassive = true;
		PlusPerStat.Damage = PlayData.TSavedata.Item_FoxOrb;
	}

	public override void FixedUpdate()
	{
		PlusPerStat.Damage = PlayData.TSavedata.Item_FoxOrb;
	}

	public void KillEffect(SkillParticle SP)
	{
		if (!(SP.UseStatus == BChar) || !Misc.IsFemale(BChar.Info.KeyData))
		{
			return;
		}
		PlayData.TSavedata.Item_FoxOrb++;
		if (PlayData.TSavedata.Item_FoxOrb >= 15)
		{
			GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
			if (BChar.Info.Ally)
			{
				gameObject.transform.position = BChar.GetPos();
			}
			else
			{
				gameObject.transform.position = BChar.GetTopPos();
			}
			gameObject.GetComponent<EffectView>().TextOut(BChar.Info.Ally, ScriptLocalization.UI_Battle_Item.FoxOrb_0);
			for (int i = 0; i < MyChar.Equip.Count; i++)
			{
				if (MyChar.Equip[i] == MyItem)
				{
					MyChar.Equip[i] = ItemBase.GetItem(GDEItemKeys.Item_Equip_FoxOrb_0);
				}
			}
		}
		else
		{
			GameObject gameObject2 = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
			if (BChar.Info.Ally)
			{
				gameObject2.transform.position = BChar.GetPos();
			}
			else
			{
				gameObject2.transform.position = BChar.GetTopPos();
			}
			gameObject2.GetComponent<EffectView>().TextOut(BChar.Info.Ally, string.Format(ScriptLocalization.UI_Battle_Item.FoxOrb_1, PlayData.TSavedata.Item_FoxOrb, 15));
		}
	}
}
