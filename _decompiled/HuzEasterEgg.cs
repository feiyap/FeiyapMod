using System.Collections;
using GameDataEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class HuzEasterEgg : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private bool flag;

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!flag && BattleSystem.instance != null && BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == GDEItemKeys.Character_Queen) != null)
		{
			BattleChar battleChar = BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == GDEItemKeys.Character_Queen);
			battleChar.Heal(BattleSystem.instance.AllyTeam.DummyChar, 0, 10, 0);
			BattleSystem.DelayInput(Easter(battleChar));
			flag = true;
		}
	}

	public IEnumerator Easter(BattleChar PhoenixChar)
	{
		yield return BattleText.InstBattleTextAlly_Co(PhoenixChar, PhoenixChar.Info.GetData.Text_Field_Potion_P[0], Event: true);
		yield return new WaitForSecondsRealtime(1f);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
