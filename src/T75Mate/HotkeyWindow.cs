using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace T75Mate
{
	internal class HotkeyWindow : Form
	{
		private const int WM_HOTKEY = 786;

		private readonly Dictionary<int, HotkeySpec> _map = new Dictionary<int, HotkeySpec>();

		private Action<HotkeySpec> _onHotkey;

		private int _nextId = 4096;

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

		public HotkeyWindow()
		{
			FormBorderStyle = FormBorderStyle.None;
			ShowInTaskbar = false;
			WindowState = FormWindowState.Minimized;
			Opacity = 0.0;
			Visible = false;
		}

		protected override void SetVisibleCore(bool value)
		{
			base.SetVisibleCore(false);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
		}

		public void Register(List<HotkeySpec> hotkeys, Action<HotkeySpec> onHotkey)
		{
			RegisterCore(hotkeys, onHotkey);
		}

		private void RegisterCore(List<HotkeySpec> hotkeys, Action<HotkeySpec> onHotkey)
		{
			_onHotkey = onHotkey;
			if (!IsHandleCreated)
			{
				IntPtr handle = Handle;
			}
			foreach (HotkeySpec hotkey in hotkeys)
			{
				int num = _nextId++;
				bool flag = RegisterHotKey(Handle, num, hotkey.Modifiers, hotkey.VirtualKey);
				int lastWin32Error = Marshal.GetLastWin32Error();
				TrayContext.Log("register " + hotkey.Id + " mods=" + hotkey.Modifiers + " vk=0x" + hotkey.VirtualKey.ToString("X2") + " ok=" + flag + " err=" + lastWin32Error);
				if (flag)
				{
					_map[num] = hotkey;
					continue;
				}
				TrayContext.Balloon("T75Mate", "热键注册失败：" + ConfigLoader.ModsToString(hotkey.Modifiers) + "+" + (char)hotkey.VirtualKey + "（可能被其他程序占用）");
			}
		}

		public void UnregisterAll()
		{
			foreach (int item in new List<int>(_map.Keys))
			{
				try
				{
					UnregisterHotKey(Handle, item);
				}
				catch
				{
				}
			}
			_map.Clear();
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 786)
			{
				int num = m.WParam.ToInt32();
				TrayContext.Log("wm_hotkey id=" + num);
				HotkeySpec value;
				if (_map.TryGetValue(num, out value) && _onHotkey != null)
				{
					_onHotkey(value);
				}
			}
			else
			{
				base.WndProc(ref m);
			}
		}
	}
}
