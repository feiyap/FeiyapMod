public class TurquoiseHand_EX : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		MySkill.Disposable = true;
		APChange = -2;
	}
}
