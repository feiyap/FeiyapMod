using GameDataEditor;
using I2.Loc;

public class Common_Buff_Rest : Buff, IP_Discard
{
	public bool flag;

	public override string DescExtended()
	{
		if (!View && BChar != null && BChar.Info.Ally)
		{
			return base.DescExtended() + "\n" + string.Format(ScriptLocalization.UI_Battle_Buff.RestBuffDesc, BChar.Info.Name);
		}
		return base.DescExtended();
	}

	public override void TurnUpdate()
	{
		if (BChar.Info.Ally)
		{
			if (!flag)
			{
				flag = true;
			}
			else
			{
				Destr();
			}
		}
		else
		{
			Destr();
		}
	}

	public void Destr()
	{
		SelfDestroy();
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, BChar);
	}

	public override void Init()
	{
		PlusStat.Stun = true;
		NoShowTimeNum_Tooltip = true;
	}

	public void Discard(bool Click, Skill skill, bool HandFullWaste)
	{
		if (skill.Master == BChar)
		{
			Destr();
		}
	}
}
