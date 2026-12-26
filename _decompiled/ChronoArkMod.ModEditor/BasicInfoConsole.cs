using System;
using ChronoArkMod.ModEditor.CSProject;
using ChronoArkMod.ModEditor.Console;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class BasicInfoConsole : ModEditorSubPanel
{
	public Toggle ConsoleToggle;

	internal LogType[] ConsoleLogTypes = new LogType[0];

	public Toggle[] ShowLogs;

	public Toggle[] ShowStackTraces;

	public override string SubPanelTitle => "Log";

	public override bool interactable => true;

	public override void UpdateInfo()
	{
		if (!interactable)
		{
			return;
		}
		ConsoleToggle.SetNoCallback(ConsoleManager.ReadConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.GameStarting));
		if (ConsoleLogTypes.Length == 0)
		{
			ConsoleLogTypes = new LogType[5]
			{
				LogType.Error,
				LogType.Assert,
				LogType.Warning,
				LogType.Log,
				LogType.Exception
			};
			for (int i = 0; i < 5; i++)
			{
				ShowLogs[i].onValueChanged.RemoveAllListeners();
				LogType type = ConsoleLogTypes[i];
				ShowLogs[i].onValueChanged.AddListener(delegate(bool v)
				{
					ChangeConfig_ShowLog(type, v);
				});
				ShowStackTraces[i].onValueChanged.RemoveAllListeners();
				ShowStackTraces[i].onValueChanged.AddListener(delegate(bool v)
				{
					ChangeConfig_ShowStackTrace(type, v);
				});
			}
		}
		for (int num = 0; num < 5; num++)
		{
			ShowLogs[num].SetNoCallback(ConsoleManager.ReadConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.ShowLog(ConsoleLogTypes[num])));
			ShowStackTraces[num].SetNoCallback(ConsoleManager.ReadConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.ShowStackTrace(ConsoleLogTypes[num])));
		}
		ConsoleManager.ConsoleConfigApply();
	}

	public void ChangeConsoleToggle(bool V)
	{
		if (V)
		{
			try
			{
				ConsoleManager.CreateConsole();
				CSProjectManager.ConsoleConfig = ConsoleManager.SetConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.GameStarting, enable: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		else
		{
			base.confirmUI.Init("Restart to Disable Console?", "", delegate
			{
				try
				{
					CSProjectManager.ConsoleConfig = ConsoleManager.SetConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.GameStarting, enable: false);
					ConsoleManager.DestroyConsole();
					Application.Quit();
				}
				catch (Exception exception2)
				{
					Debug.LogException(exception2);
				}
			});
		}
		UpdateInfo();
	}

	public void ChangeConfig_ShowLog(LogType logType, bool New)
	{
		CSProjectManager.ConsoleConfig = ConsoleManager.SetConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.ShowLog(logType), New);
		UpdateInfo();
	}

	public void ChangeConfig_ShowStackTrace(LogType logType, bool New)
	{
		CSProjectManager.ConsoleConfig = ConsoleManager.SetConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.ShowStackTrace(logType), New);
		UpdateInfo();
	}

	public void RefreshConsole()
	{
		try
		{
			if (ConsoleManager.ReadConsoleConfig(CSProjectManager.ConsoleConfig, ConsoleManager.GameStarting))
			{
				ConsoleManager.RefreshConsole();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void ClearConsole()
	{
		try
		{
			ConsoleManager.ClearConsole();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}
}
