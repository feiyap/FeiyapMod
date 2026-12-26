using I2.Loc;
using UnityEngine;

public class EnemyUI : MonoBehaviour
{
	public BattleEnemy MainScript;

	public EnemyCustom custom;

	public bool custompos;

	public Animator UIAni;

	public SimpleTooltip tooltip;

	private string ActcountLang;

	private void Start()
	{
		ActcountLang = ScriptLocalization.UI_Battle_Tooltip.EnemyActCount;
		custom.UI.transform.SetParent(custom.UI.transform.parent.parent.parent);
	}

	private void Update()
	{
		if (base.transform != null && custom != null)
		{
			base.transform.position = custom.UI.transform.position;
			tooltip.TooltipString = string.Format(ActcountLang, MainScript.FastCastSpeed);
		}
	}

	public void Init(BattleEnemy Main)
	{
		MainScript = Main;
	}
}
