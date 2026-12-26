using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

namespace EItem;

public class TheEquability : EquipBase, IP_TargetedAlly
{
	public override void Init()
	{
		PlusStat.def = 15f;
		PlusStat.hit = 3f;
		base.Init();
	}

	public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
	{
		bool flag = false;
		for (int i = 0; i < SaveTargets.Count; i++)
		{
			if (SaveTargets[i] == BChar)
			{
				flag = true;
				break;
			}
		}
		if (!flag && BChar.Info.KeyData != GDEItemKeys.Character_Phoenix)
		{
			List<Skill> list = new List<Skill>();
			foreach (BattleChar SaveTarget in SaveTargets)
			{
				if (SaveTarget.HP <= 0)
				{
					list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Bodyguard, BChar, BChar.MyTeam));
					Extended_BodyGuard obj = list[list.Count - 1].ExtendedFind("Extended_BodyGuard") as Extended_BodyGuard;
					obj.Target = SaveTarget;
					obj.SaveTargets = SaveTargets;
				}
			}
			if (list.Count != 0)
			{
				list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Bodyguard_1, BChar, BChar.MyTeam));
				BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.UI_Battle_Item.BodyGuardNeck_0, back: false, ManaView: false));
			}
		}
		yield return null;
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.ExtendedFind("Extended_BodyGuard") == null)
		{
			return;
		}
		Extended_BodyGuard extended_BodyGuard = Mybutton.Myskill.ExtendedFind("Extended_BodyGuard") as Extended_BodyGuard;
		for (int i = 0; i < extended_BodyGuard.SaveTargets.Count; i++)
		{
			if (extended_BodyGuard.SaveTargets[i] == extended_BodyGuard.Target)
			{
				extended_BodyGuard.SaveTargets[i] = BChar;
				break;
			}
		}
	}
}
