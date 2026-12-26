using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class ModAudioListEditorElement : ListEditorElement<ModAudioElement>
{
	public TextMeshProUGUI Name;

	public GameObject[] NeedAudio;

	public string savedimagepath;

	public Toggle loop;

	public TMP_Dropdown bus;

	public override void RefreshUI()
	{
		Name.text = Value.Name;
		bool hasAudio = !Value.path.IsNullOrEmpty();
		NeedAudio.ForEach(delegate(GameObject go)
		{
			go.SetActive(hasAudio);
		});
		loop.SetNoCallback(Value.Loop);
		bus.ClearOptions();
		List<string> list = MasterAudio.GroupBuses.Select((GroupBus b) => b.busName).ToList();
		bus.AddOptions(list);
		int num = list.IndexOf(Value.Bus);
		bus.SetValueWithoutNotify((num >= 0) ? num : 0);
	}

	public void AudioSave()
	{
		if (!savedimagepath.IsNullOrEmpty())
		{
			string extension = Path.GetExtension(savedimagepath);
			string path = ModEditorUtil.ValidFileName(Value.Name) + extension;
			string text = Path.Combine(ModEditorV2.instance.info.DirectoryPath, "Assets", "AudioFiles");
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(savedimagepath, dest, overwrite: true);
		}
	}

	public void ChooseAudio()
	{
		string text = ModEditorUtil.LoadAudio("");
		if (!text.IsNullOrEmpty())
		{
			string extension = Path.GetExtension(text);
			string text2 = Path.Combine("AudioFiles", ModEditorUtil.ValidFileName(Value.Name) + extension);
			ModEditorV2.instance.info.SaveTasks.Add(new ModEditorInfo.ModEditorSaveTask
			{
				Key = GetInstanceID().ToString(),
				NonGDE = true,
				FilePath = text,
				NewFilePath_part = text2
			});
			savedimagepath = text;
			Value.path = text2;
			Value.AssetBundlePath = "";
			Set(Value);
		}
	}

	public override void Delete()
	{
		ModEditorV2.instance.info.SaveTasks.RemoveAll((ModEditorInfo.ModEditorSaveTask t) => t.Key == GetInstanceID().ToString() && t.NonGDE);
		base.Delete();
	}

	public void SaveAndPlayAudio()
	{
		ModEditorV2.instance.confirmUI.Init("Save & Play Audio [" + Value.Name + "]?", "If you have manual changes outside of the editor, it is recommended to make a backup before saving", delegate
		{
			ModEditorV2.instance.info?.Save();
			ModEditorV2.instance.StartCoroutine(Co_SaveAndPlayAudio());
		});
	}

	public IEnumerator Co_SaveAndPlayAudio()
	{
		int time = 0;
		Dictionary<string, MasterAudio.AudioGroupInfo> GROUPS = typeof(MasterAudio).GetField("AudioSourcesBySoundType", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(MasterAudio.Instance) as Dictionary<string, MasterAudio.AudioGroupInfo>;
		yield return new WaitUntil(delegate
		{
			time++;
			return GROUPS?.ContainsKey(Value.Name) ?? (time > 300);
		});
		MasterAudio.PlaySound(Value.Name);
	}

	public void StopAudio()
	{
		MasterAudio.StopAllOfSound(Value.Name);
	}

	public void loopChange(bool v)
	{
		Value.Loop = v;
		Set(Value);
	}

	public void BusChange(int i)
	{
		Value.Bus = bus.options[i].text;
		Set(Value);
	}
}
