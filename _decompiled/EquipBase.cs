using System.Xml.Serialization;

public class EquipBase : Passive_Char
{
	[XmlIgnore]
	public Item_Equip MyItem;

	public string PlusTooltipDesc = "";

	public virtual void EquipEffect()
	{
	}

	public virtual void EquipPlusStat_Team(Character Char, ref Stat stat, ref PerStat perStat)
	{
	}
}
