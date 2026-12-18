using UnityEngine;

namespace ChronoArkATBCoop.Core
{
    /// <summary>
    /// 战斗行动条运行阶段
    /// </summary>
    public enum AtbPhase
    {
        Inactive,
        Running,
        WaitingAllyInput,
        ExecutingAction,
        FastForwardTurnEnd
    }

    public enum AtbEventKind
    {
        None,
        Countdown,
        Ally,
        EnemyAction
    }

    /// <summary>
    /// 友方角色跑道实体（跨大回合保留 Atb 数值）
    /// </summary>
    public class AtbAllyTrack
    {
        public BattleAlly Ally;
        public int SlotIndex; // 0..3 对应 1~4 号位
        public int Atb;
        public float DisplayAtb;
        public bool IsReady;

        public bool IsAlive => Ally != null && !Ally.IsDead;
        public int Speed => AtbConfig.ComputeSpeed(Ally);
        public string DisplayName => (Ally != null && Ally.Info != null && !string.IsNullOrEmpty(Ally.Info.Name))
            ? Ally.Info.Name
            : $"角色{SlotIndex + 1}";
    }

    /// <summary>
    /// 玩家倒计时技能独立跑道节点（统一固定速度 100）
    /// </summary>
    public class AtbCountdownTrack
    {
        public int Id;
        public CastingSkill Casting;
        public BattleAlly Caster;
        public int CasterSlot;
        public int Atb;
        public float DisplayAtb;

        public bool IsValid => Casting != null && Casting.skill != null;
        public string SkillName => (Casting != null && Casting.skill != null && Casting.skill.MySkill != null)
            ? Casting.skill.MySkill.Name
            : "倒计时技能";
    }

    /// <summary>
    /// 敌方本回合技能红点（多动敌人按 CastSpeed 分别生成独立红点）
    /// </summary>
    public class AtbEnemyActionTrack
    {
        public int Id;
        public CastingSkill Casting;
        public BattleEnemy Enemy;
        public int EnemySpawnOrder;
        public int SkillOrderInEnemy;
        public int Atb;
        public float DisplayAtb;
        public int LastObservedCastSpeed;

        public bool IsValid => Casting != null && Enemy != null && !Enemy.IsDead;
        public int Speed => AtbConfig.ComputeSpeed(Enemy);
        public bool IsBoss => Enemy != null && Enemy.Boss;
        public string Label
        {
            get
            {
                string ename = (Enemy != null && Enemy.Info != null && !string.IsNullOrEmpty(Enemy.Info.Name))
                    ? Enemy.Info.Name
                    : "敌人";
                if (ename.Length > 3)
                {
                    ename = ename.Substring(0, 3);
                }
                return $"{ename}#{SkillOrderInEnemy + 1}";
            }
        }
    }

    /// <summary>
    /// 单次确定性演算命中的撞线事件
    /// </summary>
    public struct AtbHitEvent
    {
        public AtbEventKind Kind;
        public AtbAllyTrack AllyTrack;
        public AtbCountdownTrack CountdownTrack;
        public AtbEnemyActionTrack EnemyActionTrack;
        public float StepTimeUnits;
    }

    /// <summary>
    /// 悬停卡牌时的跑道预览信息
    /// </summary>
    public struct AtbPreviewInfo
    {
        public bool Active;
        public int ActorSlot;
        public int CurrentAtb;
        public int ProjectedAtb;
        public int AtbCost;
        public bool HasCountdown;
        public int CountdownStartAtb;
        public bool IsLucyCard;
        public string SkillName;
    }
}
