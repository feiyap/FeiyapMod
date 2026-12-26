using System;
using System.Xml.Serialization;
using GameDataEditor;

[Serializable]
public class Item_SkillBase : ItemBase
{
	[XmlIgnore]
	public GDESkillData SkillData;
}
