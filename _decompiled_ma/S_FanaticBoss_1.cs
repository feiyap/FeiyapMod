using System.Linq;
using GameDataEditor;

public class S_FanaticBoss_1 : Skill_Extended, IP_DamageChange
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (!Target.NullCheck() && Target.Info.Ally && Target.Info.Equip.Any((ItemBase i) => i != null && i.itemkey == GDEItemKeys.Item_Equip_Torch_FanaticBoss))
		{
			return Damage / 2;
		}
		return Damage;
	}
}
