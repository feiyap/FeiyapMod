public class Buff_Ex : Buff
{
	public Buff MainBuff;

	public string BuffExKey;

	public bool UseFixedUpdate;

	public void BuffExInit(Buff Mbuff)
	{
		MainBuff = Mbuff;
	}
}
