using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace T75Mate
{
	internal class KeyboardHook : IDisposable
	{
		private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

		private struct KBDLLHOOKSTRUCT
		{
			public uint vkCode;

			public uint scanCode;

			public uint flags;

			public uint time;

			public IntPtr dwExtraInfo;
		}

		private const int WH_KEYBOARD_LL = 13;

		private const int WM_KEYDOWN = 256;

		private const int WM_KEYUP = 257;

		private const int WM_SYSKEYDOWN = 260;

		private const int WM_SYSKEYUP = 261;

		private readonly LowLevelKeyboardProc _proc;

		private IntPtr _hook = IntPtr.Zero;

		private bool _ctrlDown;

		private bool _altDown;

		private bool _shiftDown;

		private bool _winDown;

		private bool _aiArm;

		private int _winDownAt;

		public event Action<bool> CtrlStateChanged;

		public event Action<bool> WinStateChanged;

		public event Action<uint> MediaKeyPressed;

		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool UnhookWindowsHookEx(IntPtr hhk);

		[DllImport("user32.dll")]
		private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern IntPtr GetModuleHandle(string name);

		public KeyboardHook()
		{
			_proc = Callback;
		}

		public void Install()
		{
			_hook = SetWindowsHookEx(13, _proc, GetModuleHandle(null), 0u);
			if (_hook == IntPtr.Zero)
			{
				TrayContext.Balloon("键盘拓展", "键盘钩子安装失败，Ctrl 提示不可用。");
			}
		}

		internal void Reinstall()
		{
			try
			{
				if (_hook != IntPtr.Zero)
				{
					UnhookWindowsHookEx(_hook);
					_hook = IntPtr.Zero;
				}
			}
			catch
			{
			}
			Install();
		}

		private IntPtr Callback(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0)
			{
				int num = (int)wParam;
				bool flag = num == 256 || num == 260;
				bool flag2 = num == 257 || num == 261;
				if (flag || flag2)
				{
					KBDLLHOOKSTRUCT kBDLLHOOKSTRUCT = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
					uint vkCode = kBDLLHOOKSTRUCT.vkCode;
					if (flag)
					{
						TrayContext.Log("key vk=0x" + vkCode.ToString("X2") + " scan=0x" + kBDLLHOOKSTRUCT.scanCode.ToString("X2") + " flags=" + kBDLLHOOKSTRUCT.flags);
					}
					if (vkCode == 17 || vkCode == 162 || vkCode == 163)
					{
						bool ctrlDown = _ctrlDown;
						_ctrlDown = flag;
						if (ctrlDown != _ctrlDown && CtrlStateChanged != null)
						{
							CtrlStateChanged(_ctrlDown);
						}
					}
					else if (vkCode == 18 || vkCode == 160 || vkCode == 161)
					{
						_altDown = flag;
					}
					else if (vkCode == 16 || vkCode == 160 || vkCode == 161)
					{
						_shiftDown = flag;
					}
					else if (vkCode == 91 || vkCode == 92)
					{
						if (!flag && _aiArm)
						{
							_aiArm = false;
							_winDown = false;
							if (WinStateChanged != null)
							{
								WinStateChanged(false);
							}
							return (IntPtr)1;
						}
						bool winDown = _winDown;
						_winDown = flag;
						if (flag)
						{
							_winDownAt = Environment.TickCount;
						}
						if (winDown != _winDown && WinStateChanged != null)
						{
							WinStateChanged(_winDown);
						}
					}
					if (flag && vkCode >= 166 && vkCode <= 183 && MediaKeyPressed != null)
					{
						MediaKeyPressed(vkCode);
					}
				}
			}
			if (nCode >= 0)
			{
				int num2 = (int)wParam;
				if (num2 == 256 || num2 == 260)
				{
					uint vkCode2 = ((KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT))).vkCode;
					bool flag3 = vkCode2 == 91 || vkCode2 == 92 || vkCode2 == 17 || vkCode2 == 162 || vkCode2 == 163 || vkCode2 == 18 || vkCode2 == 164 || vkCode2 == 165 || vkCode2 == 16 || vkCode2 == 160 || vkCode2 == 161;
					if (TrayContext.LearnAi && !flag3 && TrayContext.T75FeaturesEnabled)
					{
						TrayContext.OnAiLearned(vkCode2);
						return (IntPtr)1;
					}
				}
			}
			if (nCode >= 0)
			{
				int num3 = (int)wParam;
				if ((num3 == 256 || num3 == 260) && TrayContext.T75FeaturesEnabled && AiKey.Enabled && TrayContext.AiVk == 0 && ((KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT))).vkCode == 68 && _winDown && Environment.TickCount - _winDownAt < 600)
				{
					_aiArm = true;
					ThreadPool.QueueUserWorkItem((object param0) =>
					{
						try
						{
							AiKey.Toggle();
						}
						catch
						{
						}
					});
					return (IntPtr)1;
				}
			}
			if (nCode >= 0 && TrayContext.T75FeaturesEnabled && !TrayContext.LearnAi && TrayContext.AiVk != 0)
			{
				int num4 = (int)wParam;
				bool flag4 = num4 == 256 || num4 == 260;
				bool flag5 = num4 == 257 || num4 == 261;
				if ((flag4 || flag5) && ((KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT))).vkCode == (uint)TrayContext.AiVk)
				{
					if (flag4)
					{
						TrayContext.Log("ai key down, swallow");
						ThreadPool.QueueUserWorkItem((object param0) =>
						{
							try
							{
								AiKey.Toggle();
							}
							catch
							{
							}
						});
					}
					return (IntPtr)1;
				}
			}
			if (nCode >= 0)
			{
				int num5 = (int)wParam;
				bool flag6 = num5 == 256 || num5 == 260;
				bool flag7 = num5 == 257 || num5 == 261;
				if (flag6 || flag7)
				{
					uint vkCode3 = ((KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT))).vkCode;
					if (TrayContext.RawHotkeyVks.Contains(vkCode3) && KbProfiles.Current.HotkeysEnabled && !TrayContext.KeyboardGated && !TrayContext.LearnAi && vkCode3 != (uint)TrayContext.AiVk)
					{
						if (flag6 && !TrayContext.RawKeySeen(vkCode3))
						{
							TrayContext.RunHotkeyByVk(vkCode3);
						}
						return (IntPtr)1;
					}
				}
			}
			return CallNextHookEx(_hook, nCode, wParam, lParam);
		}

		public void Dispose()
		{
			if (_hook != IntPtr.Zero)
			{
				UnhookWindowsHookEx(_hook);
				_hook = IntPtr.Zero;
			}
		}
	}
}
