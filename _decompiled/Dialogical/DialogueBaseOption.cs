using System;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DialogueBaseOption : ScriptableObject
{
	public static readonly Vector2 initialBaseOptionSize = new Vector2(18f, 22f);

	public static bool inConnectingMode;

	public static DialogueBaseOption lastSelection;

	private static DialogueBaseOption _selectedOption;

	[SerializeField]
	public Rect backgroundRect = new Rect(0f, 0f, initialBaseOptionSize.x, initialBaseOptionSize.y);

	[SerializeField]
	public InstantiableNode target;

	[SerializeField]
	protected BaseNode _parent;

	protected NodeGraphics _nodeOptionGraphics;

	public bool showRedMarker;

	public Rect redMarkerRect;

	protected int currentLanguageIndex;

	[SerializeField]
	protected Rect _nodeConnectorRect = new Rect(0f, 0f, 0f, 0f);

	public static DialogueBaseOption selection
	{
		get
		{
			return _selectedOption;
		}
		set
		{
			_selectedOption = value;
			if (_selectedOption == null)
			{
				inConnectingMode = false;
			}
		}
	}
}
