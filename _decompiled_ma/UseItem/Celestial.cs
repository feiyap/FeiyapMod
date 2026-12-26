using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class Celestial : UseitemBase
{
	public override bool Use()
	{
		List<Skill_Extended> list = new List<Skill_Extended>();
		List<Skill_Extended> list2 = new List<Skill_Extended>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.SkillExtended, out dataKeys);
		foreach (string item in dataKeys)
		{
			GDESkillExtendedData Temp = new GDESkillExtendedData(item);
			if (Temp.Drop && !Temp.Debuff && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == Temp.NeedCharacter) != null)
			{
				list.Add(Skill_Extended.DataToExtended(Temp));
			}
		}
		foreach (BattleAlly battleally in PlayData.Battleallys)
		{
			List<Skill_Extended> list3 = new List<Skill_Extended>();
			foreach (Skill_Extended item2 in list)
			{
				if (!(item2.Data.NeedCharacter == battleally.Info.KeyData))
				{
					continue;
				}
				foreach (BattleAlly battleally2 in PlayData.Battleallys)
				{
					bool flag = false;
					foreach (Skill skill in battleally2.Skills)
					{
						if (item2.CanEnforce(skill))
						{
							list3.Add(item2);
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
				list2.Add(list3.Random(RandomClassKey.Celestial));
			}
		}
		if (list2.Count >= 1)
		{
			UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(list2);
			MasterAudio.PlaySound("Crystal");
			PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Consume_Celestial);
			return true;
		}
		EffectView.SimpleTextout(FieldSystem.instance.TopWindow.transform, ScriptLocalization.System_Item.CelestialCant);
		return false;
	}
}
