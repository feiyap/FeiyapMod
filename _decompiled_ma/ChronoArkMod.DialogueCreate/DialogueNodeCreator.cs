using System;
using System.Collections.Generic;
using Dialogical;
using UnityEngine;

namespace ChronoArkMod.DialogueCreate;

public abstract class DialogueNodeCreator
{
	private DialogueNode _node;

	public DialogueNode node
	{
		get
		{
			if (_node == null)
			{
				_node = CreateDialogueNode();
			}
			return _node;
		}
	}

	public virtual IEnumerable<Type> OptionCreatorTypes => new Type[0];

	public virtual Type NextDialogueNodeCreatorType => null;

	public virtual string Title => GetType().Name;

	public virtual DialogueNodeParameter SetDialogueNodeParameter()
	{
		return new DialogueNodeParameter();
	}

	public virtual DialogueNode CreateDialogueNode()
	{
		DialogueNode dialogueNode = ScriptableObject.CreateInstance<DialogueNode>();
		SetDialogueNodeParameter().ApplyTo(dialogueNode);
		dialogueNode.title = Title;
		dialogueNode.options = new List<DialogueBaseOption>();
		foreach (Type optionCreatorType in OptionCreatorTypes)
		{
			dialogueNode.options.Add(optionCreatorType.GetSingletonAs<DialogueNodeOptionCreator>().option);
		}
		if (dialogueNode.options.Count == 0)
		{
			DialogueNodeOption dialogueNodeOption = ScriptableObject.CreateInstance<DialogueNodeOption>();
			dialogueNodeOption.Text = new List<string> { "Continue" };
			if (NextDialogueNodeCreatorType != null)
			{
				dialogueNodeOption.target = NextDialogueNodeCreatorType.GetSingletonAs<DialogueNodeCreator>().node;
			}
			dialogueNode.options.Add(dialogueNodeOption);
		}
		return dialogueNode;
	}
}
