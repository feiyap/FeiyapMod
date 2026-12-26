using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_LbossFirst_NextPhase_Lucy : Skill_Extended, IP_ParticleOut_After
{
	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget.Info.KeyData == GDEItemKeys.Enemy_LBossFirst)
		{
			return false;
		}
		return true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!Targets[0].BuffFind(GDEItemKeys.Buff_B_LBossFirst_P))
		{
			return;
		}
		Targets[0].BuffRemove(GDEItemKeys.Buff_B_LBossFirst_Phase1EndBarriar);
		B_LBossFirst_P obj = Targets[0].BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) as B_LBossFirst_P;
		obj.PhaseEnd = true;
		if (obj.Phase != 2)
		{
			return;
		}
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0)
			{
				try
				{
					list[i].Dead();
				}
				catch
				{
				}
			}
		}
	}

	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.MySkill.KeyID != GDEItemKeys.Skill_S_LbossFirst_NextPhase_Lucy && SkillD.MySkill.KeyID != GDEItemKeys.Skill_S_LbossFirst_NextPhase_LucyP2)
		{
			yield break;
		}
		B_LBossFirst_P b_LBossFirst_P = null;
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) != null)
			{
				b_LBossFirst_P = aliveChar.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) as B_LBossFirst_P;
			}
		}
		if (b_LBossFirst_P == null)
		{
			yield break;
		}
		if (b_LBossFirst_P.Talk == 0)
		{
			b_LBossFirst_P.Talk++;
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
			{
				((b_LBossFirst_P.BChar as BattleEnemy).MyComponent as C_LastBoss).Phase1AfterDialogue.Activate();
			}
			BattleSystem.DelayInput(b_LBossFirst_P.Phase2Start());
		}
		else if (b_LBossFirst_P.Talk == 1 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
		{
			((b_LBossFirst_P.BChar as BattleEnemy).MyComponent as C_LastBoss).Phase2AfterDialogue.Activate();
		}
	}
}
