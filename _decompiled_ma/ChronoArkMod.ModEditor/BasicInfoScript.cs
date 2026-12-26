using ChronoArkMod.ModEditor.CSProject;
using TMPro;

namespace ChronoArkMod.ModEditor;

public class BasicInfoScript : ModEditorSubPanel
{
	public TMP_InputField MSBuild;

	public override string SubPanelTitle => "Script";

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		if (interactable)
		{
			MSBuild.text = CSProjectManager.MSBuildPath;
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

	public void ChangeMSbuildPath(string path)
	{
		CSProjectManager.MSBuildPath = path;
		UpdateInfo();
	}

	public void Choose_MSbuildPath()
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.initialDir = "";
		openFileName.title = "Choose MSBuild.exe";
		openFileName.filter = "MSBuild (MSBuild.exe)\0MSBuild.exe\0";
		openFileName.defExt = "exe";
		if (FileDialogue.GetOpenFileName(openFileName))
		{
			ChangeMSbuildPath(openFileName.file);
		}
	}

	public void OpenCSProject()
	{
		CSProjectManager.OpenCSProject();
	}

	public void OpenCSProjectFolder()
	{
		CSProjectManager.OpenCSProjectFolder();
	}
}
