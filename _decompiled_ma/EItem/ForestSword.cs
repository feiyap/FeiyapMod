using System.Collections;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace EItem;

public class ForestSword : EquipBase, IP_DamageTake, IP_CampFire
{
	public bool Effect;

	public override void Init()
	{
		base.Init();
		PlusStat.cri = 15f;
		PlusPerStat.Damage = 10;
		PlusStat.dod = -3f;
	}

	public void Camp()
	{
		Effect = false;
	}

	public override string DescExtended(string desc)
	{
		if (Effect)
		{
			return base.DescExtended(desc).Replace("&a", ScriptLocalization.UI_Battle_Item_ForestSword.Disable);
		}
		return base.DescExtended(desc).Replace("&a", ScriptLocalization.UI_Battle_Item_ForestSword.Enable);
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (!Effect && BChar.Info.Hp <= 0)
		{
			resist = true;
			BattleSystem.DelayInput(Effects());
		}
	}

	public IEnumerator Effects()
	{
		if (!Effect && BattleSystem.instance.EnemyList.Count != 0)
		{
			Effect = true;
			yield return new WaitForSecondsRealtime(1f);
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ForestSword, BChar, BChar.MyTeam);
			skill.FreeUse = true;
			yield return BattleSystem.instance.ForceAction(skill, BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: false, Quick: true);
		}
	}
}
