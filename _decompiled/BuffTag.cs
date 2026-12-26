using GameDataEditor;

public class BuffTag
{
	public GDEBuffData BuffData;

	public int PlusTagPer;

	public int IsBarriarHP;

	public BattleChar User;

	public BuffTag Clone()
	{
		BuffTag obj = (BuffTag)MemberwiseClone();
		obj.PlusTagPer = PlusTagPer;
		return obj;
	}
}
