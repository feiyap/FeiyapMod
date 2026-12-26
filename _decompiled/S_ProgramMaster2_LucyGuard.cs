using GameDataEditor;

public class S_ProgramMaster2_LucyGuard : Skill_Extended
{
	private BattleText bttemp;

	public override void Special_SkillButtonPointerEnter()
	{
		if (bttemp != null)
		{
			bttemp.End();
			bttemp = null;
		}
		string text = "";
		if (Misc.IsStoryFriendShipCharacter(BChar.Info.KeyData))
		{
			if (SaveManager.NowData.statistics.GetCharData(BChar.Info.KeyData).FriendshipLV == 4)
			{
				text = BChar.Info.GetData.Text_MasterTarget;
			}
		}
		else
		{
			text = BChar.Info.GetData.Text_MasterTarget;
		}
		if (text.IsEmpty())
		{
			text = "....";
		}
		bttemp = BattleText.CustomText(BChar.GetTopPos(), text);
	}

	public override void Special_SkillButtonPointerExit()
	{
		if (bttemp != null)
		{
			bttemp.End();
			bttemp = null;
		}
	}

	public override void Special_SkillButtonPointerClick()
	{
		if (bttemp != null)
		{
			bttemp.End();
			bttemp = null;
		}
	}
}
