using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class Ilya_PassiveConsume : UseitemBase
{
	public override bool CantTarget(Character CharInfo)
	{
		if (CharInfo.KeyData == GDEItemKeys.Character_Ilya)
		{
			return true;
		}
		if (PlayData.TSavedata.IlyaPassive.Find((string a) => a == CharInfo.KeyData) != null)
		{
			return true;
		}
		return base.CantTarget(CharInfo);
	}

	public override bool Use(Character CharInfo)
	{
		List<Skill_Extended> list = new List<Skill_Extended>();
		List<Skill_Extended> list2 = new List<Skill_Extended>();
		new List<string>();
		list.Add(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SkillEn_IlyaPassive));
		list.Add(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SkillEn_IlyaPassive2));
		List<Skill_Extended> list3 = new List<Skill_Extended>();
		foreach (Skill_Extended item in list)
		{
			foreach (BattleAlly battleally in PlayData.Battleallys)
			{
				if (battleally.Info != CharInfo)
				{
					continue;
				}
				bool flag = false;
				foreach (Skill skill in battleally.Skills)
				{
					if (item.CanEnforce(skill))
					{
						list3.Add(item);
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		if (list3.Count != 0)
		{
			list2.Add(list3.Random());
		}
		if (list2.Count >= 1)
		{
			UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(list, CharInfo);
			MasterAudio.PlaySound("Potion");
			CharInfo.OriginStat.dod += 2f;
			PlayData.TSavedata.IlyaPassive.Add(CharInfo.KeyData);
			return true;
		}
		EffectView.SimpleTextout(FieldSystem.instance.TopWindow.transform, ScriptLocalization.System_Item.CelestialCant);
		return false;
	}
}
