using I2.Loc;

public class Extended_Hein_P_Text : Skill_Extended
{
	public override void SkillKill(SkillParticle SP)
	{
		BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_Hein_Text.Passive_0));
	}
}
