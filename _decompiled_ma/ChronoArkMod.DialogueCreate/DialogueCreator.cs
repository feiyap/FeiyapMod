using System;
using System.Collections.Generic;
using Dialogical;
using UnityEngine;

namespace ChronoArkMod.DialogueCreate;

public abstract class DialogueCreator
{
	public static Dialogue NowCreatingDialogue;

	public virtual string TreeName => GetType().Name;

	public abstract Type FirstNodeCreatorType { get; }

	public virtual DialogueParameter SetDialogueParameter(GameObject gameObject)
	{
		return new DialogueParameter();
	}

	public static Dialogue CreateDialogue<T>(GameObject gameObject) where T : DialogueCreator
	{
		if (typeof(T).IsAbstract)
		{
			return null;
		}
		return Singleton<T>.Instance.CreateDialogue(gameObject);
	}

	public static DialogueTree CreateDialogueTree<T>() where T : DialogueCreator
	{
		if (typeof(T).IsAbstract)
		{
			return null;
		}
		return Singleton<T>.Instance.CreateDialogueTree();
	}

	public virtual DialogueTree CreateDialogueTree()
	{
		DialogueTree dialogueTree = ScriptableObject.CreateInstance<DialogueTree>();
		dialogueTree.name = TreeName;
		dialogueTree.nodes = new List<BaseNode>();
		DialogueStartNode dialogueStartNode = ScriptableObject.CreateInstance<DialogueStartNode>();
		dialogueStartNode.title = "Start";
		dialogueStartNode.options = new List<DialogueBaseOption>();
		DialogueBaseOption dialogueBaseOption = ScriptableObject.CreateInstance<DialogueBaseOption>();
		dialogueBaseOption.target = FirstNodeCreatorType.GetSingletonAs<DialogueNodeCreator>().node;
		dialogueStartNode.options.Add(dialogueBaseOption);
		dialogueTree.nodes.Add(dialogueStartNode);
		return dialogueTree;
	}

	public virtual Dialogue CreateDialogue(GameObject gameObject)
	{
		Dialogue dialogue = gameObject.AddComponent<Dialogue>();
		SetDialogueParameter(gameObject).ApplyTo(dialogue);
		dialogue.tree = CreateDialogueTree();
		return dialogue;
	}
}
