using System.Collections.Generic;
using System.Xml.Serialization;

public class CampSave : BaseEventClass
{
	public bool AddParty;

	public bool Healed;

	public bool CampEnd;

	public bool EnableCamp;

	public bool SweetPotato;

	public bool PartyAdded;

	public bool Identify;

	public bool Enforce;

	public bool BMist;

	public bool Hope_Charged;

	public bool Hope_Inited;

	public bool Hope_SkillChanged;

	public bool CrimsonOpen;

	public bool CasualPartyAdd;

	public bool FriendShip;

	public List<SimpleSkillSave> Hope_SkillKey = new List<SimpleSkillSave>();

	[XmlIgnore]
	public List<Skill> Hope_SkillList = new List<Skill>();

	public override void Save()
	{
		base.Save();
		Hope_SkillKey = new List<SimpleSkillSave>();
		foreach (Skill hope_Skill in Hope_SkillList)
		{
			SimpleSkillSave item = new SimpleSkillSave
			{
				Key = hope_Skill.MySkill.KeyID
			};
			for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
			{
				if (PlayData.TSavedata.Party[i] == hope_Skill.Master.Info)
				{
					item.PartyCharNum = i;
					Hope_SkillKey.Add(item);
					break;
				}
			}
		}
	}

	public override void Load()
	{
		base.Load();
		Hope_SkillList = new List<Skill>();
		foreach (SimpleSkillSave item in Hope_SkillKey)
		{
			Hope_SkillList.Add(Skill.TempSkill(item.Key, PlayData.TSavedata.Party[item.PartyCharNum].GetBattleChar, PlayData.TempBattleTeam));
		}
	}
}
