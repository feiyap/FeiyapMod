public class BV_Morph : PassiveBase
{
	public EquipBase MyScript;

	public Character MyChar;

	public int Index;

	public string Description;

	public void BattleEndOutBattle()
	{
		(MyChar.Equip[Index] as Item_Equip).ItemScript = MyScript;
	}
}
