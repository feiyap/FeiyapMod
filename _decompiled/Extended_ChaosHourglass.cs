using PItem;

public class Extended_ChaosHourglass : Skill_Extended
{
	public ChaosHourglass MyItem;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MyItem.Trigger)
		{
			APChange = -99;
		}
		else
		{
			APChange = 0;
		}
	}

	public override void Init()
	{
		base.Init();
		NoClone = true;
	}
}
