using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterPrefab : MonoBehaviour
{
	public TextMeshProUGUI CharacterName;

	public Image CharacterRole;

	public Image CharacterImage;

	public GameObject Mask;

	public string Name;

	public int Index;

	public GameObject Lock;

	public TextMeshProUGUI CharacterUnlockDesc;

	public bool isLock;

	public GameObject Center;

	public GameObject MouseOverEffect;

	public Image BG;

	public Image BlackEffect;

	public Sprite DefaultBG;

	public Sprite MouseClickEffectBG;

	private void Update()
	{
		if (isLock)
		{
			CharacterImage.GetComponent<_2dxFX_GrayScale>().enabled = true;
		}
		else
		{
			CharacterImage.GetComponent<_2dxFX_GrayScale>().enabled = false;
		}
	}

	public void IllustClick()
	{
		if (!isLock)
		{
			MasterAudio.PlaySound("SE_ClickButton");
			base.transform.parent.parent.GetComponent<CharacterCollection>().CharacterInfoOn(Index);
			MouseExit();
		}
	}

	public void IllustUp()
	{
		_ = isLock;
	}

	public void MouseOver()
	{
		if (!isLock)
		{
			GetComponent<Animator>().Play("PrefabMouseOver");
			GetComponent<Image>().color = Color.gray;
			CharacterImage.GetComponent<_2dxFX_Shiny_Reflect>().enabled = true;
		}
	}

	public void MouseExit()
	{
		if (!isLock)
		{
			GetComponent<Animator>().Play("PrefabMouseExit");
			GetComponent<Image>().color = Color.white;
			CharacterImage.GetComponent<_2dxFX_Shiny_Reflect>().enabled = false;
		}
	}
}
