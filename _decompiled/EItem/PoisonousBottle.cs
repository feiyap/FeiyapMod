using GameDataEditor;

namespace EItem;

public class PoisonousBottle : EquipBase
{
	public int count;

	public override void Init()
	{
		PlusStat.HIT_DOT = 20f;
		base.Init();
	}

	public override void FixedUpdate()
	{
		count--;
		if (count > 0)
		{
			return;
		}
		count = 30;
		if (!(BChar != null) || BChar.MyTeam == null)
		{
			return;
		}
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (!(skill.Master == BChar))
			{
				continue;
			}
			bool flag = false;
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				foreach (BuffTag item in allExtended.TargetBuff)
				{
					if (item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
					{
						flag = true;
					}
				}
			}
			if (skill.MySkill.Effect_Target.Buffs != null)
			{
				foreach (GDEBuffData buff in skill.MySkill.Effect_Target.Buffs)
				{
					if (buff.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
					{
						flag = true;
					}
				}
			}
			if (skill.MySkill.Effect_Self.Buffs != null)
			{
				foreach (GDEBuffData buff2 in skill.MySkill.Effect_Self.Buffs)
				{
					if (buff2.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
					{
						flag = true;
					}
				}
			}
			if (flag && skill.ExtendedFind("Extended_ReversedVictim") == null)
			{
				skill.ExtendedAdd(new Extended_ReversedVictim());
			}
		}
	}
}
