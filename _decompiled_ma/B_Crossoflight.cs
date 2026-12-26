using GameDataEditor;

public class B_Crossoflight : Buff
{
	public PassiveItemBase Main;

	private int num;

	public override void Init()
	{
		base.Init();
		LucySkillExBuff = Skill_Extended.DataToExtended("Ex_Crossoflight") as BuffSkillExHand;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (this != null && !DestroyBuff && Main != null && num >= 200)
		{
			Main.MyArkitemview.ShinyEffectAni.Play("ArkItemViewAniShiny");
			num = 0;
		}
		num++;
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || AddedSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || AddedSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || AddedSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			return true;
		}
		return false;
	}
}
