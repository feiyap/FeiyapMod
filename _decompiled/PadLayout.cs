using System.Collections.Generic;
using UnityEngine;

public class PadLayout
{
	public List<RectTransform> Targets = new List<RectTransform>();

	public int ColumnNum;

	public int Index = 100;

	public object TargetType;

	public object LayoutType;

	public bool UseBox = true;

	public bool CanChangeLayout = true;

	public bool CanChangeLayoutNext = true;

	public bool CanChangeLayoutPrev = true;

	public bool CanMoveThroughManager = true;

	public int PageChangeNum;

	public bool SizeChange;

	public bool DontDestroy;

	public bool IgnoreTooltip;

	public bool OnlyMoveVertical;

	public bool ForceTargetFirst;

	public bool OnlyMoveHorizontal;

	public bool ChangeOnlyLTRT;

	public bool OverChangeToClick;

	public bool ChangeLayoutToColumn;

	public bool ChangeLayoutToRow;

	public Vector2 Size;

	public Vector3 Pos = Vector3.zero;
}
