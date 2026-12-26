using System.Collections.Generic;
using GameDataEditor;

public class S_SilverStein_10_0 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.6f)).ToString());
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		if (!Char.BuffFind(GDEItemKeys.Buff_B_SilverStein_P_1))
		{
			SkillBasePlusPreview.Target_BaseDMG = (int)(BChar.GetStat.atk * 0.6f);
		}
		else
		{
			SkillBasePlusPreview.Target_BaseDMG = 0;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!Targets[0].BuffFind(GDEItemKeys.Buff_B_SilverStein_P_1))
		{
			SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 0.6f);
		}
		else
		{
			SkillBasePlus.Target_BaseDMG = 0;
		}
		if (BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_SilverStein) == null)
		{
			BuffTag buffTag = new BuffTag();
			buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_SilverStein_P_1);
			buffTag.User = BChar;
			buffTag.PlusTagPer = 300;
			TargetBuff.Clear();
			TargetBuff.Add(buffTag);
		}
	}

	public override void Init()
	{
		base.Init();
	}
}
