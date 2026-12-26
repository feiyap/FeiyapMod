using System.Collections;

namespace PItem;

public class ManaLock : PassiveItemBase, IP_Draw
{
	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		ManaLock_Ex extended = new ManaLock_Ex();
		Drawskill.ExtendedAdd(extended);
		yield return null;
	}
}
