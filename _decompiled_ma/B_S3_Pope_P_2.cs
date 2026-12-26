using System.Collections.Generic;
using GameDataEditor;

public class B_S3_Pope_P_2 : Buff, IP_Hit, IP_PlayerTurn, IP_Kill, IP_SkillUse_Target, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
		PlusStat.dod = -300f;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (!SP.SkillData.IsDamage || !SP.SkillData.Master.Info.Ally)
		{
			return;
		}
		SelfStackDestroy();
		for (int i = 0; i < BattleSystem.instance.CastSkills.Count; i++)
		{
			if (BattleSystem.instance.CastSkills[i].skill.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0_2") != null)
			{
				BattleSystem.instance.ActWindow.CastingWaste(BattleSystem.instance.CastSkills[i]);
				BattleSystem.instance.CastSkills.RemoveAt(i);
			}
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void Turn()
	{
		Attack(BChar);
	}

	public static void Attack(BattleChar BChar)
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill skill2 in BChar.Skills)
		{
			if (skill2.Master == BChar && skill2.IsDamage)
			{
				list.Add(skill2);
			}
		}
		if (list.Count != 0)
		{
			List<GDESkillData> list2 = new List<GDESkillData>();
			foreach (GDESkillData item2 in PlayData.ALLSKILLLIST)
			{
				if (item2.User == BChar.Info.KeyData && !item2.Disposable && item2.Effect_Target.DMG_Per >= 1 && item2.UseAp >= 1)
				{
					list2.Add(item2);
				}
			}
			if (list2.Count > 0)
			{
				Skill item = Skill.TempSkill(list2.Random(BChar.GetRandomClass().Main).Key, BChar, BChar.MyTeam);
				list.Add(item);
			}
			else
			{
				list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_0, BChar, BChar.MyTeam));
			}
		}
		else
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_0, BChar, BChar.MyTeam));
		}
		Skill skill = list.Random(BChar.GetRandomClass().Main);
		skill = skill.CloneSkill(Perfect: true, BChar);
		skill._Counting = skill.AP + 1;
		skill.ExtendedAdd(new Skill_Extended_B_S3_Boss_Pope_P_0_2());
		BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: true, Quick: false));
	}

	public void KillEffect(SkillParticle SP)
	{
		if (BChar.Info.GetData.Text_PharosLeader.Count != 0 && SP.TargetChar.Count != 0 && SP.TargetChar[0].Info.Ally)
		{
			string text = BChar.Info.GetData.Text_PharosLeader[2];
			if (CharacterSkinData.SkinCheck(BChar.Info.GetData) && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader != null && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader.Count > 2)
			{
				text = CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader[2];
			}
			BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BChar, text, Event: true));
		}
	}

	public override void SelfdestroyPlus()
	{
		base.SelfdestroyPlus();
		if (BattleSystem.instance.BattleEndBool || BChar.Info.GetData.Text_PharosLeader.Count == 0)
		{
			return;
		}
		string text = BChar.Info.GetData.Text_PharosLeader[1];
		if (CharacterSkinData.SkinCheck(BChar.Info.GetData) && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader != null && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader.Count > 1)
		{
			text = CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader[1];
		}
		BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BChar, text, Event: true));
		for (int i = 0; i < BattleSystem.instance.CastSkills.Count; i++)
		{
			if (BattleSystem.instance.CastSkills[i].skill.ExtendedFind("Skill_Extended_B_S3_Boss_Pope_P_0_2") != null)
			{
				BattleSystem.instance.ActWindow.CastingWaste(BattleSystem.instance.CastSkills[i]);
				BattleSystem.instance.CastSkills.RemoveAt(i);
			}
		}
	}

	public override void BuffOneAwake()
	{
		if (BChar.Info.GetData.Text_PharosLeader.Count != 0)
		{
			string text = BChar.Info.GetData.Text_PharosLeader[0];
			if (CharacterSkinData.SkinCheck(BChar.Info.GetData) && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader != null && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader.Count > 0)
			{
				text = CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader[0];
			}
			BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BChar, text, Event: true));
		}
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (BChar.Info.GetData.Text_PharosLeader.Count != 0 && hit.Info.Ally && SP.SkillData.IsDamage && hit.HP <= 0)
		{
			string text = BChar.Info.GetData.Text_PharosLeader[2];
			if (CharacterSkinData.SkinCheck(BChar.Info.GetData) && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader != null && CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader.Count > 2)
			{
				text = CharacterSkinData.GetSkinData(BChar.Info.GetData).Text_PharosLeader[2];
			}
			BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BChar, text, Event: true));
		}
	}

	public void TurnEnd()
	{
		SelfStackDestroy();
	}
}
