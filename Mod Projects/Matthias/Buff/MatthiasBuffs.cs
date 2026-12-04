using System.Collections.Generic;
using ChronoArkMod;
using ChronoArkMod.Template;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Matthias
{
    /// <summary>
    /// 复仇账簿：痛苦伤害降低 30%。同名敌人第二次打中时消耗名字，并强制打出犯规。
    /// </summary>
    public class B_Matthias_Ledger : Buff, IP_Hit, IP_DamageTakeChange
    {
        private const string TattooFile = "Matthias_TattooMark.png";

        private readonly List<string> recordedNames = new List<string>();
        private readonly Dictionary<BattleChar, GameObject> marks = new Dictionary<BattleChar, GameObject>();
        private static UnityEngine.Sprite tattoo;
        private static bool tattooTried;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.CantDisable = true;
        }

        public override string DescExtended()
        {
            string desc = base.DescExtended();
            string names = this.RecordText();
            if (string.IsNullOrEmpty(names))
            {
                return desc;
            }
            return desc + this.RecordLabel() + names;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.DestroyBuff)
            {
                this.ClearMarks();
                return;
            }
            this.RefreshMarks();
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP == null || SP.SkillData == null || Dmg <= 0)
            {
                return;
            }
            BattleChar attacker = SP.SkillData.Master;
            if (attacker == null || attacker == this.BChar || attacker.IsDead || attacker.Info == null || attacker.Info.Ally)
            {
                return;
            }
            this.NoteAttacker(attacker);
        }

        /// <summary>
        /// 把攻击者写入这本账簿。已有名字则删掉，并由账簿持有者打出犯规。
        /// </summary>
        public void NoteAttacker(BattleChar attacker)
        {
            if (attacker == null || attacker == this.BChar || attacker.IsDead || attacker.Info == null || attacker.Info.Ally)
            {
                return;
            }
            string name = attacker.Info.Name;
            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            if (this.recordedNames.Contains(name))
            {
                this.recordedNames.Remove(name);
                this.RefreshMarks();
                MatthiasUtil.CastFoul(this.BChar, attacker);
            }
            else
            {
                this.recordedNames.Add(name);
                this.RefreshMarks();
            }
        }

        private string RecordLabel()
        {
            switch (this.Lang())
            {
                case "en":
                    return "\nRecorded: ";
                case "ja":
                    return "\n記録：";
                case "ko":
                    return "\n기록: ";
                case "tw":
                    return "\n已記錄：";
                default:
                    return "\n已记录：";
            }
        }

        private string RecordText()
        {
            if (this.recordedNames.Count == 0)
            {
                return "";
            }
            string lang = this.Lang();
            string separator = lang == "en" || lang == "ko" ? ", " : "、";
            return string.Join(separator, this.recordedNames.ToArray());
        }

        /// <summary>
        /// 当前语言：en / ja / ko / tw / zh。
        /// </summary>
        private string Lang()
        {
            string code = I2.Loc.LocalizationManager.CurrentLanguageCode;
            if (!string.IsNullOrEmpty(code))
            {
                code = code.ToLowerInvariant();
                if (code.StartsWith("en"))
                {
                    return "en";
                }
                if (code.StartsWith("ja"))
                {
                    return "ja";
                }
                if (code.StartsWith("ko"))
                {
                    return "ko";
                }
                if (code == "zh-tw" || code == "zh-hant" || code.Contains("tw"))
                {
                    return "tw";
                }
                if (code.StartsWith("zh"))
                {
                    return "zh";
                }
            }
            string lang = I2.Loc.LocalizationManager.CurrentLanguage ?? "";
            if (lang == "English")
            {
                return "en";
            }
            if (lang == "Japanese")
            {
                return "ja";
            }
            if (lang == "Korean")
            {
                return "ko";
            }
            if (lang.StartsWith("Chinese-TW"))
            {
                return "tw";
            }
            return "zh";
        }

        private void RefreshMarks()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.EnemyList == null)
            {
                return;
            }
            List<BattleChar> keep = new List<BattleChar>();
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy == null || enemy.IsDead || enemy.Info == null || string.IsNullOrEmpty(enemy.Info.Name))
                {
                    continue;
                }
                if (!this.recordedNames.Contains(enemy.Info.Name))
                {
                    continue;
                }
                keep.Add(enemy);
                this.ShowMark(enemy);
            }
            List<BattleChar> drop = new List<BattleChar>();
            foreach (BattleChar enemy in this.marks.Keys)
            {
                if (enemy == null || enemy.IsDead || !keep.Contains(enemy))
                {
                    drop.Add(enemy);
                }
            }
            for (int i = 0; i < drop.Count; i++)
            {
                this.HideMark(drop[i]);
            }
        }

        private void ShowMark(BattleChar enemy)
        {
            if (enemy == null || enemy.Info == null || enemy.Info.Ally || enemy.UI == null || enemy.UI.CharImage == null)
            {
                return;
            }
            GameObject existing;
            if (this.marks.TryGetValue(enemy, out existing) && existing != null)
            {
                return;
            }
            UnityEngine.Sprite sprite = TattooSprite();
            if (sprite == null)
            {
                return;
            }
            GameObject mark = new GameObject("MatthiasTattoo", typeof(RectTransform));
            Canvas canvas = this.MarkCanvas(enemy);
            if (canvas == null)
            {
                Object.Destroy(mark);
                return;
            }
            mark.transform.SetParent(canvas.transform, false);
            Image image = mark.AddComponent<Image>();
            image.sprite = sprite;
            image.color = new Color(1f, 1f, 1f, 0.55f);
            image.raycastTarget = false;
            image.preserveAspect = true;
            RectTransform rect = mark.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            mark.AddComponent<MatthiasTattooMark>().Bind(enemy, canvas, rect);
            this.marks[enemy] = mark;
        }

        private Canvas MarkCanvas(BattleChar enemy)
        {
            Canvas canvas = null;
            if (enemy.UI.HP != null)
            {
                canvas = enemy.UI.HP.GetComponentInParent<Canvas>();
            }
            if (canvas == null && enemy.UI.EnemyUIObject != null)
            {
                canvas = enemy.UI.EnemyUIObject.GetComponentInParent<Canvas>();
            }
            if (canvas == null && BattleSystem.instance != null)
            {
                canvas = BattleSystem.instance.MainUICanvas;
            }
            return canvas;
        }

        private void HideMark(BattleChar enemy)
        {
            GameObject mark;
            if (enemy == null || !this.marks.TryGetValue(enemy, out mark))
            {
                return;
            }
            if (mark != null)
            {
                Object.Destroy(mark);
            }
            this.marks.Remove(enemy);
        }

        private void ClearMarks()
        {
            foreach (GameObject mark in this.marks.Values)
            {
                if (mark != null)
                {
                    Object.Destroy(mark);
                }
            }
            this.marks.Clear();
        }

        private static UnityEngine.Sprite TattooSprite()
        {
            if (tattoo != null || tattooTried)
            {
                return tattoo;
            }
            var mod = ModManager.getModInfo("Matthias");
            if (mod == null || mod.assetInfo == null)
            {
                return null;
            }
            tattooTried = true;
            string key = mod.assetInfo.ImageFromFile(TattooFile);
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            UnityEngine.Sprite loaded = AddressableLoadManager.LoadAsyncCompletion<UnityEngine.Sprite>(key, 0);
            if (loaded == null)
            {
                return null;
            }
            try
            {
                tattoo = UnityEngine.Sprite.Create(loaded.texture, loaded.rect, new Vector2(0.5f, 0.5f), loaded.pixelsPerUnit);
            }
            catch
            {
                tattoo = loaded;
            }
            return tattoo;
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (this.BChar != null && this.BChar.BuffFind(ModItemKeys.Buff_B_Matthias_Guts, false))
            {
                return Dmg;
            }
            if (!NODEF)
            {
                return Dmg;
            }
            return (int)(Dmg * 0.7f);
        }
    }

    /// <summary>
    /// 纹身画在敌人血条所在的界面上，盖过立绘着色器。
    /// </summary>
    public class MatthiasTattooMark : MonoBehaviour
    {
        private BattleChar enemy;
        private Canvas canvas;
        private RectTransform rect;

        public void Bind(BattleChar enemy, Canvas canvas, RectTransform rect)
        {
            this.enemy = enemy;
            this.canvas = canvas;
            this.rect = rect;
            this.Place();
        }

        private void LateUpdate()
        {
            this.Place();
        }

        private void Place()
        {
            if (this.rect == null || this.canvas == null || this.enemy == null || this.enemy.UI == null || this.enemy.UI.CharImage == null)
            {
                return;
            }
            SpriteRenderer body = this.enemy.UI.CharImage.GetComponent<SpriteRenderer>();
            if (body == null || body.sprite == null)
            {
                return;
            }
            Camera worldCam = BattleSystem.instance != null ? BattleSystem.instance.ObjectCamera : null;
            if (worldCam == null)
            {
                worldCam = Camera.main;
            }
            if (worldCam == null)
            {
                return;
            }
            Bounds bounds = body.sprite.bounds;
            Vector3 center = body.transform.TransformPoint(bounds.center);
            Vector3 screen = worldCam.WorldToScreenPoint(center);
            if (screen.z < 0f)
            {
                this.rect.gameObject.SetActive(false);
                return;
            }
            this.rect.gameObject.SetActive(true);
            RectTransform canvasRect = this.canvas.transform as RectTransform;
            Camera uiCam = this.canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : this.canvas.worldCamera;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, uiCam, out local))
            {
                return;
            }
            this.rect.anchoredPosition = local;
            Vector3 top = worldCam.WorldToScreenPoint(body.transform.TransformPoint(bounds.center + Vector3.up * bounds.extents.y));
            Vector3 bottom = worldCam.WorldToScreenPoint(body.transform.TransformPoint(bounds.center - Vector3.up * bounds.extents.y));
            Vector2 localTop;
            Vector2 localBottom;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, top, uiCam, out localTop);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, bottom, uiCam, out localBottom);
            float size = Mathf.Abs(localTop.y - localBottom.y) * 0.42f;
            if (size < 8f)
            {
                size = 8f;
            }
            this.rect.sizeDelta = new Vector2(size, size);
        }
    }

    /// <summary>
    /// 回合开始若手里没有对应拆包装牌，就生成一张。
    /// </summary>
    public class B_Matthias_Seal : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.GenerateIfMissing(this.BChar, ModItemKeys.Skill_S_Matthias_Unwrap1);
        }
    }

    /// <summary>
    /// 一阶段封印解除：攻击力 +1，并维持第二张拆包装牌。
    /// </summary>
    public class B_Matthias_Stage1 : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.PlusStat.atk = 1;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = 1;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.GenerateIfMissing(this.BChar, ModItemKeys.Skill_S_Matthias_Unwrap2);
        }
    }

    /// <summary>
    /// 二阶段封印解除：攻击力 +2，并维持第三张拆包装牌。
    /// </summary>
    public class B_Matthias_Stage2 : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.PlusStat.atk = 2;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = 2;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.GenerateIfMissing(this.BChar, ModItemKeys.Skill_S_Matthias_Unwrap3);
        }
    }

    /// <summary>
    /// 莱瓦汀：攻击力 +5。回合开始对自己和所有敌人施加 3 层烧伤。
    /// </summary>
    public class B_Matthias_Laevateinn : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.PlusStat.atk = 5;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = 5;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.BurnRoom(this.BChar, 3, 0);
        }
    }

    /// <summary>
    /// 中指-仇怨纹身：每层提高嘲讽和三种抵抗。
    /// </summary>
    public class B_Matthias_Tattoo : Buff
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.Apply();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Apply();
        }

        private void Apply()
        {
            int stacks = this.StackNum;
            this.PlusStat.AggroPer = 20 * stacks;
            this.PlusStat.RES_CC = 10 * stacks;
            this.PlusStat.RES_DEBUFF = 10 * stacks;
            this.PlusStat.RES_DOT = 10 * stacks;
        }
    }

    /// <summary>
    /// 易损：每层受到的伤害 +10%。
    /// </summary>
    public class B_Matthias_Fragile : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = 10f * this.StackNum;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.DMGTaken = 10f * this.StackNum;
        }
    }

    /// <summary>
    /// 仔细看好，闺女：造成伤害加层，受到伤害减层。
    /// </summary>
    public class B_Matthias_Watch : Buff, IP_SkillUse_Target, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.AggroPer = 10 * this.StackNum;
            this.PlusStat.DMGTaken = -5f * this.StackNum;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.AggroPer = 10 * this.StackNum;
            this.PlusStat.DMGTaken = -5f * this.StackNum;
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (DMG <= 0 || SP == null || SP.SkillData == null || SP.SkillData.Master != this.BChar)
            {
                return;
            }
            int remain = 3;
            if (this.StackInfo != null && this.StackInfo.Count > 0)
            {
                remain = this.StackInfo[0].RemainTime;
            }
            this.BChar.BuffAdd(ModItemKeys.Buff_B_Matthias_Watch, this.BChar, false, 0, false, remain, false);
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool Pain = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Dmg <= 0 || this.StackNum <= 0)
            {
                return;
            }
            if (Target != null && Target != this.BChar)
            {
                return;
            }
            this.SelfStackDestroy();
        }
    }

    /// <summary>
    /// 援护防御：下一次伤害改由施加者承受，然后解除。
    /// </summary>
    public class B_Matthias_Guard : Buff, IP_DamageTakeChange
    {
        private bool spent;

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool Pain = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Preview || this.spent || Dmg <= 0)
            {
                return Dmg;
            }
            BattleChar guard = this.Usestate_L;
            if (guard == null || guard.IsDead || guard == this.BChar || User == null)
            {
                return Dmg;
            }
            this.spent = true;
            guard.Damage(User, Dmg, Cri, Pain);
            this.SelfDestroy();
            return 0;
        }
    }

    /// <summary>
    /// 为了家人：保护体力极限。受击时读写马蒂亚斯身上的复仇账簿，犯规也由他打出。
    /// </summary>
    public class B_Matthias_Family : Buff, IP_Hit
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.Strength = true;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.Strength = true;
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP == null || SP.SkillData == null || Dmg <= 0)
            {
                return;
            }
            BattleChar attacker = SP.SkillData.Master;
            BattleChar matthias = this.LedgerOwner();
            if (matthias == null || matthias == this.BChar)
            {
                return;
            }
            Buff buff = matthias.BuffReturn(ModItemKeys.Buff_B_Matthias_Ledger, false);
            B_Matthias_Ledger ledger = buff as B_Matthias_Ledger;
            if (ledger == null)
            {
                return;
            }
            ledger.NoteAttacker(attacker);
        }

        /// <summary>
        /// 优先用施加者。施加者不在时，从队友里找马蒂亚斯。
        /// </summary>
        private BattleChar LedgerOwner()
        {
            BattleChar user = this.Usestate_L;
            if (user != null && !user.IsDead && user.Info != null && user.Info.KeyData == ModItemKeys.Character_Matthias)
            {
                return user;
            }
            if (this.BChar == null || this.BChar.MyTeam == null || this.BChar.MyTeam.AliveChars == null)
            {
                return null;
            }
            foreach (BattleChar ally in this.BChar.MyTeam.AliveChars)
            {
                if (ally != null && !ally.IsDead && ally.Info != null && ally.Info.KeyData == ModItemKeys.Character_Matthias)
                {
                    return ally;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// 过人的毅力：嘲讽大幅提高，受到的正伤害变为 1。
    /// </summary>
    public class B_Matthias_Guts : Buff, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.AggroPer = 100;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.AggroPer = 100;
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Dmg > 0)
            {
                return 1;
            }
            return Dmg;
        }
    }
}
