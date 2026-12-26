using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using ChronoArkMod.ModData;
using Dialogical;
using Dialogical.ParameterSets;
using I2.Loc;
using UnityEngine;
using UnityEngine.Events;

public class Dialogue : MonoBehaviour
{
	private struct NodeOptionPreRQResults
	{
		public bool lastCheckPassed;

		public bool conversationOptionIsDisabled;

		public bool hide;

		public static NodeOptionPreRQResults CreateDefault()
		{
			return new NodeOptionPreRQResults
			{
				lastCheckPassed = true,
				conversationOptionIsDisabled = false
			};
		}

		public NodeOptionPreRQResults(bool lastCheckPassed, bool conversationOptionIsDisabled, bool hide)
		{
			this.lastCheckPassed = lastCheckPassed;
			this.conversationOptionIsDisabled = conversationOptionIsDisabled;
			this.hide = hide;
		}
	}

	public bool doPlayAudio = true;

	private SendMessageOptions _requireReceiver = SendMessageOptions.DontRequireReceiver;

	public static bool lastCheckPassed = true;

	public static bool conversationOptionIsDisabled;

	public static bool conversationOptionIsHide;

	public static string[] substituteTextParams;

	public static float normalPlayDelay = 0f;

	public static int currentLanguageIndex;

	private bool _conversationIsOver;

	public static Action ConversationOverStatic;

	public Action ConversationOver;

	public static Action ConversationStartedStatic;

	public Action ConversationStarted;

	public static Action NextConversationNodeStatic;

	public Action NextConversationNode;

	public static Dialogue Instance;

	public DialogueTree tree;

	public bool AutoPlay;

	public bool StoryDialogue;

	public bool UIOffDialogue;

	public bool BattleOnlyAllyWindowOff;

	public bool IsSkip;

	public bool DontOnUIAfterDialogue;

	public Transform[] CutSceneCameraPos;

	public Transform[] CharacterMoveTargetPos;

	public DialogueMoveCharacter[] CharacterMove;

	public Animator[] Animations;

	public UnityEvent DialogueEnd;

	public List<UnityEvent> DialogueEvent;

	public string ParameterStr;

	public string DebugNodeText;

	private DialogueNode _currentNode;

	private InstantiableNode _workingNode;

	private List<DialogueNodeOption> _oncePerConversationOptions = new List<DialogueNodeOption>();

	private Dictionary<ConversationOption, DialogueNodeOption> _conversationOptionToDialogueNodeOption = new Dictionary<ConversationOption, DialogueNodeOption>();

	private AudioSource _audio;

	private IEnumerator _coroutine;

	private string _nodeText = "";

	private string _optionText = "";

	private float _autoChoiceDelay;

	public bool conversationIsOver
	{
		get
		{
			return _conversationIsOver;
		}
		private set
		{
			_conversationIsOver = value;
			if (_conversationIsOver)
			{
				if (ConversationOverStatic != null)
				{
					ConversationOverStatic();
				}
				if (ConversationOver != null)
				{
					ConversationOver();
				}
				CleanConversationOptions();
			}
		}
	}

	private DialogueNode currentNode
	{
		get
		{
			return _currentNode;
		}
		set
		{
			_currentNode = value;
			SafeSendMessage(_currentNode.globalEvent, _currentNode.globalEventParameterSet);
			SafeSendMessage(_currentNode.localEvent, _currentNode.localEventParameterSet);
			if (substituteTextParams != null)
			{
				string format = _currentNode.Text[currentLanguageIndex];
				object[] args = substituteTextParams;
				_nodeText = string.Format(format, args);
				DebugNodeText = _nodeText;
			}
			else
			{
				_nodeText = _currentNode.Text[currentLanguageIndex];
				DebugNodeText = _nodeText;
			}
			if (SaveManager.NowSaveSlot.SaveLanguage != 0)
			{
				LocalizeUpdate(LocalizeManager.DialogueKey(tree.name, _currentNode.title), ref _nodeText);
			}
			substituteTextParams = null;
			_autoChoiceDelay = ((_autoChoiceDelay != 0f) ? _autoChoiceDelay : _currentNode.autoChoiceDelay);
			if (_currentNode.autoChoiceIndex > 0 && _autoChoiceDelay > 0f)
			{
				int num = _currentNode.autoChoiceIndex - 1;
				DialogueNodeOption dialogueNodeOption = _currentNode.options[num] as DialogueNodeOption;
				if (dialogueNodeOption == null)
				{
					throw new InvalidCastException("Something invalid found in DialogueNode's options array");
				}
				string optionText = dialogueNodeOption.Text[currentLanguageIndex];
				ConversationOption optionToCall = new ConversationOption(num, optionText, dialogueNodeOption.postEvent, dialogueNodeOption.postEventParameterSet, dialogueNodeOption.isShownOncePerConversation);
				_coroutine = AutoActivation(_autoChoiceDelay, optionToCall);
				StartCoroutine(_coroutine);
			}
			_autoChoiceDelay = 0f;
			if (NextConversationNode != null)
			{
				NextConversationNode();
			}
			if (NextConversationNodeStatic != null)
			{
				NextConversationNodeStatic();
			}
		}
	}

	private InstantiableNode workingNode
	{
		get
		{
			return _workingNode;
		}
		set
		{
			_workingNode = value;
			if (value == null)
			{
				conversationIsOver = true;
			}
			else
			{
				EvaluateWorkingNode();
			}
		}
	}

	private void Start()
	{
		if (doPlayAudio)
		{
			_audio = base.gameObject.GetComponent<AudioSource>();
			if (_audio == null)
			{
				_audio = base.gameObject.AddComponent<AudioSource>();
			}
		}
		if (AutoPlay)
		{
			StartCoroutine(AutoActive());
		}
	}

	private IEnumerator AutoActive()
	{
		while (UIManager.GetIsdialogue)
		{
			yield return new WaitForSecondsRealtime(0.1f);
		}
		Activate();
	}

	public void Activate()
	{
		if (tree == null)
		{
			Debug.Log("No conversation tree attached at:" + base.gameObject.transform.parent.name + " > " + base.gameObject.name);
			conversationIsOver = true;
			return;
		}
		conversationIsOver = false;
		Instance = this;
		if (IsSkip)
		{
			UIManager.inst.CallSkipNotice(1f);
		}
		if (ConversationStartedStatic != null)
		{
			ConversationStartedStatic();
		}
		if (ConversationStarted != null)
		{
			ConversationStarted();
		}
		CleanConversationOptions();
		InstantiableNode target = tree.nodes[0].options[0].target;
		if (target == null)
		{
			Debug.Log("Start node not connected to any other node.");
		}
		workingNode = target;
	}

	private void EvaluateWorkingNode()
	{
		DialogueChoiceNode dialogueChoiceNode = workingNode as DialogueChoiceNode;
		if (dialogueChoiceNode != null)
		{
			EvaluateChoiceNode(dialogueChoiceNode);
			return;
		}
		DialogueNode dialogueNode = workingNode as DialogueNode;
		if (dialogueNode != null)
		{
			currentNode = dialogueNode;
			return;
		}
		DialogueReferenceNode dialogueReferenceNode = workingNode as DialogueReferenceNode;
		if (dialogueReferenceNode != null)
		{
			workingNode = dialogueReferenceNode.target;
			return;
		}
		throw new InvalidCastException("Something invalid found in tree.nodes array.");
	}

	private void EvaluateChoiceNode(DialogueChoiceNode choiceNode)
	{
		List<DialogueChoiceOption> list = new List<DialogueChoiceOption>();
		List<DialogueChoiceOption> list2 = new List<DialogueChoiceOption>();
		foreach (DialogueBaseOption option in choiceNode.options)
		{
			DialogueChoiceOption dialogueChoiceOption = option as DialogueChoiceOption;
			if (dialogueChoiceOption == null)
			{
				throw new InvalidCastException("Something invalid found in ChoiceNode's options array");
			}
			if (!string.IsNullOrEmpty(dialogueChoiceOption.condition))
			{
				list.Add(dialogueChoiceOption);
			}
			else
			{
				list2.Add(dialogueChoiceOption);
			}
		}
		foreach (DialogueChoiceOption item in list)
		{
			if (CheckChoiceOptionPrerequisite(item))
			{
				workingNode = item.target;
				return;
			}
		}
		if (list2.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list2.Count);
			workingNode = list2[index].target;
		}
		else
		{
			workingNode = null;
		}
	}

	private IEnumerator AutoActivation(float time, ConversationOption optionToCall)
	{
		yield return new WaitForSeconds(time);
		CallOption(optionToCall);
	}

	public string GetNodeText()
	{
		if (currentNode == null)
		{
			Activate();
		}
		return _nodeText;
	}

	public int GetNodeOptionsNumber()
	{
		if (currentNode == null)
		{
			Activate();
		}
		return currentNode.options.Count;
	}

	public List<ConversationOption> GetNodeOptions()
	{
		if (currentNode == null)
		{
			Activate();
		}
		List<ConversationOption> list = new List<ConversationOption>();
		for (int i = 0; i < currentNode.options.Count; i++)
		{
			DialogueNodeOption nodeOption = currentNode.options[i] as DialogueNodeOption;
			if (nodeOption == null)
			{
				throw new InvalidCastException("Something invalid found in DialogueNode's options array");
			}
			if (nodeOption.isShownOncePerConversation && _oncePerConversationOptions.Contains(nodeOption))
			{
				continue;
			}
			NodeOptionPreRQResults nodeOptionPreRQResults = CheckNodeOptionPrerequisite(nodeOption);
			if (!nodeOptionPreRQResults.lastCheckPassed)
			{
				continue;
			}
			if (substituteTextParams != null)
			{
				string format = nodeOption.Text[currentLanguageIndex];
				object[] args = substituteTextParams;
				_optionText = string.Format(format, args);
			}
			else
			{
				_optionText = nodeOption.Text[currentLanguageIndex];
			}
			if (SaveManager.NowSaveSlot.SaveLanguage != 0)
			{
				LocalizeUpdate(LocalizeManager.DialogueKey(tree.name, currentNode.title + "_Option" + i), ref _optionText);
			}
			substituteTextParams = null;
			ConversationOption conversationOption = new ConversationOption(i, _optionText, nodeOption.postEvent, nodeOption.postEventParameterSet, nodeOptionPreRQResults.conversationOptionIsDisabled, nodeOption.isShownOncePerConversation);
			conversationOption.Hidden = nodeOptionPreRQResults.hide;
			list.Add(conversationOption);
			if (!nodeOption.isShownOncePerConversation)
			{
				continue;
			}
			if (_conversationOptionToDialogueNodeOption.ContainsValue(nodeOption))
			{
				ConversationOption key = _conversationOptionToDialogueNodeOption.FirstOrDefault((KeyValuePair<ConversationOption, DialogueNodeOption> x) => x.Value == nodeOption).Key;
				_conversationOptionToDialogueNodeOption.Remove(key);
			}
			_conversationOptionToDialogueNodeOption.Add(conversationOption, nodeOption);
		}
		return list;
	}

	public void LocalizeUpdate(string Key, ref string LocalizeText)
	{
		string text = LocalizeManager.DialogueFile.GetTranslation(Key);
		string text2 = ModLocalizationInfo.ModDialogueLocalize(Key);
		if (!text2.IsNullOrEmpty())
		{
			text = text2;
		}
		if (!string.IsNullOrEmpty(text))
		{
			LocalizeText = text;
		}
	}

	public ConversationOption GetNodeOptionAt(int index)
	{
		return GetNodeOptions()[index];
	}

	public void CallOption(ConversationOption option)
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		if (_audio != null && _audio.isPlaying)
		{
			_audio.Stop();
		}
		FireOptionPostEvent(option);
		if (option.isShownOncePerConversation && _conversationOptionToDialogueNodeOption.ContainsKey(option))
		{
			_oncePerConversationOptions.Add(_conversationOptionToDialogueNodeOption[option]);
		}
		workingNode = currentNode.options[option.id].target;
	}

	private NodeOptionPreRQResults CheckNodeOptionPrerequisite(DialogueNodeOption option)
	{
		if (string.IsNullOrEmpty(option.preCondition))
		{
			return NodeOptionPreRQResults.CreateDefault();
		}
		lastCheckPassed = true;
		conversationOptionIsDisabled = false;
		conversationOptionIsHide = false;
		SafeSendMessage(option.preCondition, option.preConditionParameterSet);
		return new NodeOptionPreRQResults(lastCheckPassed, conversationOptionIsDisabled, conversationOptionIsHide);
	}

	private bool CheckChoiceOptionPrerequisite(DialogueChoiceOption option)
	{
		lastCheckPassed = true;
		SafeSendMessage(option.condition, option.conditionParameterSet);
		return lastCheckPassed;
	}

	private void FireOptionPostEvent(ConversationOption option)
	{
		SafeSendMessage(option.postEvent, option.postEventParameterSet);
	}

	public void PlayNodesAudio()
	{
		if (doPlayAudio && currentNode.Audio[currentLanguageIndex] != null)
		{
			_audio.clip = currentNode.Audio[currentLanguageIndex];
			_audio.PlayDelayed(normalPlayDelay + currentNode.AudioDelay[currentLanguageIndex]);
		}
	}

	public AudioClip GetNodesAudioClip()
	{
		return currentNode.Audio[currentLanguageIndex];
	}

	public Sprite GetNodeFaceSprite()
	{
		return currentNode.FaceChip;
	}

	public Sprite Get3DSprite()
	{
		return currentNode.Standing_3DMap;
	}

	public string Get3DSpriteNumber()
	{
		return currentNode.Standing_3DMap_Number;
	}

	public List<DialogueEvent> GetEvents1()
	{
		return currentNode.Events1;
	}

	public string GetName()
	{
		if (currentNode.NameIndex == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		list.AddRange(((StoryNames)Resources.Load("StoryNames")).Names);
		return currentNode.NameIndex switch
		{
			1 => ScriptLocalization.StoryNames.Azar, 
			2 => ScriptLocalization.StoryNames.Lian, 
			3 => ScriptLocalization.StoryNames.Joey, 
			4 => ScriptLocalization.StoryNames.Clyne, 
			6 => ScriptLocalization.StoryNames.Lucy, 
			7 => ScriptLocalization.StoryNames.Haru, 
			8 => ScriptLocalization.StoryNames.Ilya, 
			9 => ScriptLocalization.StoryNames.Merlant, 
			10 => ScriptLocalization.StoryNames.Silverstein, 
			11 => ScriptLocalization.StoryNames.Annie, 
			12 => ScriptLocalization.StoryNames.Leryn, 
			13 => ScriptLocalization.StoryNames.Phoenix, 
			14 => ScriptLocalization.StoryNames.Narhan, 
			15 => ScriptLocalization.StoryNames.Sizz, 
			16 => ScriptLocalization.StoryNames.Bebe, 
			17 => ScriptLocalization.StoryNames.Hein, 
			18 => ScriptLocalization.StoryNames.Trisha, 
			19 => ScriptLocalization.StoryNames.Pressel, 
			20 => ScriptLocalization.StoryNames.King, 
			21 => ScriptLocalization.StoryNames.Chiyo, 
			22 => ScriptLocalization.StoryNames.Charon, 
			23 => ScriptLocalization.StoryNames.Miss, 
			24 => ScriptLocalization.StoryNames.Iron, 
			25 => ScriptLocalization.StoryNames.ProgramMaster, 
			26 => ScriptLocalization.StoryNames.Momori, 
			_ => list[currentNode.NameIndex], 
		};
	}

	public Sprite GetNodeStandingSprite()
	{
		return currentNode.Standing;
	}

	public string GetNodeStandingSprite_Path()
	{
		return StandingChangePath(currentNode.Standing_Path);
	}

	public bool GetNodeStandingBefore()
	{
		return currentNode.StandingBefore;
	}

	private void NotShown()
	{
		lastCheckPassed = false;
	}

	private void CleanConversationOptions()
	{
		if (_oncePerConversationOptions.Count > 0)
		{
			_oncePerConversationOptions.Clear();
		}
		if (_conversationOptionToDialogueNodeOption.Count > 0)
		{
			_conversationOptionToDialogueNodeOption.Clear();
		}
	}

	public void SetAutoChoiceDelay(float delay)
	{
		_autoChoiceDelay = delay;
	}

	public void SafeSendMessage(string eventWithParam, DialogueParameterSetBase soParameterSet)
	{
		if (string.IsNullOrEmpty(eventWithParam))
		{
			return;
		}
		ParametarizedMethodCall parametarizedMethodCall = default(ParametarizedMethodCall);
		bool flag = soParameterSet != null;
		if (parametarizedMethodCall.TryInitialize(eventWithParam, flag))
		{
			if (flag)
			{
				SendMessage(parametarizedMethodCall.methodName, soParameterSet, _requireReceiver);
			}
			else if (parametarizedMethodCall.hasParameters)
			{
				SendMessage(parametarizedMethodCall.methodName, parametarizedMethodCall.parameters, _requireReceiver);
			}
			else
			{
				SendMessage(parametarizedMethodCall.methodName, _requireReceiver);
			}
		}
	}

	public static string StandingChangePath(string originpath)
	{
		if (string.IsNullOrEmpty(originpath))
		{
			return originpath;
		}
		Sprite s = AddressableLoadManager.LoadAsyncCompletion<Sprite>(originpath, AddressableLoadManager.ManageType.StoryRecord);
		StandingInfo tempInfo = UIManager.St_Infos.Infos.FirstOrDefault((StandingInfo v) => v.SpriteNameList.Contains(s.name));
		if (tempInfo == null)
		{
			return originpath;
		}
		StandingChangeInfo standingChangeInfo = UIManager.St_ChangeInfos.Infos.FirstOrDefault((StandingChangeInfo v) => v.Name == tempInfo.Name);
		if (standingChangeInfo == null)
		{
			return originpath;
		}
		bool flag = false;
		switch (standingChangeInfo.StandingChangeType)
		{
		case EStandingChangeType.Glasses:
			flag = SaveManager.NowData.GameOptions.DeleteGlasses;
			break;
		case EStandingChangeType.Sponsor:
			flag = SaveManager.NowData.GameOptions.DLCBossIllustChange;
			break;
		}
		if (!flag)
		{
			return originpath;
		}
		int num = -1;
		for (int num2 = 0; num2 < tempInfo.SpriteNameList.Count; num2++)
		{
			if (s.name == tempInfo.SpriteNameList[num2])
			{
				num = num2;
				break;
			}
		}
		string result = originpath;
		if (num != -1)
		{
			result = standingChangeInfo.SpriteChangePath[num];
		}
		return result;
	}
}
