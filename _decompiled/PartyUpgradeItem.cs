using UnityEngine;
using UnityEngine.UI;

public class PartyUpgradeItem : MonoBehaviour
{
	public Text UpgradeText;

	public Text UpgradeCost;

	public GameObject UpgradeButton;

	public GameObject PassiveUnlock;

	public int MyNum;

	public int Cost;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Click()
	{
		if (Cost <= PlayData.Soul)
		{
			PlayData.Soul -= Cost;
			switch (MyNum)
			{
			case 0:
				PlayData.TSavedata.SoulUpgrade.SPD++;
				break;
			case 1:
				PlayData.TSavedata.SoulUpgrade.AP++;
				break;
			case 2:
				PlayData.TSavedata.SoulUpgrade.SkillDraw++;
				break;
			case 3:
				PlayData.TSavedata.SoulUpgrade.SkillSlot++;
				break;
			}
			Init(MyNum);
		}
	}

	public void Init(int Num)
	{
		MyNum = Num;
		switch (Num)
		{
		case 0:
			UpgradeText.text = ": " + PlayData.TSavedata.SoulUpgrade.SPD;
			Cost = (int)(3f * Mathf.Pow(2f, PlayData.TSavedata.SoulUpgrade.SPD));
			break;
		case 1:
			UpgradeText.text = " : " + PlayData.TSavedata.SoulUpgrade.AP;
			Cost = (int)(5f * Mathf.Pow(2f, PlayData.TSavedata.SoulUpgrade.AP));
			break;
		case 2:
			UpgradeText.text = " : " + 2;
			Cost = (int)(2f * Mathf.Pow(2f, PlayData.GetDraw));
			break;
		case 3:
			UpgradeText.text = " : " + PlayData.TSavedata.SoulUpgrade.SkillSlot;
			Cost = (int)(5f * Mathf.Pow(2f, PlayData.TSavedata.SoulUpgrade.SkillSlot));
			break;
		}
		UpgradeCost.text = Cost.ToString();
	}

	public void PointerEnter()
	{
		switch (MyNum)
		{
		case 0:
		{
			UpgradeText.text = " : " + PlayData.TSavedata.SoulUpgrade.SPD;
			Text upgradeText4 = UpgradeText;
			upgradeText4.text = upgradeText4.text + " -> " + (PlayData.TSavedata.SoulUpgrade.SPD + 1);
			break;
		}
		case 1:
		{
			UpgradeText.text = " : " + PlayData.TSavedata.SoulUpgrade.AP;
			Text upgradeText3 = UpgradeText;
			upgradeText3.text = upgradeText3.text + " -> " + (PlayData.TSavedata.SoulUpgrade.AP + 1);
			break;
		}
		case 2:
		{
			UpgradeText.text = " : " + PlayData.TSavedata.SoulUpgrade.SkillDraw;
			Text upgradeText2 = UpgradeText;
			upgradeText2.text = upgradeText2.text + " -> " + (PlayData.TSavedata.SoulUpgrade.SkillDraw + 1);
			break;
		}
		case 3:
		{
			UpgradeText.text = " : " + PlayData.TSavedata.SoulUpgrade.SkillSlot;
			Text upgradeText = UpgradeText;
			upgradeText.text = upgradeText.text + " -> " + (PlayData.TSavedata.SoulUpgrade.SkillSlot + 1);
			break;
		}
		}
		UpgradeCost.text = Cost.ToString();
	}

	public void PointerExit()
	{
		Init(MyNum);
	}
}
