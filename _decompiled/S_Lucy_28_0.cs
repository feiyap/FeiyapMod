using System.Collections;

public class S_Lucy_28_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
	}

	public override IEnumerator DrawAction()
	{
		BattleExtended = false;
		yield break;
	}
}
