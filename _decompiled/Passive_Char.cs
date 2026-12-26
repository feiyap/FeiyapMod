using System.Xml.Serialization;

public class Passive_Char : PassiveBase
{
	[XmlIgnore]
	public Character MyChar;

	[XmlIgnore]
	private BattleChar _Bchar;

	[XmlIgnore]
	public virtual BattleChar BChar
	{
		get
		{
			if (BattleSystem.instance != null)
			{
				if (_Bchar != null)
				{
					if (_Bchar.Info == MyChar)
					{
						return _Bchar;
					}
					foreach (BattleChar item in BattleSystem.instance.GetGlobalChar())
					{
						if (item.Info == MyChar)
						{
							_Bchar = item;
							return item;
						}
					}
					_Bchar = BattleSystem.instance.AllyTeam.DummyChar;
					return BattleSystem.instance.AllyTeam.DummyChar;
				}
				foreach (BattleChar item2 in BattleSystem.instance.GetGlobalChar())
				{
					if (item2.Info == MyChar)
					{
						_Bchar = item2;
						return item2;
					}
				}
				_Bchar = BattleSystem.instance.AllyTeam.DummyChar;
				return BattleSystem.instance.AllyTeam.DummyChar;
			}
			return null;
		}
	}
}
