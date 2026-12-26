using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonsterPrefab : MonoBehaviour
{
	public TextMeshProUGUI MonsterName;

	public GameObject Line;

	public Image MonsterImage;

	public Image BG;

	public GameObject BossEffect;

	public Sprite BossLine;

	public GameObject Lock;

	public bool Found = true;

	public GDEEnemyData MyData;

	public int Index;

	public int IsBoss;

	private Animator thisani;

	public void IllustClick()
	{
		if (Found)
		{
			base.transform.parent.parent.GetComponent<MonsterCollection>().MonsterInfoOn(Index);
		}
	}

	public void MouseOver()
	{
		if (Found)
		{
			if (thisani == null)
			{
				thisani = GetComponent<Animator>();
			}
			if (thisani.isActiveAndEnabled)
			{
				thisani.Play("PrefabMouseOver");
			}
			Line.GetComponent<Image>().color = Color.gray;
			Line.GetComponent<_2dxFX_Shiny_Reflect>().enabled = true;
		}
	}

	public void MouseExit()
	{
		if (Found)
		{
			if (thisani == null)
			{
				thisani = GetComponent<Animator>();
			}
			if (thisani.isActiveAndEnabled)
			{
				thisani.Play("PrefabMouseExit");
			}
			Line.GetComponent<Image>().color = Color.white;
			Line.GetComponent<_2dxFX_Shiny_Reflect>().enabled = false;
		}
	}
}
