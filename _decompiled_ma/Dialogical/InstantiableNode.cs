using System;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class InstantiableNode : BaseNode
{
	protected static readonly bool _debugMode;

	protected Rect _titleLabelRect = new Rect(0f, 0f, 50f, 50f);

	protected Rect _titleInputRect = new Rect(0f, 0f, 170f, 20f);

	protected Rect _buttonAddOptionRect = new Rect(0f, 0f, 100f, 18f);
}
