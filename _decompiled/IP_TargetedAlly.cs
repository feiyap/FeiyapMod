using System.Collections;
using System.Collections.Generic;

public interface IP_TargetedAlly
{
	IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill);
}
