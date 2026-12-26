using GameDataEditor;
using I2.Loc;

public class B_SilverStein_P_1 : Buff
{
	public Skill MainSkill;

	public bool Shot;

	public override void Init()
	{
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.BuffFind(GDEItemKeys.Buff_B_SilverStein_11_T)) != null)
			{
				PlusStat.IgnoreTaunt_EnemySelf = true;
			}
			else
			{
				PlusStat.IgnoreTaunt_EnemySelf = false;
			}
		}
	}

	public override string DescExtended()
	{
		string newValue = ScriptLocalization.CharText_SilverStein.Null;
		if (MainSkill != null)
		{
			newValue = MainSkill.MySkill.Name;
		}
		return base.DescExtended().Replace("&a", newValue);
	}
}
