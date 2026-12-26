using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class S_Ilya_10 : SkillExtedned_IlyaP
{
	public Skill LastWasteSkill;

	public override void IlyaWaste()
	{
		base.IlyaWaste();
		BattleSystem.DelayInputAfter(Effect());
	}

	public IEnumerator Effect()
	{
		Skill temp = BattleSystem.instance.BattleLogs.getLastSkill(isHandLogs: true, OnlyThisTurn: false, (BattleLog log) => log.WhoUse.Info.Ally && log.isUsedinHand, (Skill skill2) => !skill2.FreeUse);
		if (temp != null)
		{
			List<Skill> list = BattleSystem.instance.BattleLogs.getLastSkillList(8, isLogHand: false, OnlyThisTurn: false, (BattleLog log) => log.WhoUse.Info.Ally && log.isUsedinHand).FindAll((Skill i) => i.FreeUse);
			if (list.Count < 8 || list.Any((Skill i) => i.MySkill.KeyID != temp.MySkill.KeyID))
			{
				Skill skill = temp.CloneSkill(Perfect: true, temp.Master);
				skill.FreeUse = true;
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.SkillRandomUseIenum(temp.Master, skill, Debuff: false, Quick: false, UseButton: false));
			}
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw();
	}
}
