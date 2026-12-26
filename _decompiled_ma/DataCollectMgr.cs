using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class DataCollectMgr : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public static void GameEnd(bool Win)
	{
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			return;
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		string value = "NULL";
		if (!Win)
		{
			value = PlayData.BattleQueue;
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			list.Add(item.KeyData);
		}
		foreach (Character item2 in PlayData.TSavedata.Party)
		{
			foreach (CharInfoSkillData skillData in item2.SkillDatas)
			{
				list2.Add(skillData.SkillInfo.KeyID);
			}
			foreach (ItemBase item3 in item2.Equip)
			{
				if (item3 != null)
				{
					list3.Add(item3.itemkey);
				}
			}
		}
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			list2.Add(lucySkill);
		}
		foreach (ItemBase item4 in PlayData.TSavedata.Passive_Itembase)
		{
			if (item4 != null)
			{
				list4.Add(item4.itemkey);
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Win", Win);
		dictionary.Add("PartyMember", string.Join(",", list.ToArray()));
		dictionary.Add("Skills", string.Join(",", list2.ToArray()));
		dictionary.Add("Equips", string.Join(",", list3.ToArray()));
		dictionary.Add("LoseBattle", value);
		dictionary.Add("Relics", string.Join(",", list4.ToArray()));
		dictionary.Add("StageNum,Try,Difficulty,ManaUp,DrawUp,Version", PlayData.TSavedata.StageNum + "," + SaveManager.NowData.TryNum + "," + SaveManager.NowData.GameOptions.Difficulty + "," + PlayData.TSavedata.SoulUpgrade.AP + "," + PlayData.TSavedata.SoulUpgrade.SkillDraw + "," + Application.version);
		Dictionary<string, object> eventData = dictionary;
		Debug.Log(Analytics.CustomEvent("GameEnd", eventData).ToString());
	}
}
