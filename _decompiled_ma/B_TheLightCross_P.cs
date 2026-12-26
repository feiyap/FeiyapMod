using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class B_TheLightCross_P : Buff, IP_Dead
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false)
	{
		if (Dmg >= 1 && User.Info.Ally != BChar.Info.Ally)
		{
			int num = Dmg;
			if (num >= BChar.HP)
			{
				num = BChar.HP;
			}
			User.Damage(BChar, num, Cri: false, Pain: true);
		}
	}

	public void Dead()
	{
		List<Skill> list = new List<Skill>();
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S_TheLight_P_1, ally, ally.MyTeam));
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}
