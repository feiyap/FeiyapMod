using System.ComponentModel;

[Description("If need use this, please change BattleTeam.NeedCantDrawCheck to true.")]
public interface IP_ChangeCantDraw
{
	void ChangeCantDraw(ref bool CantDraw);
}
