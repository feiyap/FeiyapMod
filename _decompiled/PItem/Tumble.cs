using System.Collections;

namespace PItem;

public class Tumble : PassiveItemBase, IP_BattleStart_Ones, IP_BattleEnd, IP_SkillUse_Team, IP_Draw
{
	public void BattleStart(BattleSystem Ins)
	{
		MyItem.IsUseStack = true;
		MyItem.UseStackNum = 0;
	}

	public void BattleEnd()
	{
		MyItem.IsUseStack = false;
		MyItem.UseStackNum = 0;
	}

	public void SkillUseTeam(Skill skill)
	{
		if (skill.MySkill.User == "LucyDraw" || skill.MySkill.User == "LucyDraw3")
		{
			MyItem.UseStackNum++;
		}
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (MyItem.UseStackNum >= 3)
		{
			Drawskill.ExtendedAdd(new Tumble_Ex());
			MyItem.UseStackNum = 0;
			ShinyEffect();
		}
		yield break;
	}
}
