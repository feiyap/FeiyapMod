using I2.Loc;
using UnityEngine.EventSystems;

public class DeckNumTooltip : SimpleTooltip
{
	private void Start()
	{
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		TooltipString = string.Format(ScriptLocalization.UI_Battle_Tooltip.DeckNum, BattleSystem.instance.AllyTeam.Skills_Deck.Count, BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count);
		base.OnPointerEnter(eventData);
	}
}
