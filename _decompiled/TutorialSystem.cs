using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSystem : MonoBehaviour
{
	public static TutorialSystem inst;

	public List<Tutorial> Tutorials;

	private void Start()
	{
		if (inst == null)
		{
			inst = this;
			Object.DontDestroyOnLoad(this);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	public static void TutorialFlag(int TutorialNum)
	{
		if (!PlayData.StoryPart && (!(BattleSystem.instance != null) || !BattleSystem.instance.NoTutorial) && !SaveManager.NowData.TutorialFlags[TutorialNum] && !SaveManager.savemanager._DebugMode)
		{
			SaveManager.NowData.TutorialFlags[TutorialNum] = true;
			if (BattleSystem.instance != null)
			{
				UIManager.InstantiateActiveAddressable(UIManager.inst.AR_TutorialUI, AddressableLoadManager.ManageType.Stage).GetComponent<TutorialObject>().Init(inst.Tutorials[TutorialNum], TutorialNum);
			}
			else
			{
				FieldSystem.DelayInput(inst.DelayOut(TutorialNum));
			}
		}
	}

	public IEnumerator DelayOut(int TutorialNum)
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_TutorialUI, AddressableLoadManager.ManageType.Stage).GetComponent<TutorialObject>().Init(inst.Tutorials[TutorialNum], TutorialNum);
		yield return null;
	}

	private void Update()
	{
	}
}
