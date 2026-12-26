using System.Collections.Generic;

public class Data_Buff
{
	public string Key;

	public List<Data_Buff_StackInfo> Stack;

	public int BarrierHP;

	public static Data_Buff Save(Buff MainBuff)
	{
		Data_Buff data_Buff = new Data_Buff();
		data_Buff.Key = MainBuff.BuffData.Key;
		data_Buff.BarrierHP = MainBuff.BarrierHP;
		data_Buff.Stack = new List<Data_Buff_StackInfo>();
		for (int i = 0; i < MainBuff.StackInfo.Count; i++)
		{
			Data_Buff_StackInfo item = new Data_Buff_StackInfo
			{
				RemainTime = MainBuff.StackInfo[i].RemainTime,
				UserCharKey = MainBuff.StackInfo[i].UseState.Info.KeyData
			};
			if (!MainBuff.StackInfo[i].UseState.Info.Ally)
			{
				item.Enemy = true;
			}
			if (MainBuff.StackInfo[i].UseState.IsLucy)
			{
				item.Lucy = true;
			}
			data_Buff.Stack.Add(item);
		}
		return data_Buff;
	}

	public void Load(BattleChar Target)
	{
		Buff buff = new Buff();
		foreach (Data_Buff_StackInfo item in Stack)
		{
			if (item.Lucy)
			{
				buff = Target.BuffAdd(Key, PlayData.TSavedata.LucyInfo.GetBattleChar, hide: false, 999, debuffnonuser: false, item.RemainTime);
				continue;
			}
			if (item.Enemy || string.IsNullOrEmpty(item.UserCharKey))
			{
				buff = Target.BuffAdd(Key, PlayData.BattleDummy, hide: false, 999, debuffnonuser: false, item.RemainTime);
				continue;
			}
			foreach (Character item2 in PlayData.TSavedata.Party)
			{
				if (item2.KeyData == item.UserCharKey)
				{
					buff = Target.BuffAdd(Key, item2.GetBattleChar, hide: false, 999, debuffnonuser: false, item.RemainTime);
				}
			}
		}
		if (buff != null)
		{
			buff.BarrierHP = BarrierHP;
		}
	}
}
