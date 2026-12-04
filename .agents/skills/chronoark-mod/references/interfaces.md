# 战斗接口

`IP_*` 是战斗系统在固定时机调用的接口。被动、增益、技能扩展、装备都可以实现，实现在谁身上，就在谁的时机触发。

被动继承 `Passive_Char` 之后，不自动拥有任何 `IP_*`。需要开战做事就加 `IP_BattleStart_Ones`，需要回合开始就加 `IP_PlayerTurn`，两个可以同时加，也可以都不加。

`Preview` 或 `View` 为 true 时，这次调用只用于界面预览。不要在这种调用里加增益、扣层、播语音或改牌。

改伤害的方法如果什么都不改，把传入的伤害原样返回。`_sumoperation` 结尾的接口不改基础值，只把额外数值加进 `ref` 参数，多个来源会加在一起。

## 战斗和回合

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_StageStart` | `void StageStart()` | 进入新的地图阶段 | 重置关卡内计数、补初始牌。不是每场战斗 |
| `IP_BattleStart_UIOnBefore` | `void BattleStartUIOnBefore(BattleSystem Ins)` | 战斗界面出现之前 | 需要抢在第一帧显示前改状态时用 |
| `IP_BattleStart_Ones` | `void BattleStart(BattleSystem Ins)` | 战斗开始一次 | 给自己挂开战增益、清本场标记。`Ins` 是这场战斗 |
| `IP_BattleEnd` | `void BattleEnd()` | 战斗结束 | 清本场状态。失败结算用 `IP_BattleEnd_Defeat` |
| `IP_PlayerTurn` | `void Turn()` | 自己的玩家回合开始 | 回合开始获得层数、生成牌、计数清零 |
| `IP_PlayerTurn_1` | `void Turn1()` | 玩家回合开始的后一个阶段 | `Turn` 已经跑过、还要再处理一次时用 |
| `IP_TurnEnd` | `void TurnEnd()` | 回合结束 | 回合结束掉层、结算、自毁 |
| `IP_EnemyNewTurn` | `void EnemyNewTurn()` | 敌人新回合 | 观察敌方回合，而不是自己的回合 |
| `IP_Awake` | `void Awake()` | 单位登场 | 召唤或首次出现，不是每场 `BattleStart` |
| `IP_LevelUp` | `void LevelUp()` | 角色升级 | 改等级成长之外的额外内容 |

开战给增益的例子。这段可以写在被动上，也可以写在另一张已经存在的增益上：

```csharp
public class P_{ModId} : Passive_Char, IP_BattleStart_Ones
{
    public void BattleStart(BattleSystem Ins)
    {
        this.BChar.BuffAdd(ModItemKeys.Buff_B_{ModId}_Mark, this.BChar, false, 0, false, -1, false);
    }
}
```

## 出牌

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_Act` | `void Act(Skill SkillD, List<BattleChar> Targets)` | 技能开始执行 | 比命中更早。读 `SkillD` 和目标列表 |
| `IP_SkillUse_User` | `void SkillUse(Skill SkillD, List<BattleChar> Targets)` | 持有者使用技能 | 自己每打出一张牌。消耗层数、计数写在这里 |
| `IP_SkillUse_User_After` | `void SkillUseAfter(Skill SkillD)` | 这次使用结算之后 | 用完再抽牌、再生成。不要在这里改本次伤害 |
| `IP_SkillUse_Target` | `void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)` | 技能打中某个目标 | `hit` 是被打中的人。额外效果跟在命中后 |
| `IP_SkillMiss_User` | `void MissEffect(BattleChar hit, SkillParticle SP)` | 持有者的技能没命中 | 落空时的补偿或计数 |
| `IP_ParticleOut_Before` | `void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)` | 攻击粒子发出之前 | 改本次出手的临时状态 |
| `IP_ParticleOut_After` | `IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)` | 粒子结束后 | 返回迭代器。需要等一帧时 `yield return null`，没有后续就 `yield break` |
| `IP_Targeted` | `void Targeted(Skill SkillD, List<BattleChar> Targets)` | 自己被选为技能目标 | 被点名时，不论最后有没有打中 |
| `IP_TargetedAlly` | `IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)` | 队友被选为目标 | 返回迭代器。用来拦截、改 `SaveTargets`。不处理就 `yield break` |
| `IP_SkillCastingStart` | `void SkillCasting(CastingSkill ThisSkill)` | 吟唱开始 | 读 `ThisSkill` 上的吟唱数据 |
| `IP_SkillCastingQuit` | `void SkillCastingQuit(CastingSkill ThisSkill)` | 吟唱中断或结束 | 和开始成对清理 |
| `IP_APChanged` | `void APChanged(int OldValue, int NewValue, bool NewTurnRecover)` | 费用变化 | `NewTurnRecover` 为 true 是回合自然回复，不要把它当成花钱 |

技能自己的 `SkillUseSingle` 不是 `IP_*`。那是 `Skill_Extended` 的重写，只在这张牌被打出时运行。全角色、全增益都要看到的出牌，用 `IP_SkillUse_User`。

临时打出另一张牌时加上 `PlusHit`、`FreeUse`，避免再触发一次普通出牌语音和计数：

```csharp
Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_{ModId}_Token, this.BChar, this.BChar.MyTeam);
skill.PlusHit = true;
skill.FreeUse = true;
```

这张牌如果只能被这样生成，gdata 的 `User` 留空，并由父技能的 `PlusSkillView` 挂上。见 [gdata.md](gdata.md)。

## 伤害

`NODEF` 为 true 表示这次是痛苦伤害。`NOEFFECT` 为 true 表示这次不触发额外效果。`resist` 设为 true 会抵抗这次伤害。

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_CriPerChange` | `void CriPerChange(Skill skill, BattleChar Target, ref float CriPer)` | 计算暴击率 | 改 `CriPer`。预览也会进来，不要在这里改状态 |
| `IP_DamageCriCheck` | `void DamageCriCheck(BattleChar Hit, BattleChar User, int Dmg, ref bool Cri, bool Pain, bool NOEFFECT)` | 暴击已经算出、伤害落地前 | 改 `Cri`。这里的 `Pain` 同样表示痛苦伤害 |
| `IP_DamageChange` | `int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)` | 改这次造成的伤害 | 返回新伤害。不改就 `return Damage`。`View` 为 true 只改显示 |
| `IP_DamageChange_sumoperation` | `void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)` | 在造成伤害上追加一段 | `PlusDamage += 额外值`。不要返回值 |
| `IP_BeforeHit` | `void BeforeHit(SkillParticle SP, int DMG, bool Cri)` | 命中判定之后、扣血之前 | 还来得及看 `SP`，不适合再改伤害数字 |
| `IP_Hit` | `void Hit(SkillParticle SP, int Dmg, bool Cri)` | 攻击打中自己 | 反击、记账。`Dmg <= 0` 时通常直接返回 |
| `IP_Dodge` | `void Dodge(BattleChar Char, SkillParticle SP)` | 有人闪避 | 先判断 `Char == this.BChar`，再处理自己的闪避 |
| `IP_DamageTakeChange` | `int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF, bool NOEFFECT, bool Preview)` | 改自己将要受到的伤害 | 返回新伤害。痛苦伤害看 `NODEF`。`Preview` 为 true 不要改状态 |
| `IP_DamageTakeChange_sumoperation` | `void DamageTakeChange_sumoperation(..., ref int PlusDmg, ...)` | 在受到伤害上追加一段 | `PlusDmg += 额外值`。参数顺序和 `DamageTakeChange` 相同，只是多了 `PlusDmg` |
| `IP_DamageTake` | `void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF, bool NOEFFECT, BattleChar Target)` | 伤害已经打到自己 | 受伤后的反应。要挡下这次就把 `resist = true`。`Target` 不是自己时先返回 |
| `IP_ChangeDamageState` | `void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)` | 伤害形式还能改的时候 | `ToHeal` 把伤害当治疗，`ToPain` 把伤害当痛苦 |
| `IP_DealDamage` | `void DealDamage(BattleChar Take, int Damage, bool IsCri, bool IsDot)` | 自己造成了伤害 | `Take` 是挨打的人。`IsDot` 为 true 是持续伤害跳伤 |
| `IP_Kill` | `void KillEffect(SkillParticle SP)` | 自己用这次攻击击杀 | 击杀后的追加。读 `SP` 找目标 |

减伤示例。预览和正式结算都会进来，只有正式结算才许改别的东西：

```csharp
public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF, bool NOEFFECT, bool Preview)
{
    if (NODEF)
    {
        return Dmg / 2;
    }
    return Dmg;
}
```

## 治疗和生命

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_HealChange` | `void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)` | 治疗数值确定前 | 改 `HealNum`。`Force` 为 true 时治疗强制生效 |
| `IP_Healed` | `void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)` | 治疗已经加上 | `OverHeal` 是溢出的治疗量 |
| `IP_HPChange` | `void HPChange(BattleChar Char, bool Healed)` | 任何人生命变化 | `Healed` 为 true 是治疗，false 是掉血。先判断是不是自己 |
| `IP_HPChange1` | `void HPChange1(BattleChar Char, bool Healed, int PreHPNum, int NewHPNum)` | 同上，带变化前后的生命 | 需要精确差值时用这个，而不是 `IP_HPChange` |
| `IP_HPZero` | `void HPZero()` | 自己生命归零 | 还没进入死亡结算 |

## 死亡

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_NearDeath` | `void NearDeath(BattleAlly Ally)` | 友方进入濒死 | `Ally` 是那个友方 |
| `IP_DeadResist` | `bool DeadResist()` | 自己即将死亡 | 返回 true 抵消这次死亡。返回 false 就正常死 |
| `IP_Dead` | `void Dead()` | 自己死亡 | 死亡后的清理。挡死亡用 `DeadResist`，不要写在这里 |
| `IP_DeadAfter` | `void DeadAfter()` | 死亡结算之后 | 尸体还在场上时的后续 |
| `IP_SomeOneDead` | `void SomeOneDead(BattleChar DeadChar)` | 场上有人死亡 | 先看 `DeadChar.Info.Ally`，再决定是击杀奖励还是友方阵亡 |

## 增益和减益

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_BuffAdd` | `void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)` | 增益刚加上、层数还没稳定 | 想额外加层时先设一个静态标记，避免自己的 `BuffAdd` 再次进来 |
| `IP_BuffAddAfter` | `void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)` | 增益加上并且层数已经写入 | 读 `stackBuff` 看这次实际叠了多少 |
| `IP_BuffRemove` | `void BuffRemove(BattleChar buffMaster, Buff buff)` | 增益被移除 | `buff` 是正在消失的那张 |
| `IP_DebuffResist` | `void Resist()` | 一次减益被抵抗 | 抵抗之后的反应。这里没有返回值，不能用来决定抗不抗 |

给目标挂增益优先写在技能效果的 `Buffs` 里。只有层数要随场上状态变化时，才在这些接口里调用 `BuffAdd`。

## 抽牌和弃牌

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_FirstDrawBefore` | `void FirstDrawBefore(List<Skill> Skills_Deck)` | 战斗首次抽牌之前 | 可以改 `Skills_Deck` 的顺序或内容 |
| `IP_DrawNumChange` | `void DrawNumChange(int DrawNum, ref int OutNum)` | 决定抽几张 | 改 `OutNum`，不要改 `DrawNum` |
| `IP_Draw` | `IEnumerator Draw(Skill Drawskill, bool NotDraw)` | 一张牌被抽到 | `NotDraw` 为 true 表示这次没有真正进手。返回迭代器 |
| `IP_Discard` | `void Discard(bool Click, Skill skill, bool HandFullWaste)` | 一张牌被弃掉 | `Click` 是玩家主动弃。`HandFullWaste` 是手牌满了被顶掉 |

## 营地和物品

| 接口 | 签名 | 何时 | 怎么用 |
|------|------|------|--------|
| `IP_CampFire` | `void Camp()` | 进入营地 | 营地回血、事件前后的角色逻辑 |
| `IP_ItemGet` | `void GetItem()` | 获得道具 | 清点背包之前不要假设物品已经装备 |
| `IP_EquipItem` | `void ItemEquip(Item_Equip equip)` | 装备一件装备 | `equip` 是刚装备的那件 |

更少见的接口，例如 fog、强制索敌、最后 Boss 伤害，先用 `query-index.ps1 -Type api -Keyword "IP_"` 看签名，再在反编译源码里看调用方。不要按名字猜参数含义。
