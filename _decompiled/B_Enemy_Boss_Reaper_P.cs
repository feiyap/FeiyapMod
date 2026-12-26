using GameDataEditor;
using I2.Loc;

public class B_Enemy_Boss_Reaper_P : Buff, IP_BattleStart_Ones
{
	public bool firsthit;

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.DelayInput(BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Reaper.Battlestart, targetlook: true, -1));
		AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_ReaperBattleUI).Gameobject_Path, AddressableLoadManager.ManageType.Stage, BattleSystem.instance.MainUICanvas.transform);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!(BattleSystem.instance != null) || BattleSystem.instance.AllyTeam == null)
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind("SkillExtended_Reaper_Ex_0") == null; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind("SkillExtended_Reaper_Ex_0") == null && !BattleSystem.instance.AllyTeam.Skills[i].Master.IsLucyNoC && !BattleSystem.instance.AllyTeam.Skills[i].Master.Dummy)
			{
				BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Reaper_Ex_0));
				break;
			}
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (!(aliveChar as BattleEnemy).Boss && !aliveChar.BuffFind(GDEItemKeys.Buff_B_Reaper_3))
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_Reaper_3, BChar);
			}
		}
	}
}
