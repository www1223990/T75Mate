using System.Collections.Generic;

namespace T75Mate
{
	internal class Config
	{
		public List<HotkeySpec> Hotkeys = new List<HotkeySpec>();

		public List<OsdItem> CtrlOsd = new List<OsdItem>();

		public List<OsdItem> FnOsd = new List<OsdItem>();

		public List<OsdItem> WinOsd = new List<OsdItem>();

		public List<OsdItem> AltOsd = new List<OsdItem>();

		public List<OsdItem> ComboOsd = new List<OsdItem>();

		public List<OsdItem> WinCtrlOsd = new List<OsdItem>();

		public List<OsdItem> CtrlWinOsd = new List<OsdItem>();

		public List<OsdItem> WinShiftOsd = new List<OsdItem>();

		public List<OsdItem> WinAltOsd = new List<OsdItem>();

		public List<OsdItem> CtrlShiftOsd = new List<OsdItem>();

		public List<OsdItem> CtrlAltOsd = new List<OsdItem>();

		public bool EnableCtrlOsd = true;

		public bool EnableFnOsd = true;

		public bool EnableWinOsd = true;

		public bool EnableAltOsd = true;

		public bool DemoOnStart = false;

		public bool DebugWindow = false;

		public string RunOnStart = "";

		public bool SettingsOnStart = false;

		public bool LogKeys = false;

		public bool HoldMode = true;

		public bool RightCtrlFn = true;

		public int FnPanelMs = 3000;

		public int FnLayer = 1;

		public int OsdHoldMs = 2600;

		public string Title = "键盘拓展";

		public int AiVk = 0;

		public bool RequireKeyboard = true;

		public bool AutoStart = true;

		public string Browser = "";
	}
}
