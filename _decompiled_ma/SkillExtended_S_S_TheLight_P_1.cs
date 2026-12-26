using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_S_S_TheLight_P_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BChar.BuffFind(GDEItemKeys.Buff_TheLight_P_0))
		{
			Targets[0].BuffAdd(GDEItemKeys.Buff_TheLight_P_0, BChar);
		}
		BChar.BuffRemove(GDEItemKeys.Buff_TheLight_P_0, ForceRemove: true);
		BattleSystem.DelayInputAfter(AfterText());
	}

	public IEnumerator AfterText()
	{
		if (GDEItemKeys.Character_Azar == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Azar).Name));
		}
		if (GDEItemKeys.Character_Lian == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Lian).Name));
		}
		if (GDEItemKeys.Character_Hein == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Hein).Name));
		}
		if (GDEItemKeys.Character_Joey == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Joey).Name));
		}
		if (GDEItemKeys.Character_MissChain == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Miss).Name));
		}
		if (GDEItemKeys.Character_Phoenix == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Phoenix).Name));
		}
		if (GDEItemKeys.Character_Priest == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Pressel).Name));
		}
		if (GDEItemKeys.Character_Prime == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Iron).Name));
		}
		if (GDEItemKeys.Character_ShadowPriest == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Charon).Name));
		}
		if (GDEItemKeys.Character_SilverStein == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Silver).Name));
		}
		if (GDEItemKeys.Character_Sizz == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Sizz).Name));
		}
		if (GDEItemKeys.Character_Trisha == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Trisha).Name));
		}
		if (GDEItemKeys.Character_Queen == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Huz).Name));
		}
		if (GDEItemKeys.Character_Control == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLIght_Power_Control).Name));
		}
		if (GDEItemKeys.Character_Mement == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Mement).Name));
		}
		if (GDEItemKeys.Character_TW_Blue == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Blue).Name));
		}
		if (GDEItemKeys.Character_TW_Red == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Red).Name));
		}
		if (GDEItemKeys.Character_Ilya == BChar.Info.KeyData)
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_Power_Ilya).Name));
		}
		_ = GDEItemKeys.Character_Leryn == BChar.Info.KeyData;
		yield return null;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}
}
