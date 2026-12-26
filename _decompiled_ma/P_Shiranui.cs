using I2.Loc;

public class P_Shiranui : Buff, IP_HPChange, IP_BattleStart_Ones
{
	public AI_Shiranui MainAI;

	private bool nowillustmodisoption;

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (MainAI.Phase2 == 0 && BChar.HP <= 230)
		{
			MainAI.Phase2 = 1;
		}
	}

	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		if (MainAI == null)
		{
			MainAI = (BChar as BattleEnemy).Ai as AI_Shiranui;
		}
		if (nowillustmodisoption != SaveManager.NowData.GameOptions.DLCBossIllustChange)
		{
			nowillustmodisoption = SaveManager.NowData.GameOptions.DLCBossIllustChange;
			if (nowillustmodisoption)
			{
				(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_Shira).OptionOn);
			}
			else
			{
				(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_Shira).Nomal);
			}
		}
		base.FixedUpdate();
	}

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_Shiranui.Text1));
	}
}
