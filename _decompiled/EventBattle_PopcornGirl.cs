using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class EventBattle_PopcornGirl : PassiveBase, IP_BattleStart_UIOnBefore
{
	public List<string> BattleTextList = new List<string>();

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		BattleSystem.instance.CreatEnemy("S2_PopcornGirl", new Vector3(12f, 0f, 3f), CustomPos: false);
		BattleTextList.Add(ScriptLocalization.CharText_Enemy.Popcorngirl_0);
		BattleTextList.Add(ScriptLocalization.CharText_Enemy.Popcorngirl_1);
		BattleTextList.Add(ScriptLocalization.CharText_Enemy.Popcorngirl_2);
		BattleTextList.Add(ScriptLocalization.CharText_Enemy.Popcorngirl_3);
		BattleSystem.instance.Battledialogue = AddressableLoadManager.Instantiate("Assets/GDEDatas/BattleDialogue/BattleDialogue_PopcornGirl.prefab", AddressableLoadManager.ManageType.Stage).GetComponent<BattleDialogue_Sample>();
		PlayData.TSavedata.PopcornRewardInt = 0;
		BattleSystem.DelayInput(Co_DialogueStart(0));
	}

	public IEnumerator Co_DialogueStart(int num)
	{
		yield return new WaitForSeconds(1f);
		BattleSystem.instance.Battledialogue.DialoguePlay(num);
	}
}
