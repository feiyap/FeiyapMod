using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_TW_Red_0 : Skill_Extended
{
	private BattleChar SaveTarget;

	private bool flag;

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		if (MySkill.ExtendedFind<S_TW_Red_0_Plus>() == null)
		{
			base.SkillUseSingleAfter(SkillD, Targets);
			SaveTarget = Targets[0];
			flag = true;
			BattleSystem.DelayInput(Delay());
		}
	}

	private void Del(SkillButton Myskill)
	{
		flag = true;
	}

	public IEnumerator Delay()
	{
		yield return new WaitForFixedUpdate();
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < 3 && list.Count > i; i++)
		{
			list2.Add(list[i]);
		}
		if (list2.Count != 0)
		{
			flag = false;
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.Next1SKillView));
			BattleSystem.DelayInputAfter(Del(list2));
		}
	}

	public IEnumerator Del(List<Skill> list)
	{
		yield return new WaitUntil(() => flag);
		yield return new WaitForFixedUpdate();
		if (list != null && list.Any())
		{
			Skill skill = list.Aggregate((Skill highest, Skill next) => (next.AP <= highest.AP) ? highest : next);
			int num = 0;
			if (skill != null)
			{
				num = skill.AP;
			}
			if (CharacterSkinData.SkinCheck(GDEItemKeys.Character_TW_Red, checkOriginSkin: true) && MySkill.Master.Info.KeyData == GDEItemKeys.Character_TW_Red && num >= 1)
			{
				AddressableLoadManager.Instantiate(MySkill.MySkill.SubParticle_Path[0], AddressableLoadManager.ManageType.Character).transform.position = new Vector3(0f, 4f, 13f);
			}
			for (int num2 = 0; num2 < num; num2++)
			{
				BattleSystem.DelayDialogueInput(Ienum(num));
			}
		}
	}

	public IEnumerator Ienum(int Num)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_TW_Red_0, BChar, BChar.MyTeam);
		skill.ExtendedAdd_Battle(new S_TW_Red_0_Plus());
		if (SaveTarget.IsDead)
		{
			BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
		}
		else
		{
			BChar.ParticleOut(MySkill, skill, SaveTarget);
		}
		yield return new WaitForSecondsRealtime(0.2f);
	}
}
