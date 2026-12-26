using System.Collections;
using System.Collections.Generic;
using Dialogical;
using UnityEngine;

public class BattleDialogue_Sample : MonoBehaviour
{
	public List<DialogueTree> MDialogues = new List<DialogueTree>();

	public Dialogue MainDial;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void DialoguePlay(int Num)
	{
		MainDial.tree = MDialogues[Num];
		MainDial.Activate();
	}

	public void BattleEnd()
	{
		BattleSystem.DelayInputAfter(Battleend());
	}

	public IEnumerator Battleend()
	{
		yield return new WaitForSecondsRealtime(2f);
		BattleSystem.instance.BattleEnd();
	}
}
