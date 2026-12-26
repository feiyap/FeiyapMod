public class Extended_MagicThread : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
		BattleExtended = true;
		CanMultyStack = true;
	}
}
