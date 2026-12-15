using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace T75Mate
{
	internal class RawInputKeepAlive : Form
	{
		private struct RAWINPUTDEVICE
		{
			public ushort usUsagePage;

			public ushort usUsage;

			public uint dwFlags;

			public IntPtr hwndTarget;
		}

		private const int WM_INPUT = 255;

		private const uint RID_INPUT = 268435459u;

		private const uint RIDEV_INPUTSINK = 256u;

		private bool _ctrl;

		private bool _win;

		private IntPtr _lastDevice = IntPtr.Zero;

		[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern uint GetRawInputDeviceInfo(IntPtr hDevice, uint uiCommand, IntPtr pData, ref uint pcbSize);

		private const uint RIDI_DEVICENAME = 536870919u;

		private static string DevicePath(IntPtr h)
		{
			if (h == IntPtr.Zero)
			{
				return null;
			}
			try
			{
				uint size = 0u;
				GetRawInputDeviceInfo(h, 536870919u, IntPtr.Zero, ref size);
				if (size == 0u || size > 4096u)
				{
					return null;
				}
				IntPtr buf = Marshal.AllocHGlobal((int)size * 2);
				try
				{
					uint num = GetRawInputDeviceInfo(h, 536870919u, buf, ref size);
					if (num == uint.MaxValue)
					{
						return null;
					}
					return Marshal.PtrToStringUni(buf);
				}
				finally
				{
					Marshal.FreeHGlobal(buf);
				}
			}
			catch
			{
				return null;
			}
		}

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);

		[DllImport("user32.dll")]
		private static extern uint GetRawInputData(IntPtr hRawInput, uint uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);

		public RawInputKeepAlive()
		{
			FormBorderStyle = FormBorderStyle.None;
			StartPosition = FormStartPosition.Manual;
			ShowInTaskbar = false;
			TopMost = true;
			Opacity = 0.02;
			Bounds = new Rectangle(Screen.PrimaryScreen.Bounds.Right - 2, 2, 2, 2);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			RAWINPUTDEVICE[] array = new RAWINPUTDEVICE[1];
			array[0].usUsagePage = 1;
			array[0].usUsage = 6;
			array[0].dwFlags = 256u;
			array[0].hwndTarget = Handle;
			bool flag = RegisterRawInputDevices(array, 1u, (uint)Marshal.SizeOf(typeof(RAWINPUTDEVICE)));
			TrayContext.Log("rawinput register ok=" + flag + " err=" + Marshal.GetLastWin32Error());
		}

		protected override void WndProc(ref Message m)
		{
			try
			{
				if (m.Msg == 255)
				{
					uint pcbSize = 0u;
					uint num = (uint)Marshal.SizeOf(typeof(RAWINPUTDEVICE));
					GetRawInputData(m.LParam, 268435459u, IntPtr.Zero, ref pcbSize, (IntPtr.Size == 8) ? 40u : 28u);
					if (pcbSize != 0 && pcbSize < 4096)
					{
						IntPtr intPtr = Marshal.AllocHGlobal((int)pcbSize);
						try
						{
							uint rawInputData = GetRawInputData(m.LParam, 268435459u, intPtr, ref pcbSize, (IntPtr.Size == 8) ? 40u : 28u);
							if (rawInputData == pcbSize)
							{
								int num2 = Marshal.ReadInt32(intPtr, 0);
								if (num2 == 1)
								{
									IntPtr device = Marshal.ReadIntPtr(intPtr, 8);
									if (device != _lastDevice)
									{
										_lastDevice = device;
										string path = DevicePath(device);
										if (!string.IsNullOrEmpty(path))
										{
											KbProfile profile = KbProfiles.Match(path);
											if (profile != null && profile != KbProfiles.Current)
											{
												TrayContext.Log("raw device " + path);
												KbProfiles.SetCurrent(profile, "rawinput");
											}
										}
									}
									int num3 = ((IntPtr.Size == 8) ? 24 : 16);
									ushort num4 = (ushort)Marshal.ReadInt16(intPtr, num3);
									ushort num5 = (ushort)Marshal.ReadInt16(intPtr, num3 + 2);
									ushort vk = (ushort)Marshal.ReadInt16(intPtr, num3 + 6);
									bool flag = (num5 & 1) != 0;
									if (TrayContext.RawDebug)
									{
										TrayContext.Log("RAWDBG vk=0x" + vk.ToString("X2") + " up=" + flag + " make=0x" + num4.ToString("X2"));
									}
									HandleKey(vk, !flag);
									if (num4 == 0 && !flag)
									{
										TrayContext.Log("raw vk=0x" + vk.ToString("X2"));
									}
								}
							}
						}
						finally
						{
							Marshal.FreeHGlobal(intPtr);
						}
					}
				}
			}
			catch
			{
			}
			base.WndProc(ref m);
		}

		private void HandleKey(ushort vk, bool down)
		{
			bool full = KbProfiles.Current.FullFeatures;
			if (vk == 17 || vk == 162 || vk == 163)
			{
				if (down != _ctrl)
				{
					_ctrl = down;
					TrayContext.Log("raw ctrl=" + down);
					if (down)
					{
						if (!full && vk == 163)
						{
							TrayContext.ShowModPanel(-1);
						}
						else
						{
							TrayContext.ShowOsd();
						}
					}
				}
			}
			else if ((vk == 91 || vk == 92) && down != _win)
			{
				_win = down;
				TrayContext.Log("raw win=" + down);
				if (down)
				{
					TrayContext.ShowOsdOfPub("win");
				}
			}
		}
	}
}
