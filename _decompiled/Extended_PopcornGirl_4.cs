public class Extended_PopcornGirl_4 : Skill_Extended, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		DefuiltTerms = false;
	}

	public void TurnEnd()
	{
		DefuiltTerms = true;
		SelfDestroy();
	}
}
