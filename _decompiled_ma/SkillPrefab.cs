using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillPrefab : MonoBehaviour
{
	public SKillCollection Main;

	public GDESkillData Data;

	public GDEVFXSkillData vData;

	public Image Crystal;

	public GameObject Effect;

	public TextMeshProUGUI MPNum;

	public Image SkillImage;

	public TextMeshProUGUI SkillName;

	public Image SkillClassImage;

	public Image SkillTargetImage;

	public TextMeshProUGUI SkillTargetText;

	public GameObject LucyFace;

	public int ClassNum;

	public int Index;

	public int CharIndex;

	[HideInInspector]
	public string CharKey;

	public bool IsUnknown;

	public bool IsCurse;

	public bool IsPlusSkill;

	[SerializeField]
	private CanvasGroup Group;

	public bool IsEmpty;

	public void ToolTipShow()
	{
		if (!IsUnknown && !IsEmpty)
		{
			Main.OnPointerEnter(base.transform, Index, this);
			base.transform.localScale = new Vector3(1.05f, 1.05f, 1.05f);
		}
	}

	public void ToolTipDestroy()
	{
		ToolTipWindow.ToolTipDestroy();
		base.transform.localScale = Vector3.one;
	}

	public void SkillViewOn()
	{
		if (!IsUnknown && !IsEmpty)
		{
			Main.OnPointerClick(Data, Index, this);
			base.transform.localScale = Vector3.one;
		}
	}

	private void Update()
	{
		if (IsEmpty)
		{
			Group.alpha = 0f;
		}
	}
}
