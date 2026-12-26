using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class Extended_SilverStein_P_1 : Skill_Extended, IP_ParticleOut_After
{
	public int Num;

	public BattleChar Target;

	public bool Cri;

	public bool AllEnemy;

	public int MoreShot;

	public int MainNum;

	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		if (Num == -1 || Num < 1)
		{
			yield break;
		}
		Skill Tempskill = Skill.TempSkill(GDEItemKeys.Skill_S_SilverStein_P_0, BChar, BChar.MyTeam);
		Tempskill.PlusHit = true;
		Tempskill.FreeUse = true;
		if (AllEnemy)
		{
			Tempskill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_enemy);
			Tempskill.MySkill.Effect_Target.DMG_Per = 25;
			AllEnemy = true;
		}
		Extended_SilverStein_P_1 TempEx = new Extended_SilverStein_P_1
		{
			Num = Num - 1,
			Target = Target,
			Cri = Cri,
			AllEnemy = AllEnemy,
			MoreShot = MoreShot
		};
		Tempskill.ExtendedAdd(TempEx);
		yield return new WaitForSeconds(0.02f);
		if (Cri)
		{
			Tempskill.MySkill.Effect_Target.CRI = 100;
			Cri = true;
		}
		if (Target == null || Target.IsDead)
		{
			BattleChar randomUse = BattleSystem.instance.GetRandomUse(BChar, Tempskill);
			BChar.ParticleOut(Tempskill, randomUse);
		}
		else
		{
			BChar.ParticleOut(Tempskill, Target);
		}
		AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_SilverStein_BulletEffect).Gameobject_Path, AddressableLoadManager.ManageType.Character, BChar.GetPos(), Quaternion.identity);
		if (TempEx.Num != 0)
		{
			yield break;
		}
		int num = 2 + MoreShot;
		for (int i = 0; i < num; i++)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_SilverStein_P_0, BChar, hide: false, 0, debuffnonuser: false, -1, StringHide: true);
		}
		if (BChar.BuffFind(GDEItemKeys.Buff_B_SilverStein_P_0) && BChar.BuffReturn(GDEItemKeys.Buff_B_SilverStein_P_0).StackNum >= 6)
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
			gameObject.GetComponent<EffectView>().TextOut(BChar.Info.Ally, ScriptLocalization.CharText_SilverStein.Reload);
			MasterAudio.PlaySound("SilverStein_Ping");
			AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_SilverStein_ClipEffect).Gameobject_Path, AddressableLoadManager.ManageType.Character, BChar.GetPos(), Quaternion.identity);
			BChar.BuffReturn(GDEItemKeys.Buff_B_SilverStein_P_0).SelfDestroy();
			BattleSystem.instance.AllyTeam.CharacterDraw(BChar);
		}
	}
}
