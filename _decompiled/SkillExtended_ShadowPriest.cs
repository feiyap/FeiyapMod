using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_ShadowPriest : Skill_Extended
{
	private Item_Active _MainThurible;

	public Item_Active MainThurible
	{
		get
		{
			if (_MainThurible == null && PartyInventory.InvenM.ReturnItem(GDEItemKeys.Item_Active_ShadowPriest_Thurible) != null)
			{
				_MainThurible = PartyInventory.InvenM.ReturnItem(GDEItemKeys.Item_Active_ShadowPriest_Thurible) as Item_Active;
			}
			return _MainThurible;
		}
	}

	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(SP.TargetChar[0].MyTeam.AliveChars);
		list.Remove(SP.TargetChar[0]);
		BattleChar battleChar = list.Random(BChar.GetRandomClass().Main);
		if (battleChar.NullCheck())
		{
			return;
		}
		for (int i = 0; i < SP.SkillData.MySkill.Effect_Target.Buffs.Count; i++)
		{
			if (SP.SkillData.MySkill.Effect_Target.Buffs[i].Key == GDEItemKeys.Buff_B_ShadowPriest_1_T)
			{
				battleChar.BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_1_T, BChar);
			}
		}
		for (int j = 0; j < TargetBuff.Count; j++)
		{
			if (TargetBuff[j].BuffData.Key == GDEItemKeys.Buff_B_ShadowPriest_1_T)
			{
				battleChar.BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_1_T, BChar);
			}
		}
	}
}
