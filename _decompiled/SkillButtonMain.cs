using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillButtonMain : MonoBehaviour
{
	public ScrollRect MyScroll;

	public SkillButton Skillbutton;

	public SkillButton SkillbuttonBig;

	public SmoothMove smoothmove;

	public TextMeshProUGUI SkillNum;

	public GameObject Trashbutton;

	private void Start()
	{
		Transform parent = base.transform;
		for (int i = 0; i < 3; i++)
		{
			if (parent.parent.GetComponent<ScrollRect>() != null)
			{
				MyScroll = parent.parent.GetComponent<ScrollRect>();
				break;
			}
			parent = parent.parent;
		}
		Skillbutton.MainButton = this;
		if (SkillbuttonBig != null)
		{
			SkillbuttonBig.MainButton = this;
		}
	}

	private void Update()
	{
	}

	public void Waste()
	{
		Skillbutton.WasteAfter();
	}
}
