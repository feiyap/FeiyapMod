using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Queen_12 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		int num = 0;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar.HP <= 0 || aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_2_T) || aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_3_T))
			{
				num++;
				break;
			}
		}
		if (num >= 1)
		{
			SkillParticleOn();
		}
		else
		{
			SkillParticleOff();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int num = 0;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar.HP <= 0 || aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_2_T) || aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_3_T))
			{
				num++;
				break;
			}
		}
		if (num >= 1)
		{
			List<Skill> list = new List<Skill>();
			int num2 = 3;
			if (BattleSystem.instance.AllyTeam.Skills_Deck.Count <= 3)
			{
				num2 = BattleSystem.instance.AllyTeam.Skills_Deck.Count;
			}
			for (int i = 0; i < num2; i++)
			{
				list.Add(BattleSystem.instance.AllyTeam.Skills_Deck[i]);
			}
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Draw, ScriptLocalization.System_SkillSelect.Queen_12));
		}
	}

	public void Draw(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.GetIsSkillinDeck)
		{
			Mybutton.Myskill.Master.MyTeam.Skills_Deck.Remove(Mybutton.Myskill);
			Mybutton.Myskill.Master.MyTeam.Skills_Deck.Insert(0, Mybutton.Myskill);
		}
	}
}
