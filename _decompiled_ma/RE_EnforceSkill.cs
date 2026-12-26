using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class RE_EnforceSkill : RandomEventBaseScript
{
	public bool Weaked;

	public override void UseButton1()
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (Character item in PlayData.TSavedata.Party)
		{
			foreach (CharInfoSkillData skillData in item.SkillDatas)
			{
				if (skillData.SKillExtended == null && skillData.SkillInfo.Category.Key != GDEItemKeys.SkillCategory_DefultSkill)
				{
					list.Add(skillData.SkillInfo);
				}
			}
		}
		if (list.Count >= 1)
		{
			if (!Weaked && RandomManager.RandomPer(MainData.Key, 100, 50))
			{
				UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(_Weak: true);
				ChangeDesc(MyUI.MainEventData.OrderStrings[1], buttonoff: false);
				ButtonTextChange(0, MyUI.MainEventData.OrderStrings[0]);
				Weaked = true;
			}
			else
			{
				UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(_Weak: false);
				ChangeDesc(base.Orderstrings[2], buttonoff: true);
				EventDisable();
			}
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedSkill);
		}
	}
}
