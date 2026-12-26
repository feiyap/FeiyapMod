namespace EItem;

public class Alicesgift : EquipBase
{
	public override void Init()
	{
		PlusStat.hit = 3f;
		PlusStat.cri = 5f;
		PlusStat.HIT_DOT = 20f;
		PlusPerStat.Damage = 10;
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
			if (skill != null && skill.Master.Info == MyChar && skill.ExtendedFind("Alicesgift_Ex") == null)
			{
				skill.ExtendedAdd(new Alicesgift_Ex());
				break;
			}
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar != null && aliveChar.Info == MyChar && (aliveChar as BattleAlly).MyBasicSkill != null && (aliveChar as BattleAlly).MyBasicSkill.buttonData != null && (aliveChar as BattleAlly).MyBasicSkill.buttonData.ExtendedFind("Alicesgift_Ex") == null)
			{
				(aliveChar as BattleAlly).MyBasicSkill.buttonData.ExtendedAdd(new Alicesgift_Ex());
				break;
			}
		}
	}
}
