using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_AllyDoll_Hp0Effect : Buff, IP_SkillUseHand_Team, IP_Awake
{
	private Animator MainAni;

	public override void Init()
	{
		base.Init();
		PlusStat.Strength = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		BattleSystem.DelayInputAfter(Del(skill));
	}

	public IEnumerator Del(Skill skill)
	{
		if (BChar.HP <= 0)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_AllyDoll_Hp0Effect, BChar);
		}
		yield break;
	}

	public override void BuffStat()
	{
		base.BuffStat();
		if (BE != null && MainAni == null)
		{
			MainAni = BE.GetComponent<Animator>();
		}
		if (BE != null && MainAni != null)
		{
			MainAni.SetInteger("Stack", base.StackNum - 1);
		}
	}

	public void Awake()
	{
		if (base.StackNum != BuffData.MaxStack)
		{
			return;
		}
		for (int i = 0; i < BuffData.MaxStack - 1; i++)
		{
			SelfStackDestroy();
		}
		AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_DLCBoss_Particle_0).Gameobject_Path, AddressableLoadManager.ManageType.Battle).transform.position = BChar.GetTopPos();
		for (int j = 0; j < BattleSystem.instance.AllyTeam.AliveChars.Count; j++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[j].Info.KeyData != GDEItemKeys.Character_AllyDoll)
			{
				BattleSystem.instance.AllyTeam.AliveChars[j].Damage(BChar, 15, Cri: false, Pain: true, NOEFFECT: false, 0, IgnoreHealingPro: false, HealingPro: false, OnlyUnscaleTime: true);
			}
		}
	}
}
