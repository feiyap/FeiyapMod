using System;
using System.Collections.Generic;

[Serializable]
public class SpecialRule : PassiveBase
{
	public GameRuleChange RuleChange = new GameRuleChange();

	public PickSetting PSetting;

	public bool CantStoryAndAchievethisrun;

	public string Key;

	public string Name;

	public string Desc;

	public bool OpenSpecialStore;

	public virtual void GameSetting()
	{
	}

	public virtual void AllSkillAddExtended(Skill MainSkill)
	{
	}

	public virtual PickSetting PickSetting()
	{
		return new PickSetting();
	}

	public virtual void ChellangeClear()
	{
	}

	public void ChellangeClearUnlockAndReward()
	{
		EClear clear = EClear.None;
		bool flag = false;
		if (!SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Normal.Contains(PlayData.SpalcialRule) && SaveManager.NowData.GameOptions.Difficulty == 0)
		{
			flag = true;
			clear = EClear.Normal;
		}
		if (!SaveManager.NowData.unlockList.ClearCheck_SpecialRule_Expert.Contains(PlayData.SpalcialRule) && SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			flag = true;
			clear = EClear.Expert;
		}
		if (flag)
		{
			UIManager.inst.CallChallengeClearUI(PlayData.SpalcialRule, clear);
		}
	}

	public virtual List<ItemBase> StoreItems()
	{
		return null;
	}

	public virtual int StoreItemPrice(ItemBase item)
	{
		return -1;
	}
}
