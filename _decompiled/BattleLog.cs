using System.Collections.Generic;

public class BattleLog
{
	public bool isUsedinHand;

	public bool isBasicSkill;

	public Skill UsedSkill;

	public int Turn;

	public BattleChar WhoUse;

	private List<BattleChar> _Targets;

	public List<BattleChar> Targets
	{
		get
		{
			if (_Targets == null)
			{
				return new List<BattleChar>();
			}
			return _Targets;
		}
		set
		{
			_Targets = value;
		}
	}
}
