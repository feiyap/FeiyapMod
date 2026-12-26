using System.Collections.Generic;
using UnityEngine;

public class CollectionBase : MonoBehaviour
{
	public int NowPageNum;

	public PageNum PageNumObj;

	public GameObject RightBtn;

	public Collections Main;

	public Dictionary<string, PadLayout> Layouts = new Dictionary<string, PadLayout>();
}
