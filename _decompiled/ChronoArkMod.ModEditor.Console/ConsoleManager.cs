using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using ChronoArkMod.ModEditor.CSProject;
using UnityEngine;

namespace ChronoArkMod.ModEditor.Console;

public static class ConsoleManager
{
	public struct LogInfo
	{
		public LogType type;

		public string message;

		public string stackTrace;

		public override string ToString()
		{
			if (_ShowLog.Contains(type))
			{
				string text = message;
				if (_Showstacktrace.Contains(type))
				{
					text = text + "\nStack trace:\n" + stackTrace;
				}
				return $"[{type}] {text}\n";
			}
			return "";
		}

		public ConsoleColor GetColor()
		{
			ConsoleColor result = ConsoleColor.Gray;
			switch (type)
			{
			case LogType.Error:
			case LogType.Assert:
			case LogType.Exception:
				result = ConsoleColor.DarkRed;
				break;
			case LogType.Warning:
				result = ConsoleColor.Yellow;
				break;
			}
			return result;
		}
	}

	public static TextWriter ConsoleWriter;

	public static FileStream ConsoleStream;

	public static string GameStarting = "[GameStarting]";

	private static HashSet<LogType> _ShowLog = new HashSet<LogType>();

	private static HashSet<LogType> _Showstacktrace = new HashSet<LogType>();

	public static List<LogInfo> LogInfos = new List<LogInfo>();

	public static void CreateConsole()
	{
		try
		{
			Application.logMessageReceived -= OnLogMessageReceived;
			AllocConsole();
			ConsoleWriter?.Close();
			SetConsoleOutputCP(65001u);
			ConsoleStream = System.Console.OpenStandardOutput() as FileStream;
			ConsoleWriter = new StreamWriter(ConsoleStream, new UTF8Encoding())
			{
				AutoFlush = true
			};
			Application.logMessageReceived += OnLogMessageReceived;
			Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.ScriptOnly);
			Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.ScriptOnly);
			ConsoleConfigApply();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void DestroyConsole()
	{
		FreeConsole();
		ClearConsole();
		ConsoleStream?.Close();
		ConsoleWriter?.Close();
		ConsoleWriter = null;
	}

	public static bool ReadConsoleConfig(string Config, string type)
	{
		return Config?.Contains(type) ?? false;
	}

	public static string SetConsoleConfig(string Original, string type, bool enable)
	{
		if (enable && !ReadConsoleConfig(Original, type))
		{
			return Original + type;
		}
		if (!enable && ReadConsoleConfig(Original, type))
		{
			return Original.Replace(type, "");
		}
		return Original;
	}

	public static string ShowLog(LogType type)
	{
		return $"[{type}ShowLog]";
	}

	public static string ShowStackTrace(LogType type)
	{
		return $"[{type}ShowStackTrace]";
	}

	private static void OnLogMessageReceived(string message, string stackTrace, LogType type)
	{
		LogInfo logInfo = new LogInfo
		{
			type = type,
			message = message,
			stackTrace = stackTrace
		};
		LogInfos.Add(logInfo);
		System.Console.ForegroundColor = logInfo.GetColor();
		ConsoleWriter?.Write(logInfo);
		ConsoleWriter?.Flush();
		System.Console.ForegroundColor = ConsoleColor.Gray;
	}

	public static void RefreshConsole()
	{
		System.Console.Clear();
		foreach (LogInfo logInfo in LogInfos)
		{
			System.Console.ForegroundColor = logInfo.GetColor();
			ConsoleWriter?.Write(logInfo);
			ConsoleWriter?.Flush();
			System.Console.ForegroundColor = ConsoleColor.Green;
		}
	}

	public static void ClearConsole()
	{
		System.Console.Clear();
		LogInfos.Clear();
	}

	public static void ConsoleConfigApply()
	{
		LogType[] array = new LogType[5]
		{
			LogType.Error,
			LogType.Assert,
			LogType.Warning,
			LogType.Log,
			LogType.Exception
		};
		foreach (LogType logType in array)
		{
			if (ReadConsoleConfig(CSProjectManager.ConsoleConfig, ShowLog(logType)))
			{
				_ShowLog.Add(logType);
			}
			else
			{
				_ShowLog.Remove(logType);
			}
			if (ReadConsoleConfig(CSProjectManager.ConsoleConfig, ShowStackTrace(logType)))
			{
				_Showstacktrace.Add(logType);
			}
			else
			{
				_Showstacktrace.Remove(logType);
			}
		}
	}

	[DllImport("kernel32.dll")]
	public static extern bool AllocConsole();

	[DllImport("kernel32.dll")]
	public static extern bool FreeConsole();

	[DllImport("kernel32.dll")]
	private static extern IntPtr SetConsoleOutputCP(uint codepage);
}
