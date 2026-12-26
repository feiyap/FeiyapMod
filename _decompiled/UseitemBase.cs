using System.Collections.Generic;
using UnityEngine;

public class UseitemBase
{
	public ItemBase MyItem;

	public virtual string DescExtended(string desc)
	{
		return desc;
	}

	public virtual void Use(List<Character> CharInfo)
	{
	}

	public virtual bool Use(Character CharInfo)
	{
		return true;
	}

	public virtual void Use(Vector2 MapPos)
	{
	}

	public virtual void Use(ItemBase TargetItem)
	{
	}

	public virtual bool Use()
	{
		return true;
	}

	public virtual void PassiveEffect(Character CharInfo)
	{
		if (CharInfo.Passive is IP_ItemUse iP_ItemUse)
		{
			iP_ItemUse.ItemUse(this);
		}
	}

	public virtual void Effect(Character CharInfo)
	{
	}

	public virtual bool CantTarget(Character CharInfo)
	{
		return false;
	}
}
