using DarkTonic.MasterAudio;
using GameDataEditor;

public class Extended_StraightFlush_0 : Skill_Extended
{
	private int Per => PlayData.TSavedata.item_StraightFlushPer + 1;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Per + "%");
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		MasterAudio.PlaySound("Clap");
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, Per))
		{
			foreach (BattleChar aliveChar in BChar.MyTeam.GetAliveChars())
			{
				aliveChar.Damage(BChar, 50, Cri: false);
			}
		}
		else
		{
			hit.Damage(BChar, 100, Cri: false);
		}
		PlayData.TSavedata.item_StraightFlushPer++;
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_StraightFlush_0, BChar, BChar.MyTeam);
		skill.isExcept = true;
		skill.AutoDelete = 1;
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}
}
