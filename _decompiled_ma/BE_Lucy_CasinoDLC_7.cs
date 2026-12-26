using System.Collections.Generic;
using GameDataEditor;

public class BE_Lucy_CasinoDLC_7 : PassiveBase, IP_BattleEnd, IP_TurnEnd
{
	private Dictionary<int, int> pairs = new Dictionary<int, int>();

	private bool flag;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void RecordStart(int GoldNum, CharInfoSkillData skillData, int TurnNum)
	{
		int turnNum = BattleSystem.instance.TurnNum;
		if (pairs.ContainsKey(turnNum))
		{
			pairs[turnNum] += GoldNum;
		}
		else
		{
			pairs.Add(turnNum, GoldNum);
		}
	}

	public void BattleEnd()
	{
		EndCheck();
	}

	public void TurnEnd()
	{
		EndCheck();
	}

	private void EndCheck()
	{
		if (flag)
		{
			return;
		}
		flag = true;
		int turnNum = BattleSystem.instance.TurnNum;
		if (pairs.ContainsKey(turnNum))
		{
			if (BattleSystem.instance.EnemyList.Count == 0)
			{
				int stack = pairs[turnNum] * 2;
				InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, stack));
				CV_Lucy_CasinoDLC_7 cV_Lucy_CasinoDLC_ = PlayData.TSavedata.GetCustomValue<CV_Lucy_CasinoDLC_7>();
				if (cV_Lucy_CasinoDLC_ == null)
				{
					cV_Lucy_CasinoDLC_ = new CV_Lucy_CasinoDLC_7();
					PlayData.TSavedata.AddCustomValue(cV_Lucy_CasinoDLC_);
				}
				cV_Lucy_CasinoDLC_.Num++;
				for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
				{
					if (PlayData.TSavedata.LucySkills[i] == "S_Lucy_CasinoDLC_7")
					{
						PlayData.TSavedata.LucySkills.RemoveAt(i);
						break;
					}
				}
				cV_Lucy_CasinoDLC_.Num = 0;
			}
			pairs.Remove(turnNum);
		}
		flag = false;
	}
}
