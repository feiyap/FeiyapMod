using System.Collections.Generic;
using GameDataEditor;

public class S_KitchenMaid_1 : Skill_Extended, IP_TargetAI
{
	public B_KitchenMaid_P MainBuff;

	public bool MainBuffCheck()
	{
		if (MainBuff == null)
		{
			MainBuff = BChar.BuffReturn(GDEItemKeys.Buff_B_KitchenMaid_P) as B_KitchenMaid_P;
		}
		if (MainBuff == null)
		{
			return false;
		}
		return true;
	}

	public override void Init()
	{
		base.Init();
		MainBuffCheck();
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		if (SaveManager.Difficalty != 2)
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].Master == hit)
			{
				BattleSystem.instance.AllyTeam.Skills[i].Delete();
				i--;
			}
		}
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		if (MainBuffCheck() && MainBuff.TagetChar != null)
		{
			list.Add(MainBuff.TagetChar);
		}
		return list;
	}

	public void TargetAIPreview(BattleEnemy MyBchar)
	{
		if (MainBuffCheck() && MainBuff.TagetChar != null)
		{
			TargetSelects.OneTarget(MainBuff.TagetChar);
		}
	}
}
