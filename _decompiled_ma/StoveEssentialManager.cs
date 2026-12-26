using System;
using System.Collections;
using System.Text;
using Stove.PCSDK.NET;
using UnityEngine;

[DisallowMultipleComponent]
public class StoveEssentialManager : MonoBehaviour
{
	private static StoveEssentialManager instance;

	[SerializeField]
	private string env;

	[SerializeField]
	private string appKey;

	[SerializeField]
	private string appSecret;

	[SerializeField]
	private string gameId;

	[SerializeField]
	private StovePCLogLevel logLevel;

	[SerializeField]
	private string logPath;

	[SerializeField]
	private float RunCallbacksIntervalInSeconds = 1f;

	private Coroutine runcallbacksCoroutine;

	[SerializeField]
	private GameObject LoadManagerObj;

	public static StoveEssentialManager Instance
	{
		get
		{
			if (instance == null)
			{
				return new GameObject("StoveEssentialManager").AddComponent<StoveEssentialManager>();
			}
			return instance;
		}
	}

	public StovePCUser User { get; private set; }

	public StovePCOwnership[] Ownerships { get; private set; }

	private void Awake()
	{
		if (instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		ProceedEssentialSteps();
	}

	private void OnDestroy()
	{
		if (runcallbacksCoroutine != null)
		{
			StopCoroutine(runcallbacksCoroutine);
			runcallbacksCoroutine = null;
		}
		StovePC.Uninitialize();
	}

	private IEnumerator RunCallbacks(float intervalSeconds)
	{
		WaitForSeconds wfs = new WaitForSeconds(intervalSeconds);
		while (true)
		{
			StovePC.RunCallback();
			yield return wfs;
		}
	}

	private void WriteLog(string log)
	{
		Debug.Log(log + Environment.NewLine);
	}

	private void ProceedEssentialSteps()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("ProceedEssentialSteps");
		stringBuilder.AppendFormat(" - nothing");
		WriteLog(stringBuilder.ToString());
		StovePCConfig config = new StovePCConfig
		{
			Env = env,
			AppKey = appKey,
			AppSecret = appSecret,
			GameId = gameId,
			LogLevel = logLevel,
			LogPath = logPath
		};
		StovePCCallback callback = new StovePCCallback
		{
			OnError = OnError,
			OnInitializationComplete = OnInitializationComplete,
			OnUser = OnUser,
			OnOwnership = OnOwnership
		};
		StovePCResult result = StovePC.Initialize(config, callback);
		HandleStoveCallResult(StovePCFunctionType.Initialize, result);
	}

	private void OnError(StovePCError error)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("OnError");
		stringBuilder.AppendFormat(" - error.FunctionType : {0}" + Environment.NewLine, error.FunctionType.ToString());
		stringBuilder.AppendFormat(" - error.Result : {0}" + Environment.NewLine, (int)error.Result);
		stringBuilder.AppendFormat(" - error.Message : {0}" + Environment.NewLine, error.Message);
		stringBuilder.AppendFormat(" - error.ExternalError : {0}", error.ExternalError.ToString());
		WriteLog(stringBuilder.ToString());
		StovePCFunctionType functionType = error.FunctionType;
		if (functionType == StovePCFunctionType.Initialize || (uint)(functionType - 2) <= 1u)
		{
			BeginQuitAppDueToError();
		}
	}

	private void OnInitializationComplete()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("OnInitializationComplete");
		stringBuilder.AppendFormat(" - nothing");
		WriteLog(stringBuilder.ToString());
		if (User.MemberNo == 0L)
		{
			StovePCResult user = StovePC.GetUser();
			HandleStoveCallResult(StovePCFunctionType.GetUser, user);
		}
	}

	private void OnUser(StovePCUser user)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("OnUser");
		stringBuilder.AppendFormat(" - user.MemberNo : {0}" + Environment.NewLine, user.MemberNo.ToString());
		stringBuilder.AppendFormat(" - user.Nickname : {0}" + Environment.NewLine, user.Nickname);
		WriteLog(stringBuilder.ToString());
		User = user;
		if (Ownerships == null)
		{
			StovePCResult ownership = StovePC.GetOwnership();
			HandleStoveCallResult(StovePCFunctionType.GetOwnership, ownership);
		}
	}

	private void OnOwnership(StovePCOwnership[] ownerships)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("OnOwnership");
		stringBuilder.AppendFormat(" - ownerships.Length : {0}" + Environment.NewLine, ownerships.Length);
		for (int i = 0; i < ownerships.Length; i++)
		{
			stringBuilder.AppendFormat(" - ownerships[{0}].GameId : {1}" + Environment.NewLine, i, ownerships[i].GameId);
			stringBuilder.AppendFormat(" - ownerships[{0}].GameCode : {1}" + Environment.NewLine, i, ownerships[i].GameCode);
			stringBuilder.AppendFormat(" - ownerships[{0}].OwnershipCode : {1}" + Environment.NewLine, i, ownerships[i].OwnershipCode);
			stringBuilder.AppendFormat(" - ownerships[{0}].PurchaseDate : {1}" + Environment.NewLine, i, ownerships[i].PurchaseDate);
			stringBuilder.AppendFormat(" - ownerships[{0}].MemberNo : {1}", i, ownerships[i].MemberNo.ToString());
			if (i < ownerships.Length - 1)
			{
				stringBuilder.AppendFormat(Environment.NewLine);
			}
		}
		WriteLog(stringBuilder.ToString());
		Ownerships = ownerships;
		bool flag = false;
		for (int j = 0; j < ownerships.Length; j++)
		{
			StovePCOwnership stovePCOwnership = ownerships[j];
			if (stovePCOwnership.MemberNo == User.MemberNo && stovePCOwnership.OwnershipCode == 1)
			{
				if (stovePCOwnership.GameId == gameId && stovePCOwnership.GameCode == 3)
				{
					flag = true;
				}
				if (stovePCOwnership.GameId == "CHRONO_ARK_DLC_01_IND" && stovePCOwnership.GameCode == 5)
				{
					CharacterSkinData.StoveSwimDLCCheck = true;
				}
				if (stovePCOwnership.GameId == "CHRONO_ARK_DLC_03_IND" && stovePCOwnership.GameCode == 5)
				{
					CharacterSkinData.StoveCasinoDLCCheck = true;
				}
			}
		}
		if (flag)
		{
			EnterGameWorld();
		}
		else
		{
			BeginQuitAppDueToOwnership();
		}
	}

	private void HandleStoveCallResult(StovePCFunctionType type, StovePCResult result)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("HandleStoveCallResult");
		stringBuilder.AppendFormat(" - type : {0}" + Environment.NewLine, type.ToString());
		stringBuilder.AppendFormat(" - result : {0}", result.ToString());
		WriteLog(stringBuilder.ToString());
		if (result == StovePCResult.NoError)
		{
			if (type == StovePCFunctionType.Initialize)
			{
				runcallbacksCoroutine = StartCoroutine(RunCallbacks(RunCallbacksIntervalInSeconds));
			}
		}
		else if (type == StovePCFunctionType.Initialize || (uint)(type - 2) <= 1u)
		{
			BeginQuitAppDueToError();
		}
	}

	private void BeginQuitAppDueToError()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("BeginQuitAppDueToError");
		stringBuilder.AppendFormat(" - nothing");
		WriteLog(stringBuilder.ToString());
		QuitApplication();
	}

	private void BeginQuitAppDueToOwnership()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("BeginQuitAppDueToOwnership");
		stringBuilder.AppendFormat(" - nothing");
		WriteLog(stringBuilder.ToString());
		StartCoroutine(Co_QuitApplication());
	}

	private void EnterGameWorld()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("EnterGameWorld");
		stringBuilder.AppendFormat(" - nothing");
		WriteLog(stringBuilder.ToString());
	}

	public void QuitApplication()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("QuitApplication");
		stringBuilder.AppendFormat(" - nothing");
		WriteLog(stringBuilder.ToString());
		Application.Quit();
	}

	private IEnumerator Co_QuitApplication()
	{
		LoadManagerObj.SetActive(value: true);
		yield return new WaitForSeconds(3f);
		PauseWindow.QuitGameDel();
	}
}
