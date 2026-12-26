using System.Collections.Generic;
using GameDataEditor;

public class B_S3_Boss_Pope_P_0 : Buff, IP_PlayerTurn, IP_TurnEnd, IP_BattleStart_Ones
{
	public bool Flag;

	public void BattleStart(BattleSystem Ins)
	{
		if (BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Trisha) == null)
		{
			BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_PharosLeader_0).Name));
			BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_PharosLeader_1).Name));
			return;
		}
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_PharosLeader_Trisha_0).Name));
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_PharosLeader_Trisha_1).Name));
		BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Trisha), new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_PharosLeader_Trisha_2).Name));
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_PharosLeader_Trisha_3).Name));
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Flag)
		{
			foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
			{
				if (!skill.IsHeal && skill.IsDamage && skill.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0") == null)
				{
					skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Pope_Ex_0));
					(skill.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0") as Skill_Extended_B_S3_Boss_Pope_P_0).MainBuff = this;
				}
			}
			return;
		}
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill2.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0") != null)
			{
				skill2.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0").SelfDestroy();
			}
		}
	}

	public void Turn()
	{
		Flag = true;
	}

	public void TurnEnd()
	{
		if (!Flag)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0") != null)
			{
				list.Add(skill);
			}
		}
		BattleSystem.DelayInput(BattleSystem.instance.ForceAction(list.Random(BChar.GetRandomClass().Main), BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main), UseButton: true, Debuff: true, Quick: false));
	}
}
