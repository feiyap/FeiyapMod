using System.Collections.Generic;
using GameDataEditor;

namespace PItem;

public class ToothBottle : PassiveItemBase, IP_PlayerTurn
{
	public struct CharSave
	{
		public BattleChar Who;

		public int DamageSave;
	}

	public List<CharSave> CharSaves = new List<CharSave>();

	public override void Init()
	{
		base.Init();
		PlusStat.HIT_DOT = -33f;
	}

	public void Turn()
	{
		CharSaves.Clear();
	}

	public void BuffAddFunc(string key, BattleChar UseState, BattleChar Hit, int RemainTime)
	{
		Buff buff = Buff.DataToBuff(new GDEBuffData(key), Hit, UseState, RemainTime);
		if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT && buff.Tick() >= 1)
		{
			CharSave item = new CharSave
			{
				Who = Hit,
				DamageSave = buff.Tick()
			};
			CharSaves.Add(item);
		}
	}

	public void TickDamage(Buff buff)
	{
		if (!(buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT))
		{
			return;
		}
		int num = buff.Tick();
		for (int i = 0; i < CharSaves.Count; i++)
		{
			if (CharSaves[i].Who == buff.BChar)
			{
				num += CharSaves[i].DamageSave;
				CharSaves.RemoveAt(i);
				i--;
			}
		}
		num *= buff.StackInfo[0].RemainTime;
		ShinyEffect();
		buff.BChar.Damage(buff.Usestate_L, num, Cri: false, Pain: true);
	}
}
