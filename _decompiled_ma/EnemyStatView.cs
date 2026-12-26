using I2.Loc;
using TMPro;
using UnityEngine;

public class EnemyStatView : MonoBehaviour
{
	public TextMeshProUGUI Name;

	public TextMeshProUGUI Stat1;

	public TextMeshProUGUI Stat2;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ViewUpdate(BattleEnemy enemy)
	{
		Stat1.text = "";
		if (enemy.GetStat.def != 0f)
		{
			Stat1.text += string.Format(ScriptLocalization.System_StatDesc.def, enemy.GetStat.def);
		}
		if (enemy.GetStat.DMGTaken != 0f)
		{
			if (Stat1.text != "")
			{
				Stat1.text += "\n";
			}
			Stat1.text += string.Format(ScriptLocalization.System_StatDesc.DMGTaken, (int)enemy.GetStat.DMGTaken);
		}
		if (enemy.GetStat.dod != 0f)
		{
			if (Stat1.text != "")
			{
				Stat1.text += "\n";
			}
			Stat1.text += string.Format(ScriptLocalization.System_StatDesc.dod, (int)enemy.GetStat.dod);
		}
		Stat2.text = string.Format(ScriptLocalization.UI_CharInfo.Resist_Debuff, enemy.GetStat.RES_DEBUFF) + "\n" + string.Format(ScriptLocalization.UI_CharInfo.Resist_CC, enemy.GetStat.RES_CC) + "\n" + string.Format(ScriptLocalization.UI_CharInfo.Resist_DOT, enemy.GetStat.RES_DOT);
		Name.text = enemy.Info.Name;
		base.gameObject.SetActive(value: true);
	}

	public void deleteView()
	{
		base.gameObject.SetActive(value: false);
	}
}
