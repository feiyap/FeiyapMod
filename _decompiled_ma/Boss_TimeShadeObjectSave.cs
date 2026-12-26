public class Boss_TimeShadeObjectSave : BaseEventClass
{
	public bool BossClear;

	public bool GetedTimeShade;

	public override void Load()
	{
		base.Load();
		if (GetedTimeShade)
		{
			StageSystem.instance.CanNextStage = true;
		}
	}
}
