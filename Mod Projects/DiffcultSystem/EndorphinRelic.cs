using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine.Events;

namespace DiffcultSystem
{
    class EndorphinRelic
    {
        static float lastOpenTime = -10f;

        [HarmonyPatch(typeof(FieldSystem))]
        class FieldSystem_Patch
        {
            [HarmonyPostfix]
            [HarmonyPatch(nameof(FieldSystem.StageStart))]
            static void StageStartPostfix()
            {
                 EndorphinSave.SetEndorphinPassive();
            }
        }

        static bool CanUseEndorphinButton()
        {
            return BattleSystem.instance == null;
        }

        [HarmonyPatch(typeof(ArkItemView))]
        class ArkItemView_Patch
        {
            [HarmonyPostfix]
            [HarmonyPatch(nameof(ArkItemView.Init))]
            static void InitPostfix(ArkItemView __instance)
            {
                if (__instance.Item == null || __instance.Item.itemkey != "Endorphin")
                {
                    return;
                }

                // 清掉旧的 PointerClick，避免与 Button 双触发
                EndorphinArkClick[] old = __instance.GetComponentsInChildren<EndorphinArkClick>(true);
                for (int i = 0; i < old.Length; i++)
                {
                    Object.Destroy(old[i]);
                }

                Button button = __instance.gameObject.GetComponent<Button>();
                if (button == null)
                {
                    button = __instance.gameObject.AddComponent<Button>();
                }

                button.enabled = true;
                button.transition = Selectable.Transition.None;

                // Button 需要同物体上的 Graphic 才能稳定接到点击
                Image hit = __instance.gameObject.GetComponent<Image>();
                if (hit == null)
                {
                    hit = __instance.gameObject.AddComponent<Image>();
                    hit.color = new Color(1f, 1f, 1f, 0.01f);
                }
                hit.raycastTarget = true;
                button.targetGraphic = hit;

                if (__instance.Icon != null)
                {
                    __instance.Icon.raycastTarget = true;
                }

                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(new UnityAction(Call));
                button.interactable = CanUseEndorphinButton();
            }
        }

        // 兼容旧组件名，仅用于销毁
        public class EndorphinArkClick : MonoBehaviour { }

        public static void Call()
        {
            if (!CanUseEndorphinButton())
            {
                Debug.Log("[DiffcultSystem] Endorphin Call blocked (in battle)");
                return;
            }

            if (Time.unscaledTime - lastOpenTime < 0.25f)
            {
                return;
            }

            lastOpenTime = Time.unscaledTime;
            Debug.Log("[DiffcultSystem] Endorphin Call -> Open");
            EndorphinMistUI.Open();
        }

        public static void EnableEndorphin(string key)
        {
            if (EndorphinSave.Instance.endorphinActiveList.Exists(a => a == key))
            {
                return;
            }

            EndorphinSave.Instance.endorphinActiveList.Add(key);
            EndorphinSave.Instance.updateEndorphin(key, true);
        }

        public static List<string> endorphinList = new List<string>
        {
            "Endorphin_Addicted",
            "Endorphin_Paranoid",
            "Endorphin_Sly",
            "Endorphin_InlandEmpire",
            "Endorphin_Mystical",
            "Endorphin_Unified",
            "Endorphin_Innovative",
            "Endorphin_Composed",
            "Endorphin_Guiding",
            "Endorphin_Persistent"
        };
    }
}
