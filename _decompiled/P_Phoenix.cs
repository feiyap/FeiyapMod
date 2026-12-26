using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class P_Phoenix : Passive_Char, IP_BattleStart_Ones, IP_Hit, IP_BattleEnd, IP_CampFire, IP_SomeOneDead, IP_PlayerTurn
{
	private bool Lose;

	public List<string> ChoiceListBattle = new List<string>();

	public int PlusHeal;

	public List<string> DamagedSkill = new List<string>();

	private List<string> NoCheckList = new List<string>
	{
		GDEItemKeys.Character_AllyDoll,
		GDEItemKeys.Character_Phoenix
	};

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Eat()
	{
		PlusHeal = 0;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			foreach (CharInfoSkillData skillData in item.SkillDatas)
			{
				if (skillData.SkillInfo.KeyID == GDEItemKeys.Skill_S_Phoenix_10)
				{
					PlusHeal++;
				}
			}
		}
		float num = 0.6f + (float)PlusHeal * 0.1f;
		if (BattleSystem.instance == null)
		{
			if (MyChar.Hp <= 0)
			{
				MyChar.HealHP((int)((float)(-MyChar.Hp) + (float)MyChar.get_stat.maxhp * num));
			}
			else
			{
				MyChar.HealHP((int)((float)MyChar.get_stat.maxhp * num));
			}
			for (int i = 0; i < MyChar.Buffs_Field.Count; i++)
			{
				if (MyChar.Buffs_Field[i].BuffData.Key == GDEItemKeys.Buff_B_Phoenix_P)
				{
					MyChar.Buffs_Field[i].DestroyBuff = true;
					MyChar.Buffs_Field.RemoveAt(i);
					break;
				}
			}
			BattleText.InstFieldText(MyChar.GetAllyWindow, MyChar.GetData.Text_Character[11]);
		}
		else
		{
			if (BChar.HP <= 0)
			{
				BChar.Heal(BChar, (float)(-BChar.HP) + (float)BChar.GetStat.maxhp * num, Cri: false, Force: true);
			}
			else
			{
				BChar.Heal(BChar, (float)BChar.GetStat.maxhp * num, Cri: false, Force: true);
			}
			BChar.BuffRemove(GDEItemKeys.Buff_B_Phoenix_P, ForceRemove: true);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		BChar.Recovery = BChar.HP;
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		if (DeadChar.Info.Ally && !Lose)
		{
			BattleSystem.DelayInputAfter(Del());
		}
	}

	public IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (!BattleSystem.instance.AllyTeam.AliveChars_Vanish.Any((BattleChar x) => !NoCheckList.Contains(x.Info.KeyData)))
		{
			yield return PhoenixTalkEnd();
		}
	}

	public IEnumerator PhoenixTalkEnd()
	{
		yield return new WaitForFixedUpdate();
		Lose = true;
		yield return BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), BChar.Info.GetData.Text_Character[0], Event: true);
		BChar.IsDead = true;
	}

	public IEnumerator PhoenixTargetMove(List<BattleChar> SaveTarget)
	{
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BChar.MyTeam.AliveChars);
		list.Remove(BChar);
		SaveTarget[0] = list.Random(BChar.GetRandomClass().Main);
		yield return BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), BChar.Info.GetData.Text_Character[3], Event: true);
	}

	public IEnumerator PhoenixDontAct()
	{
		yield return BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), BChar.Info.GetData.Text_Character[4], Event: true);
	}

	public bool PhoenixPassiveDontAct(Skill skill)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Phoenix_P || skill.MySkill.KeyID == GDEItemKeys.Skill_S_Phoenix_0 || skill.MySkill.KeyID == GDEItemKeys.Skill_S_Phoenix_6 || skill.MySkill.KeyID == GDEItemKeys.Skill_S_Phoenix_6_0 || skill.MySkill.KeyID == GDEItemKeys.Skill_S_Phoenix_P_1)
		{
			return false;
		}
		if (BChar.HP <= 0)
		{
			return RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 50);
		}
		return false;
	}

	public bool PhoenixPassiveAgrro()
	{
		if (BChar.HP <= -BChar.GetStat.maxhp)
		{
			return true;
		}
		if (BChar.HP <= 0)
		{
			return RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 40);
		}
		return false;
	}

	public void BattleStart(BattleSystem Ins)
	{
		ChoiceListBattle = new List<string>();
		ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_P);
		Lose = false;
		PlusHeal = 0;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			foreach (CharInfoSkillData skillData in item.SkillDatas)
			{
				if (skillData.SkillInfo.KeyID == GDEItemKeys.Skill_S_Phoenix_10)
				{
					PlusHeal++;
				}
			}
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
	}

	public void BattleEnd()
	{
		ChoiceListBattle = new List<string>();
	}

	public void Camp()
	{
		PlayData.TSavedata.Phoenix6 = false;
		PlayData.TSavedata.Phoenix6_Count = 0;
	}

	public void Turn()
	{
		BattleSystem.DelayInputAfter(Del());
	}
}
