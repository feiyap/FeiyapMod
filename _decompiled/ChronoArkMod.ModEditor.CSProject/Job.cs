using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ChronoArkMod.ModEditor.CSProject;

public class Job : IDisposable
{
	internal struct IO_COUNTERS
	{
		public ulong ReadOperationCount;

		public ulong WriteOperationCount;

		public ulong OtherOperationCount;

		public ulong ReadTransferCount;

		public ulong WriteTransferCount;

		public ulong OtherTransferCount;
	}

	public enum JobObjectInfoType
	{
		AssociateCompletionPortInformation = 7,
		BasicLimitInformation = 2,
		BasicUIRestrictions = 4,
		EndOfJobTimeInformation = 6,
		ExtendedLimitInformation = 9,
		SecurityLimitInformation = 5,
		GroupInformation = 11
	}

	internal struct JOBOBJECT_BASIC_LIMIT_INFORMATION
	{
		public long PerProcessUserTimeLimit;

		public long PerJobUserTimeLimit;

		public uint LimitFlags;

		public UIntPtr MinimumWorkingSetSize;

		public UIntPtr MaximumWorkingSetSize;

		public uint ActiveProcessLimit;

		public UIntPtr Affinity;

		public uint PriorityClass;

		public uint SchedulingClass;
	}

	internal struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
	{
		public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;

		public IO_COUNTERS IoInfo;

		public UIntPtr ProcessMemoryLimit;

		public UIntPtr JobMemoryLimit;

		public UIntPtr PeakProcessMemoryUsed;

		public UIntPtr PeakJobMemoryUsed;
	}

	public struct SECURITY_ATTRIBUTES
	{
		public uint nLength;

		public IntPtr lpSecurityDescriptor;

		public int bInheritHandle;
	}

	private IntPtr handle;

	private bool disposed;

	public static Job _instance;

	public static Job instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Job();
			}
			return _instance;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr CreateJobObject(IntPtr a, string lpName);

	[DllImport("kernel32.dll")]
	private static extern bool SetInformationJobObject(IntPtr hJob, JobObjectInfoType infoType, IntPtr lpJobObjectInfo, uint cbJobObjectInfoLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseHandle(IntPtr hObject);

	public Job()
	{
		handle = CreateJobObject(IntPtr.Zero, null);
		JOBOBJECT_BASIC_LIMIT_INFORMATION basicLimitInformation = new JOBOBJECT_BASIC_LIMIT_INFORMATION
		{
			LimitFlags = 8192u
		};
		JOBOBJECT_EXTENDED_LIMIT_INFORMATION structure = new JOBOBJECT_EXTENDED_LIMIT_INFORMATION
		{
			BasicLimitInformation = basicLimitInformation
		};
		int num = Marshal.SizeOf(typeof(JOBOBJECT_EXTENDED_LIMIT_INFORMATION));
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
		if (!SetInformationJobObject(handle, JobObjectInfoType.ExtendedLimitInformation, intPtr, (uint)num))
		{
			throw new Exception($"Unable to set information.  Error: {Marshal.GetLastWin32Error()}");
		}
	}

	public bool AddProcess(IntPtr processHandle)
	{
		return AssignProcessToJobObject(handle, processHandle);
	}

	public bool AddProcess(int processId)
	{
		return AddProcess(Process.GetProcessById(processId).Handle);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public void Close()
	{
		CloseHandle(handle);
		handle = IntPtr.Zero;
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			Close();
			disposed = true;
		}
	}
}
