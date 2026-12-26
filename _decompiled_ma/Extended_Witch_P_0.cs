using GameDataEditor;

public class Extended_Witch_P_0 : Skill_Extended, IP_TurnEnd
{
	private BattleText MyBT;

	public override void Special_PointerEnter(BattleChar Char)
	{
		Special_PointerExit();
		if (Char.Info.KeyData == GDEItemKeys.Character_Phoenix)
		{
			int num = 0;
			if (Char.BuffFind(GDEItemKeys.Buff_B_Witch_2_T))
			{
				num += Char.BuffReturn(GDEItemKeys.Buff_B_Witch_2_T).StackNum;
			}
			if (Char.BuffFind(GDEItemKeys.Buff_B_Witch_P_0_T))
			{
				num += Char.BuffReturn(GDEItemKeys.Buff_B_Witch_P_0_T).StackNum;
			}
			if (num == 0)
			{
				MyBT = BattleText.CustomText(Char.GetTopPos(), Char.Info.GetData.Text_Character[5]);
			}
			if (num == 1)
			{
				MyBT = BattleText.CustomText(Char.GetTopPos(), Char.Info.GetData.Text_Character[6]);
			}
			if (num == 2)
			{
				MyBT = BattleText.CustomText(Char.GetTopPos(), Char.Info.GetData.Text_Character[7]);
			}
			if (num == 3)
			{
				MyBT = BattleText.CustomText(Char.GetTopPos(), Char.Info.GetData.Text_Character[8]);
			}
			if (num == 4)
			{
				MyBT = BattleText.CustomText(Char.GetTopPos(), Char.Info.GetData.Text_Character[9]);
			}
			if (num >= 5)
			{
				MyBT = BattleText.CustomText(Char.GetTopPos(), Char.Info.GetData.Text_Character[10]);
			}
		}
		else
		{
			string text = "";
			MyBT = BattleText.CustomText(Text: (!(Misc.NumToPer(Char.GetStat.maxhp, Char.HP) >= 25f)) ? Char.Info.GetData.Text_Witch[1] : Char.Info.GetData.Text_Witch[0], Pos: Char.GetTopPos());
		}
	}

	public override void Special_PointerExit()
	{
		if (MyBT != null)
		{
			MyBT.End();
			MyBT = null;
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_WitchBoss_Ex_0).Particle_Path;
	}

	public void TurnEnd()
	{
		MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_ally);
		BattleSystem.DelayInput(BattleSystem.instance.ForceAction(MySkill, BattleSystem.instance.AllyList[0], UseButton: false, Debuff: true, Quick: false));
		TutorialSystem.TutorialFlag(6);
	}
}
