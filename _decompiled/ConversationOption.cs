using Dialogical.ParameterSets;

public class ConversationOption
{
	public int id;

	public string optionText = "";

	public string postEvent = "";

	public DialogueParameterSetBase postEventParameterSet;

	public bool isDisabled;

	public bool Hidden;

	public bool isShownOncePerConversation;

	public ConversationOption()
	{
		id = 0;
	}

	public ConversationOption(int id, string optionText, string postEvent, DialogueParameterSetBase postEventParameterSet, bool isDisabledInGUI = false, bool isShownOncePerConversation = false)
	{
		this.id = id;
		this.optionText = optionText;
		this.postEvent = postEvent;
		this.postEventParameterSet = postEventParameterSet;
		isDisabled = isDisabledInGUI;
		this.isShownOncePerConversation = isShownOncePerConversation;
	}
}
