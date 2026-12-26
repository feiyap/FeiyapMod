using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Lucy_17_T : LucyBuff, IP_HPChange, IP_DamageTake
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		AllBuff = true;
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (6 + PlayData.TSavedata.StageNum).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		flag = false;
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
	}

	public IEnumerator Attack()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_17_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
		skill.FreeUse = true;
		skill.PlusHit = true;
		skill.MySkill.Effect_Target.DMG_Base = 6 + PlayData.TSavedata.StageNum;
		BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		yield return new WaitForSeconds(0.3f);
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && !flag)
		{
			BattleSystem.DelayInput(Attack());
			flag = true;
			if (Target != null && Target.Info.Ally == User.Info.Ally && !User.Dummy)
			{
				BattleSystem.instance.AllyTeam.Draw();
			}
		}
	}
}
