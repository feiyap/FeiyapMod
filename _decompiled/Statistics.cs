using System;
using System.Collections.Generic;

[Serializable]
public class Statistics
{
	public List<Statistics_Character> Characters = new List<Statistics_Character>();

	public List<BossKill> BossKills = new List<BossKill>();

	public int HopeClear;

	public int NomalClear;

	public int ExpertClear;

	public int Gameoverorrestart;

	public int BestBloodmistinNomal;

	public int BestBloodmistinExpert;

	public bool NormalEndingClear;

	public bool TrueEndingClear;

	public void BossKIllAdd(string Key)
	{
		for (int i = 0; i < BossKills.Count; i++)
		{
			if (BossKills[i].BossKey == Key)
			{
				BossKills[i].KillNum++;
				return;
			}
		}
		BossKill bossKill = new BossKill();
		bossKill.BossKey = Key;
		bossKill.KillNum = 1;
		BossKills.Add(bossKill);
	}

	public Statistics_Character GetCharData(string Key)
	{
		for (int i = 0; i < Characters.Count; i++)
		{
			if (Characters[i].CharKey == Key)
			{
				return Characters[i];
			}
		}
		Statistics_Character statistics_Character = new Statistics_Character();
		statistics_Character.CharKey = Key;
		Characters.Add(statistics_Character);
		return statistics_Character;
	}
}
