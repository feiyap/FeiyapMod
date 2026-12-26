using System;
using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_ShadowPriest_7_T : Buff, IP_Awake
{
	private string _Path;

	private bool isNewVisual;

	public int total_dmg;

	public bool end;

	private bool flag;

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_F.GetStat.atk * 0.33f)).ToString()).Replace("&b", ((int)(base.Usestate_F.GetStat.atk * 0.85f)).ToString())
			.Replace("&c", ((int)(base.Usestate_F.GetStat.atk * 3.5f)).ToString())
			.Replace("&d", ((int)(base.Usestate_F.GetStat.atk * 1.5f)).ToString())
			.Replace("&e", total_dmg.ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (end)
		{
			return;
		}
		int num = (int)(base.Usestate_F.GetStat.atk * 3.5f);
		if (total_dmg >= num)
		{
			end = true;
			GameObject gameObject = AddressableLoadManager.Instantiate(_Path, AddressableLoadManager.ManageType.Character);
			if (BChar != null && !BChar.IsDead)
			{
				gameObject.transform.position = BChar.GetTopPos();
				BChar.Damage(base.Usestate_F, (int)(base.Usestate_F.GetStat.atk * 1.5f), Cri: false, Pain: true);
			}
			SelfDestroy();
		}
	}

	public IEnumerator Attacks()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ShadowPriest_7_0, base.Usestate_F, BChar.MyTeam);
		skill.PlusHit = true;
		skill.FreeUse = true;
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			base.Usestate_F.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(base.Usestate_F.GetRandomClass().Main));
		}
		yield return null;
	}

	public void Awake()
	{
		foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
		{
			if (!@char.IsDead && !@char.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_7_S))
			{
				@char.BuffAdd(GDEItemKeys.Buff_B_ShadowPriest_7_S, base.Usestate_F);
			}
		}
		if (!isNewVisual)
		{
			string vFXChangePath = CharacterSkinData.GetVFXChangePath(base.Usestate_F.Info.KeyData, GDEItemKeys.Skill_S_ShadowPriest_7_0);
			if (!string.IsNullOrEmpty(vFXChangePath))
			{
				isNewVisual = true;
				_Path = vFXChangePath;
			}
			else if (string.IsNullOrEmpty(_Path))
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ShadowPriest_7_0, base.Usestate_F, BChar.MyTeam);
				_Path = skill.MySkill.Particle_Path;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		total_dmg = 0;
		end = false;
		flag = false;
	}

	public override void SelfdestroyPlus()
	{
		base.SelfdestroyPlus();
		bool flag = false;
		foreach (BattleChar @char in BattleSystem.instance.EnemyTeam.Chars)
		{
			if (!@char.IsDead && @char.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_7_T))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		foreach (BattleChar char2 in BattleSystem.instance.AllyTeam.Chars)
		{
			if (!char2.IsDead && !char2.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_7_S))
			{
				char2.BuffRemove(GDEItemKeys.Buff_B_ShadowPriest_7_S);
			}
		}
	}

	public void Damage(int _damage, bool NoEffect)
	{
		if (end || flag)
		{
			return;
		}
		flag = true;
		try
		{
			if (!end)
			{
				int num = BChar.Damage(base.Usestate_F, _damage, Cri: false, Pain: true, NoEffect);
				total_dmg += num;
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
		BattleSystem.DelayInput(Del());
	}

	private IEnumerator Del()
	{
		yield return new WaitForSeconds(0.3f);
		flag = false;
	}
}
