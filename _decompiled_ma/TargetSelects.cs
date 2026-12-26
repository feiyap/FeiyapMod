using System.Collections.Generic;
using UnityEngine;

public class TargetSelects : MonoBehaviour
{
	public GameObject _TargetSelect;

	public GameObject _TargetSelect3D;

	public GameObject _SkillTargetSelect;

	public GameObject _ControlTarget;

	public static GameObject TargetSelect3D;

	public static GameObject ThisObject;

	public static GameObject TargetSelect;

	public static GameObject SkillTargetObject;

	public static GameObject ControlTarget;

	public static TargetSelect OneSelect;

	public static List<TargetSelect> MultySelect = new List<TargetSelect>();

	public static List<GameObject> ControlTargets = new List<GameObject>();

	private void Start()
	{
		TargetSelect = _TargetSelect;
		ThisObject = base.gameObject;
		TargetSelect3D = _TargetSelect3D;
		ControlTarget = _ControlTarget;
		SkillTargetObject = _SkillTargetSelect;
	}

	private void Update()
	{
		if (ThisObject == null)
		{
			ThisObject = base.gameObject;
		}
	}

	public static void OneSkillTarget(SkillButton Target)
	{
		Clear();
		OneSelect = Object.Instantiate(SkillTargetObject).GetComponent<TargetSelect>();
		OneSelect.gameObject.transform.SetParent(ThisObject.transform);
		Misc.UIInit(OneSelect.gameObject);
		OneSelect.Init(Target.TargetPos.position, Ally: true, Target);
	}

	public static void ControlTargetClear()
	{
		int num;
		for (num = 0; num < ControlTargets.Count; num++)
		{
			Object.Destroy(ControlTargets[num]);
			ControlTargets[num] = null;
			ControlTargets.RemoveAt(num);
			num--;
		}
	}

	public static void ControlOneTarget(BattleChar Target)
	{
		GameObject gameObject = Object.Instantiate(ControlTarget);
		if (Target.Info.Ally)
		{
			gameObject.transform.SetParent(ThisObject.transform);
		}
		else
		{
			gameObject.transform.SetParent(TargetSelect3D.transform);
		}
		Misc.UIInit(gameObject);
		gameObject.transform.position = Target.GetTopPos();
		ControlTargets.Add(gameObject);
	}

	public static void OneTarget(BattleChar Target)
	{
		Clear();
		OneSelect = Object.Instantiate(TargetSelect).GetComponent<TargetSelect>();
		if (Target.Info.Ally)
		{
			OneSelect.gameObject.transform.SetParent(ThisObject.transform);
		}
		else
		{
			OneSelect.gameObject.transform.SetParent(TargetSelect3D.transform);
		}
		Misc.UIInit(OneSelect.gameObject);
		OneSelect.Init(Target.GetTopPos(), Target.Info.Ally, Target);
	}

	public static void FieldTarget(AllyWindow Target)
	{
		Clear();
		OneSelect = Object.Instantiate(TargetSelect).GetComponent<TargetSelect>();
		OneSelect.gameObject.transform.SetParent(ThisObject.transform);
		Misc.UIInit(OneSelect.gameObject);
		OneSelect.Init(new Vector3(Target.transform.position.x, Target.transform.position.y + 0.5f, 0f), Target.Info.Ally, Target);
		Target.PointerEnter();
	}

	public static void ItemTarget(ItemObject Target)
	{
		Clear();
		OneSelect = Object.Instantiate(TargetSelect).GetComponent<TargetSelect>();
		OneSelect.gameObject.transform.SetParent(ThisObject.transform);
		Misc.UIInit(OneSelect.gameObject);
		OneSelect.Init(new Vector3(Target.transform.position.x, Target.transform.position.y + 0.5f, 0f), Ally: true, Target);
	}

	public static void MultySkillTarget()
	{
		Clear();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			MultySelect.Add(Object.Instantiate(SkillTargetObject).GetComponent<TargetSelect>());
			MultySelect[i].gameObject.transform.SetParent(ThisObject.transform);
			Misc.UIInit(MultySelect[i].gameObject);
			MultySelect[i].Init(BattleSystem.instance.AllyTeam.Skills[i].MyButton.TargetPos.position, Ally: true, null);
			if (i == 0)
			{
				MultySelect[0].MainScript = BattleSystem.instance.AllyTeam.Skills[i].MyButton;
			}
		}
	}

	public static void MultyTarget(List<BattleChar> targets)
	{
		Clear();
		for (int i = 0; i < targets.Count; i++)
		{
			if (targets[i].Info.Ally)
			{
				if (!targets[i].GetStat.Vanish)
				{
					MultySelect.Add(Object.Instantiate(TargetSelect).GetComponent<TargetSelect>());
					MultySelect[i].gameObject.transform.SetParent(ThisObject.transform);
					Misc.UIInit(MultySelect[i].gameObject);
					MultySelect[i].Init(targets[i].GetTopPos(), Ally: true, null);
					if (i == 0)
					{
						MultySelect[i].MainScript = targets[i];
					}
				}
			}
			else if (!targets[i].GetStat.Vanish)
			{
				MultySelect.Add(Object.Instantiate(TargetSelect).GetComponent<TargetSelect>());
				MultySelect[i].gameObject.transform.SetParent(TargetSelect3D.transform);
				Misc.UIInit(MultySelect[i].gameObject);
				MultySelect[i].Init(targets[i].GetTopPos(), Ally: true, null);
				if (i == 0)
				{
					MultySelect[i].MainScript = targets[i];
				}
			}
		}
	}

	public static void MultyTarget()
	{
		Clear();
		for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
		{
			if (!BattleSystem.instance.AllyList[i].GetStat.Vanish)
			{
				MultySelect.Add(Object.Instantiate(TargetSelect).GetComponent<TargetSelect>());
				MultySelect[i].gameObject.transform.SetParent(ThisObject.transform);
				Misc.UIInit(MultySelect[i].gameObject);
				MultySelect[i].Init(BattleSystem.instance.AllyList[i].GetTopPos(), Ally: true, null);
				if (i == 0)
				{
					MultySelect[i].MainScript = BattleSystem.instance.AllyList[i];
				}
			}
		}
		for (int j = 0; j < BattleSystem.instance.EnemyList.Count; j++)
		{
			if (!BattleSystem.instance.EnemyList[j].GetStat.Vanish)
			{
				MultySelect.Add(Object.Instantiate(TargetSelect).GetComponent<TargetSelect>());
				MultySelect[j].gameObject.transform.SetParent(TargetSelect3D.transform);
				Misc.UIInit(MultySelect[j].gameObject);
				MultySelect[j].Init(BattleSystem.instance.EnemyList[j].GetTopPos(), Ally: true, null);
				if (j == 0)
				{
					MultySelect[j].MainScript = BattleSystem.instance.EnemyList[j];
				}
			}
		}
	}

	public static void MultyTarget(bool ally)
	{
		Clear();
		if (ally)
		{
			for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
			{
				MultySelect.Add(Object.Instantiate(TargetSelect).GetComponent<TargetSelect>());
				if (!BattleSystem.instance.AllyList[i].GetStat.Vanish)
				{
					MultySelect[i].gameObject.transform.SetParent(ThisObject.transform);
					Misc.UIInit(MultySelect[i].gameObject);
					MultySelect[i].Init(BattleSystem.instance.AllyList[i].GetTopPos(), ally, null);
					if (i == 0)
					{
						MultySelect[i].MainScript = BattleSystem.instance.AllyList[i];
					}
				}
			}
			return;
		}
		for (int j = 0; j < BattleSystem.instance.EnemyList.Count; j++)
		{
			MultySelect.Add(Object.Instantiate(TargetSelect).GetComponent<TargetSelect>());
			if (!BattleSystem.instance.EnemyList[j].GetStat.Vanish)
			{
				MultySelect[j].gameObject.transform.SetParent(TargetSelect3D.transform);
				Misc.UIInit(MultySelect[j].gameObject);
				MultySelect[j].Init(BattleSystem.instance.EnemyList[j].GetTopPos(), ally, null);
				if (j == 0)
				{
					MultySelect[j].MainScript = BattleSystem.instance.EnemyList[j];
				}
			}
		}
	}

	public static void Clear(bool Refresh = true)
	{
		if (Refresh && GamepadManager.TypeExist(typeof(TargetSelect)))
		{
			new List<PadLayout>();
			GamepadManager.Remove(GamepadManager.FindWithLayoutType(typeof(TargetSelect)));
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = true;
			}
		}
		if (OneSelect != null)
		{
			Object.Destroy(OneSelect.gameObject);
			OneSelect = null;
		}
		int num;
		for (num = 0; num < MultySelect.Count; num++)
		{
			if (MultySelect[num] != null)
			{
				Object.Destroy(MultySelect[num].gameObject);
				MultySelect[num] = null;
			}
			MultySelect.RemoveAt(num);
			num--;
		}
		if (ThisObject != null)
		{
			ChildClear.Clear(ThisObject.transform);
		}
		if (TargetSelect3D != null)
		{
			ChildClear.Clear(TargetSelect3D.transform);
		}
	}
}
