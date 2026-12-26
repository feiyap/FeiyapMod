using System.Collections;

public class S_TW_Red_5_Ex : Skill_Extended
{
	public override IEnumerator DrawAction()
	{
		APChange = 0;
		BattleExtended = false;
		return base.DrawAction();
	}
}
