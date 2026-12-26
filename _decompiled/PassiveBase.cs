public class PassiveBase
{
	public bool OnePassive;

	public bool EnemyEffect;

	public bool IgnoreAllys;

	public Stat PlusStat = new Stat();

	public PerStat PlusPerStat;

	public virtual void Init()
	{
	}

	public virtual void TurnUpdate()
	{
	}

	public virtual void FixedUpdate()
	{
	}

	public virtual string DescInit()
	{
		return Misc.StatString(PlusStat, PlusPerStat);
	}

	public virtual string DescExtended(string desc)
	{
		return desc;
	}

	public void ModStat()
	{
	}
}
