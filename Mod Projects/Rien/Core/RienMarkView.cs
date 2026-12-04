using ChronoArkMod;
using UnityEngine;
using UnityEngine.UI;

namespace Rien
{
    /// <summary>
    /// 在被标记的技能和敌人身上画半透明的指令印记。
    /// </summary>
    public static class RienMarkView
    {
        public const string MarkColor = "#42DBFF";

        private const string FileName = "Rien_MarkOverlay.png";
        private const float Alpha = 0.5f;

        private static Sprite sprite;
        private static bool tried;

        public static void SyncSkill(SE_Rien_Mark mark)
        {
            if (mark == null)
            {
                return;
            }
            Skill skill = mark.MySkill;
            SkillButton button = skill != null ? skill.MyButton : null;
            if (mark.isDestroy || skill == null || button == null || button.Myskill != skill || button.Name == null)
            {
                mark.DropView();
                return;
            }
            Sprite icon = Load();
            if (icon == null)
            {
                return;
            }
            if (mark.View != null && mark.View.Button == button)
            {
                return;
            }
            mark.DropView();
            GameObject go = new GameObject("RienMark", typeof(RectTransform));
            go.transform.SetParent(button.Name.transform, false);
            Image image = go.AddComponent<Image>();
            image.sprite = icon;
            image.color = new Color(1f, 1f, 1f, Alpha);
            image.raycastTarget = false;
            image.preserveAspect = true;
            RienSkillMark view = go.AddComponent<RienSkillMark>();
            view.Bind(button);
            mark.View = view;
        }

        public static void SyncEnemy(B_Rien_Target buff)
        {
            if (buff == null)
            {
                return;
            }
            BattleChar enemy = buff.BChar;
            if (buff.DestroyBuff || enemy == null || enemy.IsDead || enemy.Info == null || enemy.Info.Ally)
            {
                buff.DropView();
                return;
            }
            if (buff.MarkView != null)
            {
                return;
            }
            if (enemy.UI == null || enemy.UI.CharImage == null)
            {
                return;
            }
            Sprite icon = Load();
            if (icon == null)
            {
                return;
            }
            GameObject go = new GameObject("RienMark", typeof(RectTransform));
            Canvas canvas = MarkCanvas(enemy);
            if (canvas == null)
            {
                Object.Destroy(go);
                return;
            }
            go.transform.SetParent(canvas.transform, false);
            Image image = go.AddComponent<Image>();
            image.sprite = icon;
            image.color = new Color(1f, 1f, 1f, Alpha);
            image.raycastTarget = false;
            image.preserveAspect = true;
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            RienEnemyMark view = go.AddComponent<RienEnemyMark>();
            view.Bind(buff, canvas, rect);
            buff.MarkView = view;
        }

        private static Canvas MarkCanvas(BattleChar enemy)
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

        private static Sprite Load()
        {
            if (sprite != null || tried)
            {
                return sprite;
            }
            var mod = ModManager.getModInfo("Rien");
            if (mod == null || mod.assetInfo == null)
            {
                return null;
            }
            tried = true;
            string key = mod.assetInfo.ImageFromFile(FileName);
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            Sprite loaded = AddressableLoadManager.LoadAsyncCompletion<Sprite>(key, 0);
            if (loaded == null)
            {
                return null;
            }
            try
            {
                sprite = Sprite.Create(loaded.texture, loaded.rect, new Vector2(0.5f, 0.5f), loaded.pixelsPerUnit);
            }
            catch
            {
                sprite = loaded;
            }
            return sprite;
        }
    }

    /// <summary>
    /// 印记盖在手牌技能名的正中。
    /// </summary>
    public class RienSkillMark : MonoBehaviour
    {
        public SkillButton Button;
        private RectTransform rect;

        public void Bind(SkillButton button)
        {
            this.Button = button;
            this.rect = this.GetComponent<RectTransform>();
            this.rect.anchorMin = new Vector2(0.5f, 0.5f);
            this.rect.anchorMax = new Vector2(0.5f, 0.5f);
            this.rect.pivot = new Vector2(0.5f, 0.5f);
            this.Place();
        }

        private void LateUpdate()
        {
            this.Place();
        }

        private void Place()
        {
            if (this.rect == null || this.Button == null || this.Button.Name == null)
            {
                return;
            }
            RectTransform name = this.Button.Name.rectTransform;
            this.rect.position = name.TransformPoint(name.rect.center);
            this.rect.SetAsLastSibling();
            this.RaiseAboveText();
            RectTransform row = this.Button.transform as RectTransform;
            float size = row != null ? row.rect.height * 0.86f : name.rect.height;
            if (size < 12f)
            {
                size = 36f;
            }
            this.rect.sizeDelta = new Vector2(size, size);
        }

        /// <summary>
        /// 技能名是文字，普通图片会被盖住。单独抬一层画在文字上面。
        /// </summary>
        private void RaiseAboveText()
        {
            Canvas parent = this.Button.GetComponentInParent<Canvas>();
            Canvas overlay = this.GetComponent<Canvas>();
            if (overlay == null)
            {
                overlay = this.gameObject.AddComponent<Canvas>();
            }
            overlay.overrideSorting = true;
            if (parent != null)
            {
                overlay.sortingLayerID = parent.sortingLayerID;
                overlay.sortingOrder = parent.sortingOrder + 5;
            }
        }
    }

    /// <summary>
    /// 印记画在敌人立绘中心，盖过立绘着色器。
    /// </summary>
    public class RienEnemyMark : MonoBehaviour
    {
        private B_Rien_Target buff;
        private Canvas canvas;
        private RectTransform rect;

        public void Bind(B_Rien_Target buff, Canvas canvas, RectTransform rect)
        {
            this.buff = buff;
            this.canvas = canvas;
            this.rect = rect;
            this.Place();
        }

        private void LateUpdate()
        {
            if (this.buff == null || this.buff.DestroyBuff || this.buff.BChar == null || this.buff.BChar.IsDead)
            {
                Object.Destroy(this.gameObject);
                return;
            }
            this.Place();
        }

        private void Place()
        {
            BattleChar enemy = this.buff != null ? this.buff.BChar : null;
            if (this.rect == null || this.canvas == null || enemy == null || enemy.UI == null || enemy.UI.CharImage == null)
            {
                return;
            }
            SpriteRenderer body = enemy.UI.CharImage.GetComponent<SpriteRenderer>();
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
}
