using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BuffObject : MonoBehaviour
{
	public Buff MyBuff;

	public Skill_Extended SkillEx;

	public Image Icon;

	public Image IconTimer;

	public Image Border;

	public Sprite BorderRed;

	public Sprite BorderDot;

	public Sprite BorderCC;

	public Sprite BorderWhite;

	public Text StackText;

	public bool fieldobject;

	public void OnPointerEnter()
	{
		if (MyBuff != null)
		{
			if (fieldobject)
			{
				ToolTipWindow.BuffToolTip(base.transform, MyBuff, 0, 1);
			}
			else
			{
				ToolTipWindow.BuffToolTip(base.transform, MyBuff);
			}
		}
		if (SkillEx != null)
		{
			string text = SkillEx.ExtendedName();
			string text2 = SkillEx.DescExtended(SkillEx.ExtendedDes());
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = "\n\n" + SkillEx.DescExtended(SkillEx.ExtendedDes());
			}
			ToolTipWindow.NewToolTip(base.transform, text + text2, 300, new Vector2(1f, 1f), new Vector2(1f, 1f), Vector2.zero);
		}
	}

	public void OnPointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
	}

	public void SkillExtendedIcon(Skill_Extended ex)
	{
		Icon.sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(ex.Data.IsIcon_Path, AddressableLoadManager.ManageType.Stage);
		if (ex.Data.Debuff)
		{
			Border.sprite = BorderRed;
		}
		else
		{
			base.transform.SetAsFirstSibling();
		}
		SkillEx = ex;
	}

	private void Start()
	{
		StartCoroutine(AniOffCo());
		Icon.raycastTarget = true;
	}

	private IEnumerator AniOffCo()
	{
		yield return new WaitForSeconds(1f);
		GetComponent<Animation>().enabled = false;
	}

	private void Update()
	{
		if (MyBuff != null)
		{
			if (MyBuff.StackNum >= 2)
			{
				StackText.text = MyBuff.StackNum.ToString();
			}
			else
			{
				StackText.text = "";
			}
		}
		else if (SkillEx != null)
		{
			if (SkillEx.BuffIconStackNum >= 1)
			{
				StackText.text = SkillEx.BuffIconStackNum.ToString();
			}
			else
			{
				StackText.text = "";
			}
		}
		else
		{
			StackText.text = "";
		}
	}
}
