namespace DiffcultSystem
{
    /// <summary>
    /// 鬼祟玲珑：露西技能法力值固定为 0。
    /// </summary>
    public class SE_Sly_0 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.NotCount = false;
            // 足够大的负修正，把最终费用压到 0
            this.APChange = -99;
        }
    }
}
