using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace T75Mate
{
	internal static class KbDetect
	{
		private struct SP_DEVICE_INTERFACE_DATA
		{
			public int cbSize;

			public Guid InterfaceClassGuid;

			public int Flags;

			public IntPtr Reserved;
		}

		private const int DIGCF_PRESENT = 2;

		private const int DIGCF_DEVICEINTERFACE = 16;

		private static int _cached = -1;

		private static int _tick = 0;

		private static List<string> _paths = null;

		private static int _pathsTick = 0;

		[DllImport("hid.dll")]
		private static extern void HidD_GetHidGuid(out Guid g);

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr SetupDiGetClassDevs(ref Guid g, IntPtr enumerator, IntPtr hwnd, int flags);

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool SetupDiEnumDeviceInterfaces(IntPtr set, IntPtr devInfo, ref Guid g, int index, ref SP_DEVICE_INTERFACE_DATA data);

		[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr set, ref SP_DEVICE_INTERFACE_DATA data, IntPtr detail, int size, out int needed, IntPtr info);

		[DllImport("setupapi.dll")]
		private static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);

		public static bool Present()
		{
			return PresentToken("vid_1a2c");
		}

		public static bool PresentToken(string token)
		{
			if (string.IsNullOrEmpty(token))
			{
				return false;
			}
			List<string> list = Paths();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		public static List<string> Paths()
		{
			int tickCount = Environment.TickCount;
			if (_paths != null && tickCount - _pathsTick < 5000 && tickCount >= _pathsTick)
			{
				return _paths;
			}
			List<string> list = ScanPaths();
			_paths = list;
			_pathsTick = tickCount;
			return list;
		}

		public static bool Scan()
		{
			List<string> list = ScanPaths();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].IndexOf("vid_1a2c", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		public static List<string> ScanPaths()
		{
			List<string> list = new List<string>();
			Guid g;
			HidD_GetHidGuid(out g);
			IntPtr intPtr = SetupDiGetClassDevs(ref g, IntPtr.Zero, IntPtr.Zero, 18);
			if (intPtr == IntPtr.Zero || intPtr == new IntPtr(-1))
			{
				return list;
			}
			try
			{
				SP_DEVICE_INTERFACE_DATA data = new SP_DEVICE_INTERFACE_DATA
				{
					cbSize = Marshal.SizeOf(typeof(SP_DEVICE_INTERFACE_DATA))
				};
				int num = 0;
				while (true)
				{
					bool flag = true;
					bool flag2 = true;
					if (!SetupDiEnumDeviceInterfaces(intPtr, IntPtr.Zero, ref g, num, ref data))
					{
						break;
					}
					SetLastError(0u);
					int needed;
					SetupDiGetDeviceInterfaceDetail(intPtr, ref data, IntPtr.Zero, 0, out needed, IntPtr.Zero);
					if (needed > 0)
					{
						IntPtr intPtr2 = Marshal.AllocHGlobal(needed);
						try
						{
							Marshal.WriteInt32(intPtr2, (IntPtr.Size == 8) ? 8 : 6);
							if (SetupDiGetDeviceInterfaceDetail(intPtr, ref data, intPtr2, needed, out needed, IntPtr.Zero))
							{
								string text = ReadPath(intPtr2, needed);
								if (!string.IsNullOrEmpty(text))
								{
									list.Add(text);
								}
							}
						}
						finally
						{
							Marshal.FreeHGlobal(intPtr2);
						}
					}
					num++;
				}
			}
			finally
			{
				SetupDiDestroyDeviceInfoList(intPtr);
			}
			return list;
		}

		private static string ReadPath(IntPtr buf, int needed)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			int num = ((IntPtr.Size == 8) ? 8 : 6);
			int num2 = (needed - num) / 2;
			if (num2 <= 0)
			{
				return null;
			}
			for (int i = 0; i < num2; i++)
			{
				char c = (char)Marshal.ReadInt16(buf, num + i * 2);
				if (c == '\0')
				{
					break;
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		[DllImport("kernel32.dll")]
		private static extern void SetLastError(uint code);
	}
}
