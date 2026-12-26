using System;
using Dialogical;
using UnityEngine;

namespace ChronoArkMod.DialogueCreate;

public abstract class DialogueNodeOptionCreator
{
	private DialogueNodeOption _option;

	public DialogueNodeOption option
	{
		get
		{
			if (_option == null)
			{
				_option = CreateDialogueNodeOption();
			}
			return _option;
		}
	}

	public virtual Type TargetDialogueNodeCreatorType => null;

	public virtual DialogueNodeOptionParameter SetDialogueNodeOptionParameter()
	{
		return new DialogueNodeOptionParameter();
	}

	public virtual DialogueNodeOption CreateDialogueNodeOption()
	{
		DialogueNodeOption dialogueNodeOption = ScriptableObject.CreateInstance<DialogueNodeOption>();
		SetDialogueNodeOptionParameter().ApplyTo(dialogueNodeOption);
		if (TargetDialogueNodeCreatorType != null)
		{
			dialogueNodeOption.target = TargetDialogueNodeCreatorType.GetSingletonAs<DialogueNodeCreator>().node;
		}
		return dialogueNodeOption;
	}
}
