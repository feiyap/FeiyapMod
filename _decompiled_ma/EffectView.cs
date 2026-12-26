using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EffectView : MonoBehaviour
{
	public float XRand;

	private float Timer;

	public Text MyText;

	public bool Ally;

	public Font DamageFont;

	public Font HealFont;

	public Font TextFont;

	public Font CritDamageFont;

	public Font CritHealFont;

	public Font PainDamageFont;

	public Text CriText;

	public Image CriImage;

	public Sprite CritDamageSprite;

	public Sprite CritPainDamageSprite;

	public GameObject PainDamageIcon;

	public TextMeshProUGUI Text2;

	private bool destroyenable;

	private void Awake()
	{
		Timer = 3f;
	}

	private void Start()
	{
	}

	public void init(bool isally)
	{
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		base.transform.localRotation = Quaternion.identity;
		MyText = base.transform.Find("Text").GetComponent<Text>();
		MyText.font = DamageFont;
		Ally = isally;
		if (!isally)
		{
			base.transform.SetParent(GameObject.FindGameObjectWithTag("3DUICanvas").transform);
			base.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public void InputDamage(int Dmg, bool Cri, bool ally, bool Pain)
	{
		init(ally);
		MyText.text = Dmg.ToString();
		XRand = Random.Range(-15f, 15f);
		MyText.transform.localPosition = new Vector3(0f, 0f, 0f);
		if (Cri && !Pain)
		{
			GetComponent<Animator>().Play("Effect_Critical");
			MyText.font = CritDamageFont;
			CriImage.gameObject.SetActive(value: true);
			CriImage.sprite = CritDamageSprite;
			CriText.enabled = true;
		}
		if (Pain && !Cri)
		{
			GetComponent<Animator>().Play("Effect_Damage");
			MyText.font = PainDamageFont;
		}
		if (Cri && Pain)
		{
			GetComponent<Animator>().Play("Effect_Critical");
			MyText.font = PainDamageFont;
			CriImage.gameObject.SetActive(value: true);
			CriImage.sprite = CritPainDamageSprite;
			PainDamageIcon.SetActive(value: true);
		}
		else
		{
			GetComponent<Animator>().Play("Effect_Damage");
		}
		TagDelete();
	}

	public void SelfDestroy()
	{
		Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		if (!destroyenable)
		{
			destroyenable = true;
			Object.Destroy(base.gameObject, Timer);
		}
		base.transform.Find("Text").Translate(XRand / 1000f, 0f, 0f);
	}

	public void TagDelete()
	{
		base.gameObject.tag = "Untagged";
	}

	public void HeldOut(bool ally)
	{
		init(ally);
		MyText.font = TextFont;
		GetComponent<Animator>().Play("Effect_HeldOut");
		MyText.fontSize = 50;
		MyText.text = ScriptLocalization.UI_Battle.Endure;
		TagDelete();
	}

	public void TextOut(bool ally, string Textt)
	{
		init(ally);
		GetComponent<Animator>().Play("Effect_TextOut");
		Text2.text = Textt;
		TagDelete();
	}

	public static void SimpleTextout(Vector3 Pos, string Text, bool Localposition, float Size = 1f, bool UI3d = false, float speed = 1f)
	{
		GameObject gameObject = Misc.UIInstAddressable(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_EffectView).Gameobject_Path, AddressableLoadManager.ManageType.None);
		if (Localposition)
		{
			gameObject.transform.localPosition = Pos;
		}
		else
		{
			gameObject.transform.position = Pos;
		}
		gameObject.GetComponent<EffectView>().TextOut(!UI3d, Text);
		gameObject.GetComponent<Animator>().speed = speed;
		gameObject.transform.localScale = new Vector3(Size, Size);
	}

	public static void SimpleTextout(Transform tr, string Text, float Size = 1f, bool UI3d = false, float speed = 1f)
	{
		GameObject obj = Misc.UIInstAddressable(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_EffectView).Gameobject_Path, tr, AddressableLoadManager.ManageType.None);
		obj.transform.SetParent(UIManager.inst.MainCanvas.transform);
		obj.GetComponent<EffectView>().TextOut(!UI3d, Text);
		obj.GetComponent<Animator>().speed = speed;
		obj.transform.localScale = new Vector3(Size, Size);
	}

	public void Dodge(bool ally)
	{
		init(ally);
		MyText.font = TextFont;
		GetComponent<Animator>().Play("Effect_HeldOut");
		MyText.fontSize = 50;
		MyText.text = ScriptLocalization.UI_Battle.Dodged;
		TagDelete();
	}

	public void Heal(int HealNum, bool cri, bool ally)
	{
		init(ally);
		MyText.font = HealFont;
		MyText.text = HealNum.ToString();
		if (cri)
		{
			CriText.enabled = true;
			MyText.font = CritHealFont;
		}
		GetComponent<Animator>().Play("Effect_Heal");
		MasterAudio.PlaySound("SE_HealDOT");
	}

	public static void TextOutSimple(BattleChar Main, string Text)
	{
		GameObject gameObject = Misc.UIInst(Main.BattleInfo.EffectViewOb);
		if (Main.Info.Ally)
		{
			gameObject.transform.position = Main.GetPos();
		}
		else
		{
			gameObject.transform.position = Main.GetTopPos();
		}
		gameObject.GetComponent<EffectView>().TextOut(Main.Info.Ally, Text);
	}
}
