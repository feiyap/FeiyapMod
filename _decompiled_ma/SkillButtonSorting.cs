using System.Collections.Generic;
using UnityEngine;

public class SkillButtonSorting : MonoBehaviour
{
	private bool sort = true;

	public List<Canvas> MyCanvas;

	public SkillButton sb;

	private void Start()
	{
	}

	private void Update()
	{
		if (MyCanvas == null)
		{
			return;
		}
		if (sb.IsNowCasting)
		{
			if (!(sb != null) || !sb.IsNowCasting || !sort)
			{
				return;
			}
			sort = false;
			for (int i = 0; i < MyCanvas.Count; i++)
			{
				if (MyCanvas[i] != null)
				{
					MyCanvas[i].overrideSorting = false;
				}
			}
		}
		else if (UIManager.NowActiveUI != null && UIManager.NowActiveUI.tag == "BattleStop")
		{
			if (!sort)
			{
				return;
			}
			for (int j = 0; j < MyCanvas.Count; j++)
			{
				if (MyCanvas[j] != null)
				{
					MyCanvas[j].overrideSorting = false;
				}
				sort = false;
			}
		}
		else
		{
			if (sort)
			{
				return;
			}
			for (int k = 0; k < MyCanvas.Count; k++)
			{
				if (MyCanvas[k] != null)
				{
					MyCanvas[k].overrideSorting = true;
				}
				sort = true;
			}
		}
	}
}
