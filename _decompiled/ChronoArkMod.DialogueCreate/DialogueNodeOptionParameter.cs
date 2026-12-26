using System.Collections.Generic;
using Dialogical;
using Dialogical.ParameterSets;

namespace ChronoArkMod.DialogueCreate;

public class DialogueNodeOptionParameter
{
	public bool isShownOncePerConversation;

	public string postEvent = "";

	public DialogueParameterSetBase postEventParameterSet;

	public string preCondition = "";

	public DialogueParameterSetBase preConditionParameterSet;

	public string Text;

	public virtual void ApplyTo(DialogueNodeOption dialogueNodeOption)
	{
		dialogueNodeOption.isShownOncePerConversation = isShownOncePerConversation;
		dialogueNodeOption.postEvent = postEvent;
		dialogueNodeOption.postEventParameterSet = postEventParameterSet;
		dialogueNodeOption.preCondition = preCondition;
		dialogueNodeOption.preConditionParameterSet = preConditionParameterSet;
		dialogueNodeOption.Text = new List<string> { Text };
	}
}
