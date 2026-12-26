using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class BaseNode : ScriptableObject
{
	protected static readonly Color _nodeTitleBaseColor = Color.grey;

	protected static readonly Color _nodeTitleSelectedColor = new Color(0f, 130f, 244f);

	[SerializeField]
	public bool isShowingPS;

	[SerializeField]
	public string title = "";

	[SerializeField]
	public int numConnectedFrom;

	[SerializeField]
	public int numConnectedTo;

	[SerializeField]
	protected DialogueTree _parentTree;

	public static BaseNode lastSelection;

	protected static BaseNode _selection;

	public static BaseNode NowSelectNode;

	public static List<BaseNode> selectionList = new List<BaseNode>();

	protected NodeGraphics _nodeGraphics;

	protected int currentLanguageIndex;

	public bool showRedMarker;

	public Rect redMarkerRect;

	private Rect _nodeR;

	[SerializeField]
	public List<DialogueBaseOption> options = new List<DialogueBaseOption>();

	public static BaseNode selection
	{
		get
		{
			return _selection;
		}
		set
		{
			_selection = value;
			if (_selection != null)
			{
				lastSelection = _selection;
			}
		}
	}

	public NodeGraphics GetNodeGraphics => _nodeGraphics;

	public virtual Rect nodeRect
	{
		get
		{
			return _nodeR;
		}
		protected set
		{
			_nodeR = value;
		}
	}
}
