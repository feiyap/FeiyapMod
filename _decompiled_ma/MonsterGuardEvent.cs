using GameDataEditor;
using UnityEngine;

public class MonsterGuardEvent : MonoBehaviour
{
	public EventObject MyEventObject;

	public Dialogue Act;

	public Animator Ani;

	public GDEEnemyQueueData Queue;

	public void Activate()
	{
		if (SaveManager.NowData.GameOptions.FastMode)
		{
			AttackMonster();
		}
		else
		{
			Act.Activate();
		}
	}

	public void MonsterEnd()
	{
		MyEventObject.Monster = false;
		MyEventObject.Tile.Info.Cursed = false;
		Ani.Play("BattleOff");
		if (MyEventObject.Tile != null)
		{
			Object.Destroy(MyEventObject.Tile.MonsterEffect.gameObject);
		}
		if (!(MyEventObject.MainChain != null))
		{
			return;
		}
		foreach (EventObject item in MyEventObject.MainChain.MainObjectEvent)
		{
			if (item.Monster)
			{
				item.MonsterEvent.MonsterEnd();
			}
		}
	}

	public void AttackMonster()
	{
		if (Queue != null)
		{
			FieldSystem.instance.BattleStart(Queue, StageSystem.instance.StageData.BattleMap.Key, MyEventObject.Tile.Info.Cursed);
		}
		else
		{
			FieldSystem.instance.BattleStart_MapEnemy(StageSystem.instance.StageData.BattleMap.Key, MyEventObject.Tile.Info.Cursed, GDEItemKeys.Reward_Battle);
		}
		MyEventObject.Monster = false;
		MyEventObject.Tile.Info.Cursed = false;
		if (MyEventObject.Tile != null)
		{
			Object.Destroy(MyEventObject.Tile.MonsterEffect.gameObject);
		}
		Ani.Play("BattleOff");
		if (!(MyEventObject.MainChain != null))
		{
			return;
		}
		foreach (EventObject item in MyEventObject.MainChain.MainObjectEvent)
		{
			if (item.Monster)
			{
				item.MonsterEvent.MonsterEnd();
			}
		}
	}

	public void NeedSoulStone()
	{
		if (PlayData.Soul == 0)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void SoulStoneUse()
	{
		PlayData.Soul--;
	}
}
