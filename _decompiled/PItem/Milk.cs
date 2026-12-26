namespace PItem;

public class Milk : PassiveItemBase, IP_PlayerTurn, IP_SkillUse_BasicSkill
{
	private int healNum = 7;

	public void Turn()
	{
		MyItem.UseStackNum = 2;
		base.Deactiveitem = false;
	}

	public void SkillUseBasicSkill(Skill skill)
	{
		if (MyItem.UseStackNum > 0)
		{
			MyItem.UseStackNum--;
			ShinyEffect();
			skill.Master.Heal(BattleSystem.instance.DummyChar, healNum, Cri: false, Force: false, new BattleChar.ChineHeal());
			if (MyItem.UseStackNum == 0)
			{
				base.Deactiveitem = true;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
	}
}
