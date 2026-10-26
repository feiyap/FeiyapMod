using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
namespace HiHouClab
{
	/// <summary>
	/// G Free
	/// 生成1个目标的复制体。复制体不会进行等待以外的行为。
	/// 对目标和复制体施加“量子纠缠”。
	/// </summary>
    public class S_Renko_Rare_2:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (Targets == null || Targets.Count == 0 || Targets[0] == null || Targets[0].Info == null)
            {
                return;
            }

            BattleSystem.DelayInput(this.SpawnClone(Targets[0]));
            Targets[0].BuffAdd("B_Renko_5", this.BChar, false, 0, false, -1, false);
        }

        // 自定义站位的敌人（如多尔希爵士）不会被 NewEnemyAutoPos 排开，生成后按当前人数重新铺开。
        private IEnumerator SpawnClone(BattleChar target)
        {
            BattleSystem system = BattleSystem.instance;
            if (system == null)
            {
                yield break;
            }

            BattleEnemy clone = system.CreatEnemy(target.Info.KeyData, Vector3.zero, false, false);
            this.StripClone(clone);
            if (system.EnemyTeam != null)
            {
                system.EnemyTeam.UpdateEnemyList();
            }

            this.RelayoutEnemies(clone);
            yield return new WaitForSeconds(0.25f);
        }

        private void RelayoutEnemies(BattleEnemy extra)
        {
            BattleSystem system = BattleSystem.instance;
            if (system == null || system.EnemyAlignObjects == null || system.EnemyAlignObjects.Count == 0)
            {
                return;
            }

            List<BattleEnemy> alive = new List<BattleEnemy>();
            foreach (BattleEnemy enemy in system.EnemyList)
            {
                if (enemy != null && !enemy.IsDead && !alive.Contains(enemy))
                {
                    alive.Add(enemy);
                }
            }
            if (extra != null && !extra.IsDead && !alive.Contains(extra))
            {
                alive.Add(extra);
            }

            int count = Mathf.Min(alive.Count, system.EnemyAlignObjects.Count);
            if (count <= 0)
            {
                return;
            }

            if (system.EnemyAlignMain != null && count >= 2)
            {
                float width = 12f;
                if (count == 3)
                {
                    width = 16f;
                }
                else if (count == 4)
                {
                    width = 18f;
                }
                else if (count >= 5)
                {
                    width = 21f;
                }
                system.EnemyAlignMain.sizeDelta = new Vector2(width, system.EnemyAlignMain.sizeDelta.y);
            }

            for (int i = 0; i < system.EnemyAlignObjects.Count; i++)
            {
                if (system.EnemyAlignObjects[i] != null)
                {
                    system.EnemyAlignObjects[i].gameObject.SetActive(i < count);
                }
            }

            if (system.EnemyAlignMain != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(system.EnemyAlignMain);
            }

            for (int i = 0; i < count; i++)
            {
                BattleEnemy enemy = alive[i];
                enemy.UseCustomPos = false;
                if (enemy.PosObject == null || system.EnemyAlignObjects[i] == null)
                {
                    continue;
                }

                Vector3 pos = system.EnemyAlignObjects[i].localPosition + new Vector3(0f, 0f, i / 2f);
                SmoothMove move = enemy.PosObject.GetComponent<SmoothMove>();
                if (move != null)
                {
                    move.Move(pos);
                    move.enabled = true;
                }
                else
                {
                    enemy.PosObject.transform.localPosition = pos;
                }
            }
        }

        // 复制体会带上目标的 AI、被动增益和技能。生成后立刻拆掉，只留下等待。
        private void StripClone(BattleEnemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            enemy.UseCustomPos = false;
            enemy.Boss = false;

            AI blank = new AI();
            blank.Set(enemy);
            enemy.Ai = blank;

            if (enemy.MyComponent != null)
            {
                enemy.MyComponent.enabled = false;
            }

            if (BattleSystem.instance != null && BattleSystem.instance.EnemyCastSkills != null)
            {
                BattleSystem.instance.EnemyCastSkills.RemoveAll((CastingSkill cast) => cast != null && cast.Usestate == enemy);
            }

            enemy.Skills.Clear();
            if (enemy.Info != null && enemy.Info.SkillDatas != null)
            {
                enemy.Info.SkillDatas.Clear();
            }

            Skill idle = Skill.TempSkill("S_Idle", enemy, enemy.MyTeam);
            enemy.Skills.Add(idle);

            if (enemy.Buffs != null)
            {
                List<Buff> buffs = enemy.Buffs.Where((Buff buff) => buff != null).ToList();
                foreach (Buff buff in buffs)
                {
                    buff.SelfDestroy();
                }
            }

            enemy.BuffAdd("B_Renko_5", this.BChar, false, 0, false, -1, false);
            enemy.BuffAdd("B_Renko_Rare_2_0", this.BChar, false, 0, false, -1, false);
        }
    }
}
