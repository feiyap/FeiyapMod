using System.Collections;
using System.Collections.Generic;

public interface IP_EnemyAttackScene
{
	IEnumerator EnemyAttackScene(Skill UseSkill, List<BattleChar> Targets);
}
