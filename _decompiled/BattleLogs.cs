using System;
using System.Collections.Generic;
using System.Linq;

public class BattleLogs
{
	private BattleSystem ins;

	private List<BattleLog> All_logs;

	private List<BattleLog> All_logs_UsedHand;

	public void Addlog(BattleLog log)
	{
		All_logs.Add(log);
	}

	public List<BattleLog> ReturnAllLogs()
	{
		return All_logs;
	}

	public void AddHandlog(BattleLog log)
	{
		All_logs_UsedHand.Add(log);
	}

	public List<BattleLog> ReturnAllHandLogs()
	{
		return All_logs_UsedHand;
	}

	public BattleLogs(BattleSystem ins)
	{
		this.ins = ins;
		All_logs = new List<BattleLog>();
		All_logs_UsedHand = new List<BattleLog>();
	}

	public Skill getLastSkill(bool isHandLogs, bool OnlyThisTurn, Predicate<BattleLog> filter1 = null, Predicate<Skill> filter2 = null)
	{
		Skill skill = new Skill();
		skill = null;
		List<BattleLog> list = new List<BattleLog>();
		if (!isHandLogs)
		{
			if (All_logs.Any())
			{
				list.AddRange(All_logs);
				list.Reverse();
			}
		}
		else if (All_logs_UsedHand.Any())
		{
			list.AddRange(All_logs_UsedHand);
			list.Reverse();
		}
		if (list.Any())
		{
			skill = (from j in list.Where(delegate(BattleLog j)
				{
					if (!OnlyThisTurn || j.Turn == ins.TurnNum)
					{
						Predicate<BattleLog> predicate = filter1;
						if (predicate == null || predicate(j))
						{
							Predicate<Skill> predicate2 = filter2;
							if (predicate2 == null || predicate2(j.UsedSkill))
							{
								return j.UsedSkill != null;
							}
						}
					}
					return false;
				})
				select j.UsedSkill).FirstOrDefault();
		}
		return skill;
	}

	public List<Skill> getLastSkillList(int splitNum, bool isLogHand, bool OnlyThisTurn, Predicate<BattleLog> filter1 = null, Predicate<Skill> filter2 = null)
	{
		List<Skill> result = new List<Skill>();
		List<BattleLog> list = new List<BattleLog>();
		if (!isLogHand)
		{
			if (All_logs.Any())
			{
				list.AddRange(All_logs);
				list.Reverse();
			}
		}
		else if (All_logs_UsedHand.Any())
		{
			list.AddRange(All_logs_UsedHand);
			list.Reverse();
		}
		if (list.Any())
		{
			result = (from j in list.Where(delegate(BattleLog j)
				{
					if (!OnlyThisTurn || j.Turn == ins.TurnNum)
					{
						Predicate<BattleLog> predicate = filter1;
						if (predicate == null || predicate(j))
						{
							Predicate<Skill> predicate2 = filter2;
							if (predicate2 == null || predicate2(j.UsedSkill))
							{
								return j.UsedSkill != null;
							}
						}
					}
					return false;
				})
				select j.UsedSkill).Take(splitNum).ToList();
		}
		return result;
	}

	public List<BattleLog> getLogs(Predicate<BattleLog> filter = null, int TurnNum = -1)
	{
		List<BattleLog> result = new List<BattleLog>();
		if (All_logs.Any() && (TurnNum == -1 || (TurnNum >= 0 && TurnNum <= ins.TurnNum)))
		{
			result = All_logs.Where((BattleLog i) => (TurnNum == -1 || i.Turn == TurnNum) && (filter?.Invoke(i) ?? true)).ToList();
		}
		return result;
	}

	public List<Skill> getSkills(Predicate<BattleLog> filter1 = null, Predicate<Skill> filter2 = null, int TurnNum = -1)
	{
		List<Skill> result = new List<Skill>();
		List<BattleLog> logs = getLogs(filter1, TurnNum);
		if (logs.Any())
		{
			result = (from i in logs
				where filter2?.Invoke(i.UsedSkill) ?? true
				select i.UsedSkill).ToList();
		}
		return result;
	}

	public List<BattleLog> getHandLogs(Predicate<BattleLog> filter = null, int TurnNum = -1)
	{
		List<BattleLog> result = new List<BattleLog>();
		if (All_logs_UsedHand.Any() && (TurnNum == -1 || (TurnNum >= 0 && TurnNum <= ins.TurnNum)))
		{
			result = All_logs_UsedHand.Where((BattleLog i) => (TurnNum == -1 || i.Turn == TurnNum) && (filter?.Invoke(i) ?? true)).ToList();
		}
		return result;
	}

	public List<Skill> getHandSkills(Predicate<BattleLog> filter1 = null, Predicate<Skill> filter2 = null, int TurnNum = -1)
	{
		List<Skill> result = new List<Skill>();
		List<BattleLog> handLogs = getHandLogs(filter1, TurnNum);
		if (handLogs.Any())
		{
			result = (from i in handLogs
				where filter2?.Invoke(i.UsedSkill) ?? true
				select i.UsedSkill).ToList();
		}
		return result;
	}
}
