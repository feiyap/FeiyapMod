using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using I2.Loc;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using HarmonyLib;
using GameDataEditor;
using System.Collections;

namespace VillageAlice
{
    [HarmonyPatch(typeof(BattleSystem))]
    [HarmonyPatch("MyTurn")]
    public static class MyTurn_Plugin
    {
        // 标记当前是否正处于「梦境留言」触发的额外梦境回合
        public static bool IsDreamTurn = false;

        private static bool _hasSavedTurnTextColor = false;
        private static Color _savedTurnTextColor = Color.white;

        public static void SetDreamTurnCounter(BattleSystem bs, bool isDream)
        {
            if (bs == null || bs.TurnText == null)
            {
                return;
            }
            if (!_hasSavedTurnTextColor)
            {
                _savedTurnTextColor = bs.TurnText.color;
                _hasSavedTurnTextColor = true;
            }

            if (isDream)
            {
                bs.TurnText.text = "?";
                bs.TurnText.color = new Color(1f, 0.56f, 0.86f, 1f);
            }
            else
            {
                bs.TurnText.color = _savedTurnTextColor;
                bs.TurnText.text = bs.TurnNum.ToString();
            }
        }

        [HarmonyPrefix]
        public static bool MyTurn_Prefix(ref IEnumerator __result, BattleSystem __instance)
        {
            // 新回合开始，解除上一回合「梦境留言」的禁止进入梦境限制
            DreamLandHelper.BlockDreamThisTurn = false;

            foreach (BattleChar bc in __instance.AllyList)
            {
                if (bc != null && bc.BuffFind("B_FVAlice_Rare_2", false))
                {
                    IsDreamTurn = true;

                    // 进入梦境回合后，解除标记目标的无法被选中状态
                    foreach (BattleEnemy be in __instance.EnemyList)
                    {
                        B_FVAlice_Rare_2_0 mark = be != null ? be.BuffReturn("B_FVAlice_Rare_2_0", false) as B_FVAlice_Rare_2_0 : null;
                        if (mark != null)
                        {
                            mark.UntargetableThisTurn = false;
                        }
                    }

                    __result = ExtraTurn(__instance);
                    SetDreamTurnCounter(__instance, true);
                    RuntimePinkFilter.Show();
                    return false;
                }
            }

            IsDreamTurn = false;
            SetDreamTurnCounter(__instance, false);
            RuntimePinkFilter.Hide();
            foreach (BattleEnemy be in __instance.EnemyList)
            {
                be?.BuffReturn("B_FVAlice_Rare_2_0", false)?.SelfDestroy();
            }

            return true;
        }

        private static IEnumerator ExtraTurn(BattleSystem __instance)
        {
            yield return new WaitForSeconds(0.25f);
            if (__instance.BattleEndBool)
            {
                for (; ; )
                {
                    yield return null;
                }
            }
            else
            {
                __instance.AllyTeam.HandTurnCheck();
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                __instance.AllyTeam.MyTurn();
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                // 梦境回合所有敌人无行动，且不调用 TurnUpdate（不推进战斗总回合数与黑雾倒计时）
                yield return new WaitForSeconds(0.15f);

                Camera.main.GetComponent<SmoothMove>().Rotate(__instance.CamInit);
                __instance.AllyTeam.OneUpdate();
                __instance.AllyTeam.NewTurn();
                __instance.TurnSpacialCharacterParticleUseList.Clear();
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                __instance.ActWindow.Draw(__instance.AllyTeam, true);
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                foreach (IP_PlayerTurn ip_PlayerTurn in __instance.IReturn<IP_PlayerTurn>())
                {
                    if (ip_PlayerTurn != null)
                    {
                        ip_PlayerTurn.Turn();
                    }
                }
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                foreach (IP_PlayerTurn_1 ip_PlayerTurn_1 in __instance.IReturn<IP_PlayerTurn_1>())
                {
                    if (ip_PlayerTurn_1 != null)
                    {
                        ip_PlayerTurn_1.Turn1();
                    }
                }
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }

                // 补齐原版 EnemyTurn(false) 结束时的解锁流程：解除 EnemyCheck 并触发 ActAfter，
                // 避免 ActWindow.On 被 EnemyCheck==true 锁死 7 秒直到 StopCheck 超时强制解锁
                __instance.EnemyCheck = false;
                __instance.ActWindow.TurnEndFlag = false;
                __instance.ActWindow.On = true;
                __instance.StartCoroutine(__instance.ActAfter());
                __instance.AllyTeam.OneUpdate();

                foreach (IP_PlayerTurn_EnemyAfter ip_After in __instance.IReturn<IP_PlayerTurn_EnemyAfter>())
                {
                    if (ip_After != null)
                    {
                        ip_After.PlayerTurn_EnemyAfter();
                    }
                }

                yield return null;
            }
        }
    }

    // 额外梦境回合专用粉色梦幻滤镜：使用程序生成径向渐变暗角 + 全屏柔和粉紫薄雾叠加层
    // 替代原版 UI/Default 后处理 Blit，避免画面发暗/Alpha 破坏与多相机 Shader 兼容问题，且完全不拦截交互
    public class RuntimePinkFilter : MonoBehaviour
    {
        private static RuntimePinkFilter _instance;
        private static Texture2D _vignetteTex;
        private static Sprite _vignetteSprite;

        private Canvas _canvas;
        private CanvasGroup _canvasGroup;
        private Image _overlayImage;
        private float _fade = 0f;
        private bool _targetVisible = false;

        public static void Show()
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("VillageAlice_DreamPinkFilter");
                _instance = go.AddComponent<RuntimePinkFilter>();
            }
            _instance._targetVisible = true;
        }

        public static void Hide(bool immediate = false)
        {
            if (_instance == null)
            {
                return;
            }
            if (immediate)
            {
                UnityEngine.Object.Destroy(_instance.gameObject);
                _instance = null;
            }
            else
            {
                _instance._targetVisible = false;
            }
        }

        private static Sprite GetVignetteSprite()
        {
            if (_vignetteSprite != null)
            {
                return _vignetteSprite;
            }

            const int size = 128;
            _vignetteTex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            _vignetteTex.wrapMode = TextureWrapMode.Clamp;
            _vignetteTex.filterMode = FilterMode.Bilinear;
            _vignetteTex.hideFlags = HideFlags.HideAndDontSave;

            // 中心轻柔玫瑰粉薄雾 -> 四周渐变为梦幻洋红/粉紫暗角，保证中央手牌与数值清晰可读
            Color centerColor = new Color(1.0f, 0.66f, 0.86f, 0.08f);
            Color edgeColor = new Color(0.88f, 0.32f, 0.78f, 0.38f);

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float ny = (y / (float)(size - 1)) * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x / (float)(size - 1)) * 2f - 1f;
                    // 椭圆径向距离，使边缘暗角贴合宽屏比例
                    float dist = Mathf.Sqrt(nx * nx + ny * ny) / 1.4142135f;
                    float t = Mathf.SmoothStep(0.18f, 1.0f, dist);
                    t = t * t;
                    pixels[y * size + x] = Color.Lerp(centerColor, edgeColor, t);
                }
            }

            _vignetteTex.SetPixels(pixels);
            _vignetteTex.Apply(false, true);

            _vignetteSprite = Sprite.Create(_vignetteTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            _vignetteSprite.hideFlags = HideFlags.HideAndDontSave;
            return _vignetteSprite;
        }

        private void Awake()
        {
            _canvas = gameObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 15;

            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;

            GameObject imgObj = new GameObject("PinkDreamOverlay");
            imgObj.transform.SetParent(transform, false);

            RectTransform rt = imgObj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            _overlayImage = imgObj.AddComponent<Image>();
            _overlayImage.sprite = GetVignetteSprite();
            _overlayImage.color = Color.white;
            _overlayImage.raycastTarget = false;
        }

        private void Update()
        {
            // 战斗结束或离开战斗/梦境回合时自动淡出销毁，防止滤镜残留在界面上
            if (BattleSystem.instance == null || BattleSystem.instance.BattleEndBool || !MyTurn_Plugin.IsDreamTurn)
            {
                _targetVisible = false;
            }

            float dt = Time.unscaledDeltaTime;
            if (_targetVisible)
            {
                _fade = Mathf.MoveTowards(_fade, 1f, dt / 0.45f);
            }
            else
            {
                _fade = Mathf.MoveTowards(_fade, 0f, dt / 0.35f);
                if (_fade <= 0.001f)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            // 轻微梦幻呼吸感，不刺眼
            float pulse = 0.90f + 0.10f * Mathf.Sin(Time.unscaledTime * 1.6f);
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = _fade * pulse;
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
