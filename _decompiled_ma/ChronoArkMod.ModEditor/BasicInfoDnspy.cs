using System.Collections.Generic;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;

namespace ChronoArkMod.ModEditor;

public class BasicInfoDnspy : ModEditorSubPanel
{
	public TMP_InputField dnspy;

	public TMP_InputField TypeName;

	public override string SubPanelTitle => "Decompilation";

	public override bool interactable => true;

	public override void UpdateInfo()
	{
		if (interactable)
		{
			dnspy.text = CSProjectManager.dnSpyPath;
		}
	}

	public void SaveAndHotUpdateAssembly()
	{
		if (CSProjectManager.MSBuildPath.IsNullOrEmpty())
		{
			base.confirmUI.Init("MSBuild.exe is necessary", "Please install Visual Studio and choose the path of MSBuild.exe", null);
			return;
		}
		if (!CSProjectManager.MSBuildPath.EndsWith("MSBuild.exe"))
		{
			base.confirmUI.Init("Invalid MSBuild.exe path", "", null);
			return;
		}
		base.confirmUI.Init("Are you sure to save?", "If you have manual changes outside of the editor, it is recommended to make a backup before saving.", delegate
		{
			base.info?.Save(HotUpdate: true);
		});
	}

	public void ChangednSpyPath(string path)
	{
		CSProjectManager.dnSpyPath = path;
		UpdateInfo();
	}

	public void Choose_dnSpyPath()
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.initialDir = "";
		openFileName.title = "Choose dnSpy.exe";
		openFileName.filter = "dnSpy (dnSpy.exe)\0dnSpy.exe\0ILSpy (ILSpy.exe)\0ILSpy.exe\0";
		openFileName.defExt = "exe";
		if (FileDialogue.GetOpenFileName(openFileName))
		{
			ChangednSpyPath(openFileName.file);
		}
	}

	public void Choose_ILSpyPath()
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.initialDir = "";
		openFileName.title = "Choose ILSpy.exe";
		openFileName.filter = "ILSpy (ILSpy.exe)\0ILSpy.exe\0";
		openFileName.defExt = "exe";
		if (FileDialogue.GetOpenFileName(openFileName))
		{
			ChangednSpyPath(openFileName.file);
		}
	}

	public void CheckDecompiledCode()
	{
		if (!TypeName.text.IsNullOrEmpty())
		{
			CSProjectManager.CheckDecompiledCode(TypeName.text);
		}
	}

	public void BuffScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Buff Script", GDESchemaKeys.Buff, delegate(string s)
		{
			string text = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Buff).GetFromGameData("ClassName", s) as JValue)?.Value<string>();
			if (text != null)
			{
				TypeName.text = text;
			}
		}, "Name", empty_option: false, null_option: false, onlygame: true);
	}

	public void CharPassiveScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Collections_CharacterInfo.Passive + " Script", GDESchemaKeys.Character, delegate(string s)
		{
			string text = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Character).GetFromGameData("PassiveClassName", s) as JValue)?.Value<string>();
			if (text != null)
			{
				TypeName.text = text;
			}
		}, "name", empty_option: false, null_option: false, onlygame: true);
	}

	public void Item_ConsumeScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.System_ItemCategory.Consume + " Script(in Field)", GDESchemaKeys.Item_Consume, delegate(string s)
		{
			string text = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Item_Consume).GetFromGameData("FieldUse", s) as JValue)?.Value<string>();
			if (text != null)
			{
				if (text != "")
				{
					TypeName.text = "UseItem." + text;
				}
				else
				{
					TypeName.text = "";
				}
			}
		}, "name", empty_option: false, null_option: false, onlygame: true);
	}

	public void Item_EquipScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.System_ItemCategory.Equip + " Script", GDESchemaKeys.Item_Equip, delegate(string s)
		{
			string text = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Item_Equip).GetFromGameData("Equip_Script", s) as JValue)?.Value<string>();
			if (text != null)
			{
				if (text != "")
				{
					TypeName.text = "EItem." + text;
				}
				else
				{
					TypeName.text = "";
				}
			}
		}, "name", empty_option: false, null_option: false, onlygame: true);
	}

	public void Item_PassiveScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.System_ItemCategory.Passive + " Script", GDESchemaKeys.Item_Passive, delegate(string s)
		{
			string text = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Item_Consume).GetFromGameData("passive_script", s) as JValue)?.Value<string>();
			if (text != null)
			{
				if (text != "")
				{
					TypeName.text = "PItem." + text;
				}
				else
				{
					TypeName.text = "";
				}
			}
		}, "name", empty_option: false, null_option: false, onlygame: true);
	}

	public void SkillScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Skill Script", GDESchemaKeys.Skill, delegate(string s)
		{
			JArray jArray = ModEditorV2.instance.GetPanel(GDESchemaKeys.Skill).GetFromGameData("SkillExtended", s) as JArray;
			List<string> list = new List<string>();
			if (jArray != null)
			{
				foreach (JToken item in jArray)
				{
					if (item is JValue)
					{
						string text = (item as JValue).Value<string>();
						if (!text.IsNullOrEmpty())
						{
							list.Add(text);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				TypeName.text = string.Join(",", list);
			}
		}, "Name", empty_option: false, null_option: false, onlygame: true);
	}

	public void SkillExtendedScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("SkillExtended Script", GDESchemaKeys.SkillExtended, delegate(string s)
		{
			string text = (ModEditorV2.instance.GetPanel(GDESchemaKeys.SkillExtended).GetFromGameData("ClassName", s) as JValue)?.Value<string>();
			if (text != null)
			{
				TypeName.text = text;
			}
		}, "Name", empty_option: false, null_option: false, onlygame: true);
	}

	public void EnemyAIScript()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Collections.Monster + " AI Script", GDESchemaKeys.Enemy, delegate(string s)
		{
			string text = (ModEditorV2.instance.GetPanel(GDESchemaKeys.Enemy).GetFromGameData("AI", s) as JValue)?.Value<string>();
			if (text != null)
			{
				TypeName.text = text;
			}
		}, "name", empty_option: false, null_option: false, onlygame: true);
	}
}
