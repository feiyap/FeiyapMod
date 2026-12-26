using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class LucyM : MonoBehaviour
{
	public Animator Ani;

	public Transform Align;

	public SkinSystem Skin;

	private int lateupdate;

	private int lateupdate2;

	public Sprite HopeMode;

	public Sprite NomalMode;

	public Image BackImage;

	public GameObject BattleBarImage;

	private List<BuffObject> Destroybuffs = new List<BuffObject>();

	public BattleChar LucyChar;

	private void Start()
	{
	}

	public void OnEnable()
	{
		if (PlayData.TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_LucyC) != null)
		{
			Skin.gameObject.SetActive(value: false);
		}
		else
		{
			Skin.gameObject.SetActive(value: true);
		}
		StartCoroutine(Wait());
	}

	public IEnumerator Wait()
	{
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance != null)
		{
			BattleBarImage.SetActive(value: true);
			Ani.Play("LucyM_Battle");
		}
		else
		{
			BattleBarImage.SetActive(value: false);
			Ani.Play("LucyM_Field");
		}
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
		lateupdate++;
		if (lateupdate >= 30)
		{
			if (SaveManager.NowData.GameOptions.CasualMode)
			{
				BackImage.sprite = HopeMode;
			}
			else
			{
				BackImage.sprite = NomalMode;
			}
			lateupdate = 0;
			if (LucyChar == null && PlayData.TSavedata.LucyInfo.GetBattleChar != null)
			{
				LucyChar = PlayData.TSavedata.LucyInfo.GetBattleChar;
			}
			if (LucyChar != null && LucyChar.IsLucyNoC)
			{
				Destroybuffs.Clear();
				BuffObject[] componentsInChildren = Align.GetComponentsInChildren<BuffObject>();
				foreach (BuffObject buffObject in componentsInChildren)
				{
					if (buffObject.MyBuff.DestroyBuff)
					{
						Destroybuffs.Add(buffObject);
					}
				}
				foreach (BuffObject destroybuff in Destroybuffs)
				{
					Object.Destroy(destroybuff.gameObject);
				}
				foreach (Buff item in PlayData.TSavedata.LucyInfo.Buffs_Field)
				{
					bool flag = false;
					componentsInChildren = Align.GetComponentsInChildren<BuffObject>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (componentsInChildren[i].MyBuff == item)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						item.BChar = PlayData.TSavedata.LucyInfo.GetBattleChar;
						item.Set();
					}
					FieldSystem.instance.BuffLayoutUpdate = true;
				}
			}
		}
		if (lateupdate2 >= 10)
		{
			FieldSystem.instance.BuffLayoutUpdate = true;
			lateupdate2 = 0;
		}
	}
}
