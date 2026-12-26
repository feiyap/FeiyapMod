using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_Sizz_12 : SizzSkill
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (CharacterSkinData.SkinCheck(GDEItemKeys.Character_Sizz, checkOriginSkin: true) && MySkill.Master.Info.KeyData == GDEItemKeys.Character_Sizz)
		{
			AddressableLoadManager.Instantiate(SkillD.MySkill.Particle_Path, AddressableLoadManager.ManageType.Character);
		}
		BattleSystem.DelayInput(Effect());
	}

	public IEnumerator Effect()
	{
		BChar.MyTeam.AP = BChar.MyTeam.MAXAP;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			aliveChar.Overload = 0;
		}
		BattleSystem.instance.AllyTeam.LucyChar.Overload = 0;
		if (base.ReturnBuff != null)
		{
			BChar.MyTeam.Draw(base.ReturnBuff.Stack);
			base.ReturnBuff.SelfDestroy();
		}
		yield return null;
	}
}
