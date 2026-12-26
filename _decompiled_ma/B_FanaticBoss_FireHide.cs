using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_FanaticBoss_FireHide : Buff, IP_SkillUseHand_Team, IP_Awake
{
	private Animator MainAni;

	public int nowskillnum;

	public void PlusNowskill()
	{
		nowskillnum++;
		if (nowskillnum >= 4)
		{
			nowskillnum = 0;
			AddressableLoadManager.Instantiate("Assets/GDEDatas/Particle/Enemy/Fanatic/FanaticFire 1.prefab", AddressableLoadManager.ManageType.Character).transform.position = BChar.GetPos();
			BChar.Damage(BattleSystem.instance.DummyCharEnemy, 17, Cri: false, Pain: true);
		}
		if (BE != null && MainAni == null)
		{
			MainAni = BE.GetComponent<Animator>();
		}
		if (BE != null && MainAni != null)
		{
			MainAni.SetInteger("Stack", nowskillnum);
		}
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (GetMyFanaticFireSkill())
		{
			BattleSystem.DelayInputAfter(ienum());
		}
		else
		{
			Setzero();
		}
	}

	public void Setzero()
	{
		nowskillnum = 0;
		if (BE != null && MainAni == null)
		{
			MainAni = BE.GetComponent<Animator>();
		}
		if (BE != null && MainAni != null)
		{
			MainAni.SetInteger("Stack", nowskillnum);
		}
	}

	public bool GetMyFanaticFireSkill()
	{
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard && skill.Master == BChar)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerator ienum()
	{
		if (GetMyFanaticFireSkill())
		{
			PlusNowskill();
		}
		else
		{
			Setzero();
		}
		yield return null;
	}

	public IEnumerator Update()
	{
		if (!GetMyFanaticFireSkill())
		{
			Setzero();
		}
		yield return null;
	}

	public void CheckUPdate()
	{
		BattleSystem.DelayInputAfter(Update());
	}

	public void Awake()
	{
		if (!string.IsNullOrEmpty(BuffData.AllyBuffEffect_Path) && BE == null)
		{
			BattleAlly battleAlly = BChar as BattleAlly;
			BuffEffect component = Misc.UIInstAddressable(BuffData.AllyBuffEffect_Path, battleAlly.BuffEffectLayer_3, AddressableLoadManager.ManageType.Stage).GetComponent<BuffEffect>();
			BE = component;
			switch (BE.Layer)
			{
			case 0:
				BE.transform.SetParent(battleAlly.BuffEffectLayer_1);
				break;
			case 1:
				BE.transform.SetParent(battleAlly.BuffEffectLayer_2);
				break;
			case 2:
				BE.transform.SetParent(battleAlly.BuffEffectLayer_3);
				break;
			}
			BE.OnEvent.Invoke();
		}
	}
}
