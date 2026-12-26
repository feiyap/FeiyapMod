using GameDataEditor;

namespace PItem;

public class RubiksCube : PassiveItemBase, IP_DamageChange_sumoperation
{
	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (Target.NullCheck() || Target.Info == null || Target.Info.Ally)
		{
			return;
		}
		bool flag = false;
		foreach (Skill_Extended allExtended in SkillD.AllExtendeds)
		{
			foreach (BuffTag item in allExtended.TargetBuff)
			{
				if (!(item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff))
				{
					continue;
				}
				flag = true;
				goto IL_016d;
			}
		}
		if (SkillD.MySkill.Effect_Target.Buffs != null)
		{
			foreach (GDEBuffData buff in SkillD.MySkill.Effect_Target.Buffs)
			{
				if (!(buff.BuffTag.Key == GDEItemKeys.BuffTag_Debuff))
				{
					continue;
				}
				flag = true;
				goto IL_016d;
			}
		}
		if (SkillD.MySkill.Effect_Self.Buffs != null)
		{
			foreach (GDEBuffData buff2 in SkillD.MySkill.Effect_Self.Buffs)
			{
				if (buff2.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
				{
					flag = true;
					break;
				}
			}
		}
		goto IL_016d;
		IL_016d:
		if (flag)
		{
			PlusDamage = BattleChar.CalculationResult(Damage, 15, 0);
		}
	}
}
