using DarkTonic.MasterAudio;
using GameDataEditor;

public class P_SilverStein : Passive_Char, IP_SkillUse_Target, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
	}

	public static void SkillCheck(string Key, ref Extended_SilverStein_P_1 tempex)
	{
		if (Key == GDEItemKeys.Skill_S_SilverStein_0)
		{
			tempex.Cri = true;
		}
		else if (Key == GDEItemKeys.Skill_S_SilverStein_1)
		{
			tempex.AllEnemy = true;
		}
		else if (Key == GDEItemKeys.Skill_S_SilverStein_3)
		{
			tempex.MoreShot++;
		}
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (DMG < 1 || SP.UseStatus.Info.Ally == hit.Info.Ally || SP.SkillData.PlusHit || SP.SkillData.BasicSkill || SP.SkillData.ExtendedFind("Extended_SilverStein_Ex_0") != null || SP.SkillData.FreeUse || SP.ALLTARGET.Count != 1)
		{
			return;
		}
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != hit && enemy.BuffFind(GDEItemKeys.Buff_B_SilverStein_P_1))
			{
				enemy.BuffReturn(GDEItemKeys.Buff_B_SilverStein_P_1).SelfDestroy();
			}
		}
		if (hit.BuffFind(GDEItemKeys.Buff_B_SilverStein_P_1, destroyOn: true))
		{
			B_SilverStein_P_1 b_SilverStein_P_ = hit.BuffReturn(GDEItemKeys.Buff_B_SilverStein_P_1, destroyOn: true) as B_SilverStein_P_1;
			b_SilverStein_P_.Shot = true;
			Extended_SilverStein_P_1 tempex = new Extended_SilverStein_P_1();
			tempex.MySkill = new Skill();
			tempex.MySkill.Master = BChar;
			SkillCheck(SP.SkillKey, ref tempex);
			if (b_SilverStein_P_.MainSkill != null)
			{
				SkillCheck(b_SilverStein_P_.MainSkill.MySkill.KeyID, ref tempex);
			}
			tempex.Num = 2 + tempex.MoreShot;
			tempex.Target = hit;
			MasterAudio.PlaySound("Rifle_Close");
			if (BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_B_SilverStein_11_T)) == null)
			{
				b_SilverStein_P_.SelfDestroy();
			}
			BattleSystem.DelayInputAfter(tempex.ParticleOut_After(null, null));
		}
		else
		{
			B_SilverStein_P_1 b_SilverStein_P_2 = hit.BuffAdd(GDEItemKeys.Buff_B_SilverStein_P_1, BChar) as B_SilverStein_P_1;
			if (SP.SkillKey == GDEItemKeys.Skill_S_SilverStein_0 || SP.SkillKey == GDEItemKeys.Skill_S_SilverStein_1 || SP.SkillKey == GDEItemKeys.Skill_S_SilverStein_3)
			{
				b_SilverStein_P_2.MainSkill = SP.SkillData;
			}
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_SilverStein_P_2, BChar);
	}
}
