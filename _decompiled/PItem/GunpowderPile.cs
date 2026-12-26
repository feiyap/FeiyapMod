namespace PItem;

public class GunpowderPile : PassiveItemBase
{
	private int num;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		Skill[] skills_Basic = BattleSystem.instance.AllyTeam.Skills_Basic;
		foreach (Skill skill in skills_Basic)
		{
			if (skill != null && skill.ExtendedFind("Ex_GunpowderPile") == null)
			{
				skill.ExtendedAdd(new Ex_GunpowderPile());
				break;
			}
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar != null && (aliveChar as BattleAlly).MyBasicSkill != null && (aliveChar as BattleAlly).MyBasicSkill.buttonData != null && (aliveChar as BattleAlly).MyBasicSkill.buttonData.ExtendedFind("Ex_GunpowderPile") == null)
			{
				(aliveChar as BattleAlly).MyBasicSkill.buttonData.ExtendedAdd(new Ex_GunpowderPile());
				break;
			}
		}
	}
}
