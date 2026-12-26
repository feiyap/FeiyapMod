public class Memoryfragment_Ex : Skill_Extended, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
