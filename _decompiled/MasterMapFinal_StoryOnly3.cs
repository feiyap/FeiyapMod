using System.Linq;
using UnityEngine;

public class MasterMapFinal_StoryOnly3 : MonoBehaviour
{
	public Dialogue MainDialogue;

	private void Start()
	{
		UIManager.FieldUIOff();
		MainDialogue.Activate();
		FieldSystem.instance.Player.SetActive(value: false);
		if (!FieldSystem.instance.OffOnBattle.Any((GameObject v) => v.name == "Player"))
		{
			FieldSystem.instance.OffOnBattle.Add(FieldSystem.instance.Playercontrol.gameObject);
		}
		if (PlayData.TSavedata.IsReplay)
		{
			UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		}
		UIManager.inst.CallSkipNotice(1.5f);
	}

	private void Update()
	{
	}

	public void TrueEndingCradit()
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_TrueendCreditsUI, AddressableLoadManager.ManageType.Stage);
	}
}
