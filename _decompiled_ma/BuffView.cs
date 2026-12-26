using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffView : MonoBehaviour
{
	public bool Ally;

	public Buff buff;

	public Image Icon;

	public Text Add;

	public Text Name;

	public TextMeshProUGUI TMP_Add;

	public TextMeshProUGUI TMP_Name;

	public Image BuffEffectIcon;

	public Image Border;

	public Sprite BorderRed;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SelfDestroy()
	{
		Object.Destroy(base.gameObject);
	}

	public void InputBuff(Buff AddBuff, bool isally, bool add, bool resis = false)
	{
		buff = AddBuff;
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		base.transform.localRotation = Quaternion.identity;
		if (!string.IsNullOrEmpty(AddBuff.BuffData.Icon_Path))
		{
			Icon.sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(AddBuff.BuffData.Icon_Path, AddressableLoadManager.ManageType.Stage);
			BuffEffectIcon.sprite = Icon.sprite;
		}
		if (AddBuff.BE == null && !resis && (bool)TMP_Add)
		{
			BuffEffectIcon.gameObject.SetActive(value: true);
		}
		if (add)
		{
			TMP_Add.text = "+";
		}
		else
		{
			TMP_Add.text = "-";
		}
		if (resis)
		{
			TMP_Add.text = "";
		}
		TMP_Name.text = AddBuff.BuffData.Name;
		TMP_Name.text = AddBuff.NameExtended(TMP_Name.text);
		if (resis)
		{
			TextMeshProUGUI tMP_Name = TMP_Name;
			tMP_Name.text = tMP_Name.text + " " + ScriptLocalization.UI_Battle.DebuffResist;
			MasterAudio.PlaySound("SE_Resis");
		}
		if (AddBuff.BuffData.Debuff)
		{
			Border.sprite = BorderRed;
			BuffEffectIcon.color = new Color(1f, 0.35f, 0.35f);
			if (!resis)
			{
				if (AddBuff.BuffData.BuffSoundEffect == null || AddBuff.BuffData.BuffSoundEffect == "")
				{
					if (AddBuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
					{
						MasterAudio.PlaySound("SE_Debuff_DebuffNomal");
					}
					if (AddBuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
					{
						MasterAudio.PlaySound("SE_AcidEffect");
					}
					if (AddBuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
					{
						MasterAudio.PlaySound("SE_Debuff_Impact");
					}
					if (AddBuff.BuffData.Key == GDEItemKeys.Buff_B_Neardeath)
					{
						MasterAudio.PlaySound("NearDeath");
					}
				}
				else
				{
					MasterAudio.PlaySound(AddBuff.BuffData.BuffSoundEffect);
				}
			}
		}
		else if (AddBuff.BuffData.BuffSoundEffect == null || AddBuff.BuffData.BuffSoundEffect == "")
		{
			MasterAudio.PlaySound("SE_Buff_Nomal");
		}
		else
		{
			MasterAudio.PlaySound(AddBuff.BuffData.BuffSoundEffect);
		}
		if (!isally)
		{
			base.transform.SetParent(GameObject.FindGameObjectWithTag("3DUICanvas").transform);
			base.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		base.gameObject.SetActive(value: false);
	}

	public void TagDelete()
	{
		base.gameObject.tag = "Untagged";
	}
}
