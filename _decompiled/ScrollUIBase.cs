using System.Collections.Generic;
using UnityEngine;

public class ScrollUIBase : UI
{
	public PadLayout InvenLayout;

	public PadLayout EquipLayout;

	public PadLayout ButtonLayout;

	public RectTransform CancelButton;

	public List<PadLayout> Layouts = new List<PadLayout>();
}
