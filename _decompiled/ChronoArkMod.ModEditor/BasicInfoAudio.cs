using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DarkTonic.MasterAudio;
using TMPro;

namespace ChronoArkMod.ModEditor;

public class BasicInfoAudio : ModEditorSubPanel
{
	public ListEditorV2 AudioListEditor;

	public TMP_InputField NewAudioName;

	public override string SubPanelTitle => "Audio";

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (interactable)
		{
			AudioListEditor.SetDatas(base.info.Audios.Values.ToList());
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}

	public void ChangeAudios()
	{
		List<ModAudioElement> list = AudioListEditor.Get<ModAudioElement>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		list3.AddRange(base.info.Audios.Keys);
		foreach (string item in list3)
		{
			bool flag = false;
			foreach (ModAudioElement item2 in list)
			{
				if (item2.Name == base.info.Audios[item].Name)
				{
					base.info.Audios[item] = item2;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(item);
			}
		}
		foreach (string item3 in list2)
		{
			base.info.Audios.Remove(item3);
		}
		UpdateInfo();
	}

	public void AddAudio()
	{
		string text = ModEditorUtil.ValidFileName(NewAudioName.text);
		if (!string.IsNullOrEmpty(text))
		{
			Dictionary<string, MasterAudio.AudioGroupInfo> dictionary = typeof(MasterAudio).GetField("AudioSourcesBySoundType", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(MasterAudio.Instance) as Dictionary<string, MasterAudio.AudioGroupInfo>;
			if (base.info.Audios.Any((KeyValuePair<string, ModAudioElement> kvp) => kvp.Value.Name == NewAudioName.text) || dictionary.ContainsKey(NewAudioName.text))
			{
				base.confirmUI.Init("Audio With Name[" + NewAudioName.text + "] Exsits", "", null);
				return;
			}
			text += ".json";
			base.info.Audios.Add(text, new ModAudioElement
			{
				Name = NewAudioName.text
			});
			UpdateInfo();
		}
		else
		{
			base.confirmUI.Init("Invalid Audio Name[" + NewAudioName.text + "]", "", null);
		}
	}
}
