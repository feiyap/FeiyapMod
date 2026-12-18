using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
using ChronoArkMod.ModData;
using HarmonyLib;

namespace VillageAlice
{
    public static class BattleCharExtensions
    {
        // 用于标记红王后追击造成的混乱伤害，避免无限递归触发红王后追击
        public static bool SuppressQueenFollowup = false;

        public static int ChaosDamage(
            this BattleChar instance,
            BattleChar User,
            int Dmg,
            bool Cri,
            bool Pain = false,
            bool NOEFFECT = false,
            int PlusPenetration = 0,
            bool IgnoreHealingPro = false,
            bool HealingPro = false,
            bool OnlyUnscaleTime = false)
        {
            if (instance == null || instance.Dummy || instance.IsDead || instance.IsLucyNoC)
            {
                return 0;
            }
            if (instance.GetStat.invincibility)
            {
                return 0;
            }

            GameObject gameObject = Misc.UIInst(instance.BattleInfo.EffectViewOb);
            Dmg += (int)Misc.PerToNum((float)Dmg, (float)((int)instance.GetStat.DMGTaken));

            if (instance.Info.Ally)
            {
                gameObject.transform.position = instance.GetPos();
            }
            else
            {
                gameObject.transform.position = instance.GetTopPos();
            }

            if (BattleSystem.instance != null)
            {
                foreach (IP_DamageCriCheck ip_DamageCriCheck in BattleSystem.instance.IReturn<IP_DamageCriCheck>())
                {
                    if (ip_DamageCriCheck != null)
                    {
                        ip_DamageCriCheck.DamageCriCheck(instance, User, Dmg, ref Cri, Pain, NOEFFECT);
                    }
                }
            }

            if (Cri)
            {
                float userPlusCriDmg = User != null ? User.GetStat.PlusCriDmg : 0f;
                Dmg = (int)((float)Dmg * (1.5f + (userPlusCriDmg + (float)instance.GetStat.CRIGetDMG) * 0.01f));
            }

            bool resist = false;
            if (Dmg <= 0)
            {
                Dmg = 1;
            }

            // 处于干扰状态时造成 1.2 倍伤害
            if (instance.GetBuffs(BattleChar.GETBUFFTYPE.CC, false, false).Count != 0)
            {
                Dmg = (int)Misc.PerToNum((float)Dmg, 120f);
            }

            if (Dmg <= 0)
            {
                Dmg = 1;
            }

            if (resist || instance.GetStat.invincibility)
            {
                ApplyChaosEffectView(gameObject, 0, Cri, instance.Info.Ally);
                return 0;
            }

            int sumChange = 0;
            foreach (IP_DamageTakeChange_sumoperation ip_sum in instance.IReturn<IP_DamageTakeChange_sumoperation>(null))
            {
                if (ip_sum != null)
                {
                    int delta = 0;
                    ip_sum.DamageTakeChange_sumoperation(instance, User, Dmg, Cri, ref delta, Pain, NOEFFECT, false);
                    sumChange += delta;
                }
            }
            Dmg += sumChange;

            foreach (IP_DamageTakeChange ip_change in instance.IReturn<IP_DamageTakeChange>(null))
            {
                if (ip_change != null)
                {
                    Dmg = ip_change.DamageTakeChange(instance, User, Dmg, Cri, Pain, NOEFFECT, false);
                }
            }

            if (User != null)
            {
                foreach (IP_DealDamage ip_DealDamage in User.IReturn<IP_DealDamage>(null))
                {
                    if (ip_DealDamage != null)
                    {
                        ip_DealDamage.DealDamage(instance, Dmg, Cri, Pain);
                    }
                }
                foreach (IP_DealChaosDamage ip_DealChaosDamage in User.IReturn<IP_DealChaosDamage>(null))
                {
                    if (ip_DealChaosDamage != null)
                    {
                        ip_DealChaosDamage.DealChaosDamage(instance, Dmg, Cri, Pain);
                    }
                }
            }

            foreach (IP_DamageTake ip_DamageTake in instance.IReturn<IP_DamageTake>(null))
            {
                if (ip_DamageTake != null)
                {
                    ip_DamageTake.DamageTake(User, Dmg, Cri, ref resist, false, NOEFFECT, instance);
                }
            }

            foreach (IP_ChaosDamageTake ip_ChaosDamageTake in instance.IReturn<IP_ChaosDamageTake>(null))
            {
                if (ip_ChaosDamageTake != null)
                {
                    ip_ChaosDamageTake.ChaosDamageTake(User, Dmg, Cri, ref resist, false, NOEFFECT, instance);
                }
            }

            if (resist || instance.GetStat.invincibility || Dmg <= 0)
            {
                ApplyChaosEffectView(gameObject, 0, Cri, instance.Info.Ally);
                return 0;
            }

            // 遵守护盾吸收
            int hpDmg = instance.BarriarDamage(Dmg, User);
            if (hpDmg > 0)
            {
                // 遵守 Boss 锁血/阶段保护
                foreach (IP_LastbossDeathDamage ip_lastBoss in instance.IReturn<IP_LastbossDeathDamage>(null))
                {
                    if (ip_lastBoss != null)
                    {
                        hpDmg = ip_lastBoss.LastbossDeathDamage(hpDmg, false);
                    }
                }

                // 遵守最终血量免伤/免死保护
                bool finalResist = false;
                foreach (IP_DamageTakeFinalOnlyHP ip_final in instance.IReturn<IP_DamageTakeFinalOnlyHP>(null))
                {
                    if (ip_final != null)
                    {
                        ip_final.DamakeTakeFinal(User, hpDmg, Cri, Pain, ref finalResist);
                    }
                }

                if (finalResist || hpDmg <= 0)
                {
                    hpDmg = 0;
                    Dmg = 0;
                }
                else
                {
                    // 友军濒死保护判定（不减少体力极限，遵循原版不降体力极限伤害的濒死死亡/逃逸流程）
                    if (instance.Info.Ally && instance.BuffFind(GDEItemKeys.Buff_B_Neardeath, false))
                    {
                        bool willDie = true;
                        foreach (IP_PainDeathEscape ip_escape in instance.IReturn<IP_PainDeathEscape>(null))
                        {
                            if (ip_escape != null && ip_escape.PainDeathEscape(User, hpDmg, Cri, instance))
                            {
                                willDie = false;
                                break;
                            }
                        }
                        if (willDie)
                        {
                            instance.Dead();
                        }
                    }

                    // 不修改 instance.Recovery，因此不会减少体力极限
                    instance.HP -= hpDmg;
                }
            }

            if (!instance.Info.Ally && instance.IsDead && BattleSystem.instance != null)
            {
                BattleSystem.instance.ScriptOut.Text_Kill(User);
            }

            ApplyChaosEffectView(gameObject, Dmg, Cri, instance.Info.Ally);
            return Dmg;
        }

        private static Font _cachedChaosFont;

        private static Font GetChaosDamageFont()
        {
            if (_cachedChaosFont != null)
            {
                return _cachedChaosFont;
            }
            // 优先复用战斗顶部 TurnText 的原生纯白动态 TTF 字体（字距标准、支持任意字号与粗斜体）
            if (BattleSystem.instance != null && BattleSystem.instance.TurnText != null && BattleSystem.instance.TurnText.font != null)
            {
                _cachedChaosFont = BattleSystem.instance.TurnText.font;
                return _cachedChaosFont;
            }
            _cachedChaosFont = Font.CreateDynamicFontFromOSFont("Arial", 64);
            return _cachedChaosFont;
        }

        // 直接在原版 EffectView.MyText 上使用动态 TTF 字体 + 三段渐变 + 深紫黑描边，
        // 避免 TextFont 自定义字体字距重叠，也避免 TextMeshPro 多图集材质错乱与暴击丢失
        private static void ApplyChaosEffectView(GameObject effectObj, int dmg, bool cri, bool isAlly)
        {
            if (effectObj == null)
            {
                return;
            }
            EffectView view = effectObj.GetComponent<EffectView>();
            if (view == null)
            {
                return;
            }

            view.InputDamage(dmg, cri, isAlly, false);

            if (view.MyText != null)
            {
                // 关键修复：原版 EffectView/Text 预制体挂有负字距 IMeshModifier（用于压缩 DamageFont 宽位图字距），
                // 换用标准 TTF 字体时它会把“4”往左硬挤到“2”的左边导致数字重叠，必须先全部禁用
                Component[] existingComps = view.MyText.GetComponents<Component>();
                for (int i = 0; i < existingComps.Length; i++)
                {
                    Component comp = existingComps[i];
                    if (comp is IMeshModifier && comp is Behaviour beh)
                    {
                        beh.enabled = false;
                    }
                }

                Font chaosFont = GetChaosDamageFont();
                if (chaosFont != null)
                {
                    view.MyText.font = chaosFont;
                }
                view.MyText.text = dmg.ToString();
                view.MyText.fontSize = cri ? 66 : 52;
                view.MyText.fontStyle = FontStyle.BoldAndItalic;
                view.MyText.alignment = TextAnchor.MiddleCenter;
                view.MyText.horizontalOverflow = HorizontalWrapMode.Overflow;
                view.MyText.verticalOverflow = VerticalWrapMode.Overflow;
                view.MyText.color = Color.white;

                ChaosTextGradient grad = view.MyText.gameObject.AddComponent<ChaosTextGradient>();
                if (cri)
                {
                    // 暴击：亮粉白高光 -> 亮洋红 -> 梦幻粉紫
                    grad.TopColor = new Color32(255, 224, 243, 255);
                    grad.MidColor = new Color32(255, 104, 194, 255);
                    grad.BottomColor = new Color32(172, 86, 255, 255);
                }
                else
                {
                    // 常规：柔粉白高光 -> 蔷薇洋红 -> 深粉紫
                    grad.TopColor = new Color32(255, 198, 232, 255);
                    grad.MidColor = new Color32(236, 92, 182, 255);
                    grad.BottomColor = new Color32(142, 84, 222, 255);
                }

                Outline outline = view.MyText.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.11f, 0.02f, 0.14f, 0.96f);
                outline.effectDistance = new Vector2(1.6f, -1.6f);

                Shadow shadow = view.MyText.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0.08f, 0.01f, 0.12f, 0.72f);
                shadow.effectDistance = new Vector2(2f, -3f);

                view.MyText.SetVerticesDirty();
            }

            if (cri)
            {
                if (view.CriImage != null)
                {
                    view.CriImage.color = new Color(1f, 0.62f, 0.90f, 1f);
                }
                if (view.CriText != null)
                {
                    view.CriText.color = new Color(1f, 0.72f, 0.92f, 1f);
                }
            }
        }

        // 由 BattleChar.Effect 的 Transpiler 调用：若技能要求转为混乱伤害则走 ChaosDamage，否则走原版 Damage
        public static int EffectDamageOrChaos(
            BattleChar instance,
            BattleChar User,
            int Dmg,
            bool Cri,
            bool Pain,
            bool NOEFFECT,
            int PlusPenetration,
            bool IgnoreHealingPro,
            bool HealingPro,
            bool OnlyUnscaleTime,
            SkillParticle SP)
        {
            bool toChaos = false;
            if (SP != null && SP.UseStatus != null && SP.SkillData != null)
            {
                foreach (IP_ChangeDamageChaos ip_ChangeDamageChaos in SP.UseStatus.IReturn<IP_ChangeDamageChaos>(SP.SkillData))
                {
                    if (ip_ChangeDamageChaos != null)
                    {
                        ip_ChangeDamageChaos.ChangeDamageChaos(SP, instance, Dmg, Cri, ref toChaos);
                    }
                }
            }

            if (toChaos)
            {
                return instance.ChaosDamage(User, Dmg, Cri, Pain, NOEFFECT, PlusPenetration, IgnoreHealingPro, HealingPro, OnlyUnscaleTime);
            }

            return instance.Damage(User, Dmg, Cri, Pain, NOEFFECT, PlusPenetration, IgnoreHealingPro, HealingPro, OnlyUnscaleTime);
        }
    }

    public interface IP_DealChaosDamage
    {
        void DealChaosDamage(BattleChar Take, int Damage, bool IsCri, bool IsDot);
    }

    public interface IP_ChaosDamageTake
    {
        void ChaosDamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null);
    }

    public interface IP_ChangeDamageChaos
    {
        void ChangeDamageChaos(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToChaos);
    }

    [HarmonyPatch(typeof(BattleChar), nameof(BattleChar.Effect))]
    class Effect_Patch
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo targetDamage = AccessTools.Method(
                typeof(BattleChar),
                nameof(BattleChar.Damage),
                new Type[]
                {
                    typeof(BattleChar),
                    typeof(int),
                    typeof(bool),
                    typeof(bool),
                    typeof(bool),
                    typeof(int),
                    typeof(bool),
                    typeof(bool),
                    typeof(bool)
                });

            MethodInfo replacement = AccessTools.Method(
                typeof(BattleCharExtensions),
                nameof(BattleCharExtensions.EffectDamageOrChaos));

            bool patched = false;
            foreach (CodeInstruction inst in instructions)
            {
                if (!patched && (inst.opcode == OpCodes.Callvirt || inst.opcode == OpCodes.Call) && inst.Calls(targetDamage))
                {
                    // 在调用前将方法参数 arg1 (SkillParticle SP) 压栈，并替换为静态分发方法
                    CodeInstruction ldSp = new CodeInstruction(OpCodes.Ldarg_1);
                    ldSp.MoveLabelsFrom(inst);
                    ldSp.MoveBlocksFrom(inst);
                    yield return ldSp;

                    yield return new CodeInstruction(OpCodes.Call, replacement);
                    patched = true;
                }
                else
                {
                    yield return inst;
                }
            }

            if (!patched)
            {
                Debug.LogError("[VillageAlice] Failed to patch BattleChar.Effect: BattleChar.Damage call not found.");
            }
        }
    }

    // 针对 UnityEngine.UI.Text 的纵向三段渐变组件：只着色主体白色字形顶点，不污染描边/阴影，并保留 Animator 淡出 Alpha
    public class ChaosTextGradient : BaseMeshEffect
    {
        public Color32 TopColor = new Color32(255, 198, 232, 255);
        public Color32 MidColor = new Color32(236, 92, 182, 255);
        public Color32 BottomColor = new Color32(142, 84, 222, 255);

        private static bool IsMainGlyphVertex(Color32 c)
        {
            return c.r > 235 && c.g > 235 && c.b > 235;
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0)
            {
                return;
            }

            List<UIVertex> verts = new List<UIVertex>(vh.currentVertCount);
            vh.GetUIVertexStream(verts);
            if (verts.Count == 0)
            {
                return;
            }

            float minY = float.MaxValue;
            float maxY = float.MinValue;
            for (int i = 0; i < verts.Count; i++)
            {
                if (!IsMainGlyphVertex(verts[i].color))
                {
                    continue;
                }
                float y = verts[i].position.y;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }

            if (minY > maxY)
            {
                return;
            }

            float height = maxY - minY;
            if (height <= 0.001f)
            {
                height = 1f;
            }

            for (int i = 0; i < verts.Count; i++)
            {
                UIVertex v = verts[i];
                if (!IsMainGlyphVertex(v.color))
                {
                    continue;
                }
                float t = Mathf.Clamp01((v.position.y - minY) / height);
                Color32 grad = t < 0.5f
                    ? Color32.Lerp(BottomColor, MidColor, t * 2f)
                    : Color32.Lerp(MidColor, TopColor, (t - 0.5f) * 2f);
                // 保留 Animator 控制的透明度通道
                grad.a = (byte)((grad.a * v.color.a) / 255);
                v.color = grad;
                verts[i] = v;
            }

            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }
    }

    // 防止同帧/短时间内在同一目标身上弹出的普通伤害与混乱伤害飘字重叠在一起
    [HarmonyPatch(typeof(EffectView), nameof(EffectView.InputDamage))]
    class EffectView_AntiOverlap_Patch
    {
        private struct ActivePopup
        {
            public EffectView View;
            public float SpawnTime;
        }

        private static readonly List<ActivePopup> _recentPopups = new List<ActivePopup>();

        [HarmonyPostfix]
        static void Postfix(EffectView __instance)
        {
            if (__instance == null || __instance.transform.parent == null || BattleSystem.instance == null)
            {
                return;
            }

            // 仅在队伍包含爱丽丝时生效，避免影响其他无关战斗
            bool hasAlice = false;
            if (BattleSystem.instance.AllyList != null)
            {
                for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
                {
                    BattleAlly ally = BattleSystem.instance.AllyList[i];
                    if (ally != null && ally.Info != null && ally.Info.KeyData == "VillageAlice")
                    {
                        hasAlice = true;
                        break;
                    }
                }
            }
            if (!hasAlice)
            {
                return;
            }

            float now = Time.unscaledTime;
            for (int i = _recentPopups.Count - 1; i >= 0; i--)
            {
                if (_recentPopups[i].View == null || now - _recentPopups[i].SpawnTime > 0.6f)
                {
                    _recentPopups.RemoveAt(i);
                }
            }

            Transform parent = __instance.transform.parent;
            Vector3 basePos = __instance.transform.localPosition;
            Vector3 pos = basePos;

            for (int step = 0; step < 6; step++)
            {
                bool overlaps = false;
                for (int i = 0; i < _recentPopups.Count; i++)
                {
                    EffectView other = _recentPopups[i].View;
                    if (other == null || other == __instance || other.transform.parent != parent)
                    {
                        continue;
                    }
                    Vector3 otherPos = other.transform.localPosition;
                    if (Mathf.Abs(pos.x - otherPos.x) < 54f && Mathf.Abs(pos.y - otherPos.y) < 52f)
                    {
                        overlaps = true;
                        break;
                    }
                }

                if (!overlaps)
                {
                    break;
                }

                // 向上错开一行，并左右微错位避免多段飘字互相遮挡
                float offsetX = ((step + 1) % 2 == 1) ? 28f : -28f;
                pos = new Vector3(basePos.x + offsetX, basePos.y + (step + 1) * 58f, basePos.z);
            }

            __instance.transform.localPosition = pos;
            _recentPopups.Add(new ActivePopup { View = __instance, SpawnTime = now });
        }
    }
}
