using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Result_CharInfoV2 : MonoBehaviour
{
	public Transform FaceAlign;

	public InventoryManager MyInven;

	public Image FixedSkillImage;

	public Transform SkillAlign;

	public Result_FixedSkill FixedSkill;

	public TextMeshProUGUI LevelText;

	public TextMeshProUGUI NameText;

	public GameObject On;

	public GameObject Off;

	public Transform MPAlignV2;

	public List<GameObject> LucyObjects;

	public List<GameObject> CharObjects;

	public ScrollRect scroll;

	public void ScrollUp()
	{
		scroll.verticalScrollbar.value += 0.3f;
	}

	public void ScrollDown()
	{
		scroll.verticalScrollbar.value += -0.3f;
	}
}
