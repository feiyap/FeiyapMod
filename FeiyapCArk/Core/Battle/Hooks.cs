namespace FeiyapCArk.Core.Battle;

public enum GetBuffType
{
    All,
    AllDebuff,
    Buff,
    CC,
    Debuff,
    DOT
}

public interface IP_Awake { void Awake(); }
public interface IP_BattleStart_UIOnBefore { void BattleStartUIOnBefore(BattleSystem bs); }
public interface IP_BattleStart_Ones { void BattleStart(BattleSystem bs); }
public interface IP_BattleEnd { void BattleEnd(BattleSystem bs); }
public interface IP_PlayerTurn { void Turn(); }
public interface IP_TurnEnd { void TurnEnd(); }
public interface IP_TurnEndButtonEnemy { void TurnEndButtonEnemy(); }
public interface IP_UsedDeckToDeck { void UsedDeckToDeck(); }

public interface IP_BuffAdd { void Buffadded(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff); }
public interface IP_BuffAddAfter { void BuffaddedAfter(BattleChar buffUser, BattleChar buffTaker, Buff addedBuff, StackBuff stackBuff); }
public interface IP_BuffUpdate { void BuffUpdate(Buff myBuff); }

public interface IP_DamageChange { int DamageChange(Skill skill, BattleChar target, int damage, ref bool cri, bool view); }
public interface IP_DamageChange_sumoperation { void DamageChange_sumoperation(Skill skill, BattleChar target, int damage, ref bool cri, bool view, ref int plusDamage); }
public interface IP_DamageCriCheck { void DamageCriCheck(BattleChar hit, BattleChar user, int dmg, ref bool cri, bool pain, bool noEffect); }
public interface IP_DamageTakeChange { int DamageTakeChange(BattleChar hit, BattleChar user, int dmg, bool cri, bool pain, bool noEffect); }
public interface IP_DamageTakeChange_sumoperation { void DamageTakeChange_sumoperation(BattleChar hit, BattleChar user, int dmg, bool cri, ref int plusDmg, bool pain, bool noEffect); }
public interface IP_DamageTake { void DamageTake(BattleChar user, int dmg, bool cri, ref bool resist, bool noDef, bool noEffect, BattleChar target); }
public interface IP_DealDamage { void DealDamage(BattleChar target, int dmg, bool cri, bool pain); }

public interface IP_Hit { void Hit(SkillParticle sp, int dmg, bool cri); }
public interface IP_Dodge { void Dodge(BattleChar target, SkillParticle sp); }
public interface IP_Healed { void Healed(BattleChar user, BattleChar target, int healNum, bool cri, int overHeal); }
public interface IP_HPChange { void HPChange(BattleChar target, bool healed); }
public interface IP_HPZero { void HPZero(); }
public interface IP_Dead { void Dead(); }
public interface IP_Kill { void KillEffect(SkillParticle sp); }
public interface IP_SomeOneDead { void SomeOneDead(BattleChar deadChar); }

public interface IP_SkillUse_User { void SkillUse(Skill skill, List<BattleChar> targets); }
public interface IP_SkillUse_Target { void AttackEffect(BattleChar hit, SkillParticle sp, int dmg, bool cri); }
public interface IP_SkillUse_Team { void SkillUseTeam(Skill skill); }
public interface IP_SkillUseHand_Team { void SKillUseHand_Team(Skill skill); }
public interface IP_SkillUse_BasicSkill { void SkillUseBasicSkill(Skill skill); }
public interface IP_Targeted { void Targeted(Skill skill, List<BattleChar> targets); }
public interface IP_OnSkillExcept { void OnSkillExcept(Skill skill); }

public interface IP_SkillCastingStart { void SkillCasting(CastingSkill castingSkill); }
public interface IP_SkillCastingQuit { void SkillCastingQuit(CastingSkill castingSkill); }

// Patchouli custom hook
public interface IP_ElementLevelUp { void ElementLevelUp(int elementIndex, int newLevel); }
