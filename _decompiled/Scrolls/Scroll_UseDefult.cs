using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Scrolls;

public class Scroll_UseDefult : UseitemBase
{
	public virtual bool ScrollUse()
	{
		(MyItem as Item_Scroll).Debug = true;
		ScrollUseEffect(MyItem.GetName, MyItem.itemkey);
		return true;
	}

	public static void ScrollUseEffect(string Name, string Key)
	{
		if (PlayData.TSavedata.IdentifyItems.Find((string a) => a == Key) == null)
		{
			PlayData.TSavedata.IdentifyItems.Add(Key);
		}
		Vector2 vector = FieldSystem.instance.MainCamera.WorldToScreenPoint(FieldSystem.instance.Player.transform.position);
		vector.x -= Screen.width / 2;
		vector.y -= Screen.height / 2;
		vector.y += 100f;
		EffectView.SimpleTextout(vector, Name, Localposition: true, 0.6f);
		MasterAudio.PlaySound("UseScroll");
		List<IP_ScrollUse> list = new List<IP_ScrollUse>();
		foreach (Item_Passive item in PlayData.Passive)
		{
			if (item != null && item.ItemScript is IP_ScrollUse)
			{
				list.Add(item.ItemScript as IP_ScrollUse);
			}
		}
		foreach (IP_ScrollUse item2 in list)
		{
			item2?.ScrollUse();
		}
	}
}
