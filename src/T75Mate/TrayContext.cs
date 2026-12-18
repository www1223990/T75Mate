using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace T75Mate
{
	internal static class TrayContext
	{
		internal static int AiVk = 0;

		internal static bool LearnAi = false;

		private static NotifyIcon _icon;

		private static int _lastOsdTick = 0;

		private static string _osdMode = "";

		private static System.Windows.Forms.Timer _osdTimer;

		private static Config _config;

		private static ActionRunner _runner;

		private static OsdForm _osd;

		private static Form _keepAlive;

		private static KeyboardHook _hook;

		internal static bool RawDebug = false;

		private static HotkeyWindow _window;

		public static string[] StartArgs = new string[0];

		public static bool LogKeys;

		internal static EventWaitHandle ShowSignal;

		private static uint _attachedThread = 0u;

		private static System.Windows.Forms.Timer _poll;

		private static bool _pollCtrl;

		private static bool _pollWin;

		private static int _lastModMask = 0;

		private static int _modPrimary = 0;

		private static bool _fnPanelUp;

		private static string _osdKind = "";

		private static int _fnHideAt = 0;

		internal static readonly HashSet<uint> RawHotkeyVks = new HashSet<uint>();

		internal static readonly Dictionary<uint, int> _rawSeen = new Dictionary<uint, int>();

		private static SettingsForm _settingsOpen;

		internal static Config Cfg
		{
			get
			{
				return _config;
			}
		}

		internal static bool KeyboardGated
		{
			get
			{
				try
				{
					return _config != null && _config.RequireKeyboard && !KbProfiles.Current.IsPresent();
				}
				catch
				{
					return false;
				}
			}
		}

		internal static bool T75FeaturesEnabled
		{
			get
			{
				return KbProfiles.Current.FullFeatures;
			}
		}

		[DllImport("user32.dll")]
		internal static extern IntPtr GetForegroundWindow();

		[DllImport("user32.dll")]
		private static extern IntPtr GetProcessWindowStation();

		[DllImport("user32.dll")]
		private static extern IntPtr GetThreadDesktop(int dwThreadId);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern bool GetUserObjectInformation(IntPtr hObj, int nIndex, StringBuilder pvInfo, int nLength, out int lpnLengthNeeded);

		[DllImport("kernel32.dll")]
		private static extern int GetCurrentThreadId();

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool OpenProcessToken(IntPtr h, uint acc, out IntPtr tok);

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool GetTokenInformation(IntPtr tok, int cls, IntPtr buf, int len, out int ret);

		[DllImport("kernel32.dll")]
		private static extern IntPtr GetCurrentProcess();

		[DllImport("kernel32.dll")]
		private static extern bool CloseHandle(IntPtr h);

		private static string ObjName(IntPtr h)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder(256);
				int lpnLengthNeeded;
				if (GetUserObjectInformation(h, 2, stringBuilder, 512, out lpnLengthNeeded))
				{
					return stringBuilder.ToString();
				}
			}
			catch
			{
			}
			return "?";
		}

		private static int IntegrityRid()
		{
			IntPtr tok = IntPtr.Zero;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				if (!OpenProcessToken(GetCurrentProcess(), 8u, out tok))
				{
					return -1;
				}
				int ret = 0;
				GetTokenInformation(tok, 25, IntPtr.Zero, 0, out ret);
				if (ret <= 0)
				{
					return -2;
				}
				intPtr = Marshal.AllocHGlobal(ret);
				int ret2 = 0;
				if (!GetTokenInformation(tok, 25, intPtr, ret, out ret2))
				{
					return -3;
				}
				IntPtr intPtr2 = Marshal.ReadIntPtr(intPtr);
				if (intPtr2 == IntPtr.Zero)
				{
					return -4;
				}
				int num = Marshal.ReadByte(intPtr2, 1);
				if (num <= 0)
				{
					return -5;
				}
				return Marshal.ReadInt32(intPtr2, 8 + (num - 1) * 4);
			}
			catch
			{
				return -6;
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (tok != IntPtr.Zero)
				{
					CloseHandle(tok);
				}
			}
		}

		private static string DiagEnv()
		{
			string text = ObjName(GetProcessWindowStation());
			string text2 = ObjName(GetThreadDesktop(GetCurrentThreadId()));
			string text3 = "-";
			string text4 = "-";
			string text5 = "-";
			try
			{
				text3 = Process.GetCurrentProcess().SessionId.ToString();
			}
			catch
			{
			}
			try
			{
				WindowsIdentity current = WindowsIdentity.GetCurrent();
				text4 = current.Name;
				WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
				text5 = windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator).ToString();
			}
			catch
			{
			}
			return "diag ws=" + text + " desk=" + text2 + " sid=" + text3 + " user=" + text4 + " admin=" + text5 + " il=0x" + IntegrityRid().ToString("X4");
		}

		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr OpenInputDesktop(int dwFlags, bool fInherit, int dwDesiredAccess);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool CloseDesktop(IntPtr hDesktop);

		private static string InputDeskName()
		{
			try
			{
				IntPtr intPtr = OpenInputDesktop(0, false, 1);
				if (intPtr == IntPtr.Zero)
				{
					return "ERR" + Marshal.GetLastWin32Error();
				}
				string result = ObjName(intPtr);
				CloseDesktop(intPtr);
				return result;
			}
			catch
			{
				return "EX";
			}
		}

		internal static void OnAiLearned(uint vk)
		{
			LearnAi = false;
			AiVk = (int)vk;
			if (_config != null)
			{
				_config.AiVk = (int)vk;
				ConfigLoader.Save(_config);
			}
			Log("ai key learned vk=0x" + vk.ToString("X2"));
			try
			{
				Balloon("键盘拓展", "AI 键已设为 VK 0x" + vk.ToString("X2"));
			}
			catch
			{
			}
		}

		internal static void Log(string msg)
		{
			try
			{
				File.AppendAllText(Path.Combine(ConfigLoader.Dir, "run.log"), DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + "\r\n");
			}
			catch
			{
			}
		}

		public static void Balloon(string title, string text)
		{
			if (_icon != null)
			{
				_icon.BalloonTipTitle = title;
				_icon.BalloonTipText = text;
				_icon.ShowBalloonTip(2500);
			}
		}

		[STAThread]
		public static void Main(string[] args)
		{
			StartArgs = args ?? new string[0];
			Log("main enter args=" + StartArgs.Length);
			Log(DiagEnv());
			bool createdNew;
			using (new Mutex(true, "T75Mate_SingleInstance", out createdNew))
			{
				Log("mutex created=" + createdNew);
				if (!createdNew)
				{
					try
					{
						using (EventWaitHandle eventWaitHandle = EventWaitHandle.OpenExisting("T75Mate_ShowSettings"))
						{
							eventWaitHandle.Set();
							return;
						}
					}
					catch
					{
						return;
					}
				}
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Run();
			}
		}

		private static void Run()
		{
			AppDomain.CurrentDomain.UnhandledException += (object s, UnhandledExceptionEventArgs e) =>
			{
				Log("UNHANDLED " + e.ExceptionObject);
			};
			Application.ThreadException += (object s, ThreadExceptionEventArgs e) =>
			{
				Log("THREADEX " + e.Exception);
			};
			_config = ConfigLoader.Load();
			AiVk = _config.AiVk;
			KbProfiles.Refresh();
			Log("keyboard profile=" + KbProfiles.Current.Id + " present=" + KbProfiles.Current.IsPresent());
			RebuildRawSet();
			LogKeys = _config.LogKeys;
			RebuildRawSet();
			Log("start hotkeys=" + _config.Hotkeys.Count + " ctrlOsd=" + _config.CtrlOsd.Count + " title=" + _config.Title);
			_runner = new ActionRunner();
			_osd = new OsdForm(_config.Title);
			_icon = new NotifyIcon();
			_icon.Icon = MakeIcon();
			_icon.Text = "键盘拓展";
			_icon.Visible = true;
			System.Windows.Forms.Timer iconFix = new System.Windows.Forms.Timer();
			iconFix.Interval = 3000;
			int _iconTries = 0;
			iconFix.Tick += (object param0, EventArgs param1) =>
			{
				_iconTries++;
				try
				{
					if (_icon != null)
					{
						_icon.Visible = false;
						_icon.Visible = true;
					}
				}
				catch
				{
				}
				if (_iconTries >= 8)
				{
					iconFix.Stop();
					iconFix.Dispose();
				}
			};
			iconFix.Start();
			ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
			ToolStripMenuItem miKb = new ToolStripMenuItem("当前键盘：" + KbProfiles.Current.Name);
			miKb.Enabled = false;
			contextMenuStrip.Items.Add(miKb);
			contextMenuStrip.Opening += (object param0, CancelEventArgs param1) =>
			{
				miKb.Text = "当前键盘：" + KbProfiles.Current.Name;
			};
			contextMenuStrip.Items.Add(new ToolStripSeparator());
			contextMenuStrip.Items.Add("设置…", null, (object param0, EventArgs param1) =>
			{
				OpenSettings();
			});
			contextMenuStrip.Items.Add("打开配置文件", null, (object param0, EventArgs param1) =>
			{
				Process.Start("notepad.exe", ConfigLoader.PathName);
			});
			contextMenuStrip.Items.Add("重新加载配置", null, (object param0, EventArgs param1) =>
			{
				Reload();
			});
			contextMenuStrip.Items.Add("测试 Ctrl 面板", null, (object param0, EventArgs param1) =>
			{
				ShowOsdOf("ctrl");
			});
			contextMenuStrip.Items.Add("测试 Win 面板", null, (object param0, EventArgs param1) =>
			{
				ShowOsdOf("win");
			});
			contextMenuStrip.Items.Add("测试 Alt 面板", null, (object param0, EventArgs param1) =>
			{
				ShowOsdOf("alt");
			});
			contextMenuStrip.Items.Add("测试 Fn 面板", null, (object param0, EventArgs param1) =>
			{
				ShowOsdOf("fn");
			});
			ToolStripMenuItem miFnLayer = new ToolStripMenuItem("Fn 层面板显示");
			ToolStripMenuItem[] fnMenus = new ToolStripMenuItem[4];
			for (int fnIndex = 1; fnIndex <= 3; fnIndex++)
			{
				int fnLayerValue = fnIndex;
				ToolStripMenuItem fnMenu = new ToolStripMenuItem("显示 Fn" + fnIndex);
				fnMenu.Checked = _config != null && _config.FnLayer == fnLayerValue;
				fnMenu.Click += (object param0, EventArgs param1) =>
				{
					if (_config != null)
					{
						_config.FnLayer = fnLayerValue;
						ConfigLoader.Save(_config);
					}
					for (int k = 1; k <= 3; k++)
					{
						if (fnMenus[k] != null)
						{
							fnMenus[k].Checked = (k == fnLayerValue);
						}
					}
					Balloon("键盘拓展", "Fn 面板将显示 Fn" + fnLayerValue);
				};
				fnMenus[fnIndex] = fnMenu;
				miFnLayer.DropDownItems.Add(fnMenu);
			}
			contextMenuStrip.Items.Add(miFnLayer);
			contextMenuStrip.Opening += (object param0, CancelEventArgs param1) =>
			{
				for (int k = 1; k <= 3; k++)
				{
					if (fnMenus[k] != null)
					{
						fnMenus[k].Checked = (_config != null && _config.FnLayer == k);
					}
				}
			};
			contextMenuStrip.Items.Add("从 Aula Hub 同步 Fn 三层…", null, (object param0, EventArgs param1) =>
			{
				try
				{
					List<OsdItem>[] list = AulaSync.SyncWin60(KbProfiles.Win60HEPro.Rows);
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					for (int l = 1; l <= 3; l++)
					{
						if (list[l] == null)
						{
							list[l] = new List<OsdItem>();
						}
						AulaLayers.SaveLayer("win60hepro", l, list[l]);
						if (l == 1)
						{
							num = list[l].Count;
						}
						else if (l == 2)
						{
							num2 = list[l].Count;
						}
						else
						{
							num3 = list[l].Count;
						}
					}
					MessageBox.Show("已同步：Fn1 " + num + " 个，Fn2 " + num2 + " 个，Fn3 " + num3 + " 个。\n提示：可在本菜单“Fn 层面板显示”里切换右 Ctrl 面板显示的层。", "键盘拓展");
				}
				catch (Exception ex)
				{
					MessageBox.Show("同步失败：" + ex.Message + "\n请确认 Aula Hub 已打开并停在“改键设置”页面。", "键盘拓展");
				}
			});
			contextMenuStrip.Items.Add("快捷键总览…", null, (object param0, EventArgs param1) =>
			{
				ShowPanels();
			});
			ToolStripMenuItem miAuto = new ToolStripMenuItem("开机自启动");
			miAuto.CheckOnClick = false;
			miAuto.Checked = _config != null && _config.AutoStart;
			miAuto.Click += (object param0, EventArgs param1) =>
			{
				bool flag = !miAuto.Checked;
				if (!SetAutoStart(flag))
				{
					Balloon("键盘拓展", "切换失败，请以管理员运行安装脚本后再试");
				}
				else
				{
					miAuto.Checked = flag;
					if (_config != null)
					{
						_config.AutoStart = flag;
						ConfigLoader.Save(_config);
					}
					Balloon("键盘拓展", flag ? "已开启开机自启动" : "已关闭开机自启动");
				}
			};
			contextMenuStrip.Items.Add(miAuto);
			ToolStripMenuItem miGat = new ToolStripMenuItem("仅在检测到当前键盘时生效");
			miGat.CheckOnClick = false;
			miGat.Checked = _config != null && _config.RequireKeyboard;
			miGat.Click += (object param0, EventArgs param1) =>
			{
				bool flag = !miGat.Checked;
				miGat.Checked = flag;
				if (_config != null)
				{
					_config.RequireKeyboard = flag;
					ConfigLoader.Save(_config);
				}
				string name = KbProfiles.Current.Name;
				string text = ((!flag) ? "已关闭键盘检测" : (KbProfiles.Current.IsPresent() ? ("已开启：当前检测到 " + name) : ("已开启：当前未检测到 " + name + "，热键暂停")));
				Balloon("键盘拓展", text);
			};
			contextMenuStrip.Items.Add(miGat);
			contextMenuStrip.Items.Add("学习 AI 键（按下你要用的那个键）", null, (object param0, EventArgs param1) =>
			{
				LearnAi = true;
				Balloon("键盘拓展", "请现在按一下 AI 键");
			});
			contextMenuStrip.Items.Add(new ToolStripSeparator());
			ToolStripMenuItem aiItem = new ToolStripMenuItem("AI 键开关 DeepSeek Harness");
			aiItem.Checked = AiKey.Enabled;
			aiItem.Click += (object param0, EventArgs param1) =>
			{
				AiKey.Enabled = !AiKey.Enabled;
				aiItem.Checked = AiKey.Enabled;
				Log("aikey enabled=" + AiKey.Enabled);
				Balloon("键盘拓展", AiKey.Enabled ? "AI 键：已开启开关 DSH" : "AI 键：已关闭");
			};
			contextMenuStrip.Items.Add(aiItem);
			contextMenuStrip.Items.Add(new ToolStripSeparator());
			contextMenuStrip.Items.Add("退出", null, (object param0, EventArgs param1) =>
			{
				Exit();
			});
			_icon.ContextMenuStrip = contextMenuStrip;
			_icon.DoubleClick += (object param0, EventArgs param1) =>
			{
				OpenSettings();
			};
			_window = new HotkeyWindow();
			_window.Register(_config.Hotkeys, (HotkeySpec hk) =>
			{
				if (KeyboardGated || !KbProfiles.Current.HotkeysEnabled)
				{
					Log("hotkey gated (no keyboard / profile has no hotkeys) " + hk.Id);
				}
				else
				{
					Log("hotkey " + hk.Id + " type=" + hk.ActionType);
					HideOsd();
					_runner.Run(hk);
				}
			});
			_hook = new KeyboardHook();
			_hook.Install();
			Log("hook installed");
			StartPolling();
			Thread thread = new Thread(() =>
			{
				int num = 0;
				while (true)
				{
					bool flag = true;
					try
					{
						ModTick();
						try
						{
							string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "profile\\show.flag");
							if (File.Exists(path))
							{
								File.Delete(path);
								Log("file trigger");
								ShowOsd();
							}
						}
						catch
						{
						}
						num++;
						if (num % 375 == 0)
						{
							try
							{
								if (_hook != null)
								{
									if (_window != null && _window.InvokeRequired)
									{
										_window.BeginInvoke((Action)(() =>
										{
											try
											{
												_hook.Reinstall();
												Log("hook reinstalled(ui)");
											}
											catch
											{
											}
										}));
									}
									else
									{
										_hook.Reinstall();
										Log("hook reinstalled(ui)");
									}
								}
							}
							catch
							{
							}
						}
						if (num % 600 == 0)
						{
							Log("hb alive ws=" + ObjName(GetProcessWindowStation()) + " desk=" + ObjName(GetThreadDesktop(GetCurrentThreadId())) + " inputDesk=" + InputDeskName() + " fg=" + GetForegroundWindow());
						}
					}
					catch
					{
					}
					Thread.Sleep(40);
				}
			});
			thread.IsBackground = true;
			thread.Start();
			try
			{
				Rectangle bounds = Screen.PrimaryScreen.Bounds;
				_keepAlive = new RawInputKeepAlive();
				_keepAlive.FormBorderStyle = FormBorderStyle.None;
				_keepAlive.StartPosition = FormStartPosition.Manual;
				_keepAlive.Bounds = new Rectangle(bounds.Right - 2, 2, 2, 2);
				_keepAlive.ShowInTaskbar = false;
				_keepAlive.TopMost = true;
				_keepAlive.Opacity = 0.02;
				_keepAlive.Show();
				Log("keepalive shown " + _keepAlive.Bounds);
			}
			catch (Exception ex)
			{
				Log("keepalive fail " + ex.Message);
			}
			try
			{
				ShowSignal = new EventWaitHandle(false, EventResetMode.AutoReset, "T75Mate_ShowSettings");
				Thread thread2 = new Thread(() =>
				{
					while (true)
					{
						bool flag = true;
						try
						{
							ShowSignal.WaitOne();
						}
						catch (Exception ex3)
						{
							Log("wait err " + ex3.Message);
							break;
						}
						try
						{
							if (_window != null && _window.IsHandleCreated)
							{
								_window.BeginInvoke((Action)(() =>
								{
									OpenSettings();
								}));
							}
						}
						catch (Exception ex4)
						{
							Log("invoke err " + ex4.Message);
						}
					}
				});
				thread2.IsBackground = true;
				thread2.Start();
				Log("show-signal ready");
			}
			catch (Exception ex2)
			{
				Log("show-signal failed " + ex2);
			}
			if (!string.IsNullOrEmpty(_config.RunOnStart))
			{
				foreach (HotkeySpec hotkey in _config.Hotkeys)
				{
					if (hotkey.Id == _config.RunOnStart)
					{
						Log("runOnStart " + hotkey.Id);
						_runner.Run(hotkey);
						break;
					}
				}
			}
			if (_config.DebugWindow)
			{
				Form form = new Form();
				form.Text = "键盘拓展 测试窗口";
				form.StartPosition = FormStartPosition.CenterScreen;
				form.Size = new Size(360, 160);
				form.TopMost = true;
				form.Show();
				Log(string.Concat("debug window shown bounds=", form.Bounds, " desktop=", Environment.UserInteractive));
			}
			if (_config.DemoOnStart)
			{
				Log("demo osd");
				ShowOsd();
				Log(string.Concat("osd bounds=", _osd.Bounds, " visible=", _osd.Visible, " handle=", _osd.Handle, " topmost=", _osd.TopMost, " region=", _osd.Region != null));
			}
			if (_config.SettingsOnStart || Array.IndexOf(StartArgs, "--settings") >= 0)
			{
				Log("will open settings");
				System.Windows.Forms.Timer t = new System.Windows.Forms.Timer
				{
					Interval = 400
				};
				t.Tick += (object param0, EventArgs param1) =>
				{
					t.Stop();
					t.Dispose();
					OpenSettings();
					Log("settings opened");
				};
				t.Start();
			}
			Balloon("键盘拓展 已启动", "热键 " + _config.Hotkeys.Count + " 个；按住 Ctrl 显示快捷键提示。");
			Application.Run(_window);
		}

		internal static void ShowOsdDemo()
		{
			ShowOsd();
		}

		private static void AttachToForeground()
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow == IntPtr.Zero)
			{
				return;
			}
			uint lpdwProcessId;
			uint windowThreadProcessId = GetWindowThreadProcessId(foregroundWindow, out lpdwProcessId);
			uint currentThreadId = (uint)GetCurrentThreadId();
			if (windowThreadProcessId != 0 && windowThreadProcessId != currentThreadId)
			{
				if (_attachedThread != 0 && _attachedThread != windowThreadProcessId)
				{
					AttachThreadInput(currentThreadId, _attachedThread, false);
					_attachedThread = 0u;
				}
				if (_attachedThread != windowThreadProcessId && AttachThreadInput(currentThreadId, windowThreadProcessId, true))
				{
					_attachedThread = windowThreadProcessId;
					Log("attach fg thread=" + windowThreadProcessId);
				}
			}
		}

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

		[DllImport("user32.dll")]
		private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

		[DllImport("user32.dll")]
		private static extern short GetAsyncKeyState(int vKey);

		private static bool KeyDown(int vk)
		{
			return (GetAsyncKeyState(vk) & 0x8000) != 0;
		}

		private static void StartPolling()
		{
			if (_poll != null)
			{
				_poll.Stop();
				_poll.Dispose();
			}
			_poll = new System.Windows.Forms.Timer();
			_poll.Interval = 60;
			_poll.Tick += (object param0, EventArgs param1) =>
			{
				if (_window == null || !_window.IsHandleCreated)
				{
					return;
				}
				try
				{
					ModTick();
				}
				catch
				{
				}
			};
			_poll.Start();
			Log("polling started");
		}

		internal static void ShowOsd()
		{
			ShowModPanel(1);
		}

		internal static void ShowOsdOfPub(string mode)
		{
			ShowOsdOf(mode);
		}

		private static void ShowOsdOf(string mode)
		{
			if (_config == null)
			{
				return;
			}
			if (_window != null && _window.InvokeRequired)
			{
				try
				{
					_window.BeginInvoke((Action)(() =>
					{
						ShowOsdOf(mode);
					}));
					return;
				}
				catch
				{
					return;
				}
			}
			int mask = 1;
			if (mode == "win")
			{
				mask = 8;
			}
			else if (mode == "alt")
			{
				mask = 4;
			}
			else if (mode == "fn")
			{
				mask = -1;
			}
			ShowModPanel(mask);
		}

		private static string ComboGroup(int mask, int pbit)
		{
			bool flag = (mask & 8) != 0;
			bool flag2 = (mask & 1) != 0;
			bool flag3 = (mask & 2) != 0;
			bool flag4 = (mask & 4) != 0;
			int num = (flag ? 1 : 0) + (flag2 ? 1 : 0) + (flag3 ? 1 : 0) + (flag4 ? 1 : 0);
			if (num < 2)
			{
				return null;
			}
			if (flag && flag2)
			{
				return (pbit == 8) ? "winctrl" : "ctrlwin";
			}
			if (flag && flag3)
			{
				return "winshift";
			}
			if (flag && flag4)
			{
				return "winalt";
			}
			if (flag2 && flag3)
			{
				return "ctrlshift";
			}
			if (flag2 && flag4)
			{
				return "ctrlalt";
			}
			return null;
		}

		private static string GroupTitle(string grp)
		{
			switch (grp)
			{
			case "winctrl":
				return "Win+Ctrl 组合键（Win 先按）";
			case "ctrlwin":
				return "Ctrl+Win 组合键（Ctrl 先按）";
			case "winshift":
				return "Win+Shift 组合键";
			case "winalt":
				return "Win+Alt 组合键";
			case "ctrlshift":
				return "Ctrl+Shift 组合键";
			case "ctrlalt":
				return "Ctrl+Alt 组合键";
			default:
				return "组合键";
			}
		}

		private static void ModTick()
		{
			if (_config == null || _window == null || !_window.IsHandleCreated)
			{
				return;
			}
			KbProfiles.Refresh();
			bool full = T75FeaturesEnabled;
			if (full && KeyboardGated)
			{
				return;
			}
			if (_osdKind == "fn" && _fnHideAt != 0 && Environment.TickCount - _fnHideAt >= 0)
			{
				_fnHideAt = 0;
				_lastModMask = 0;
				Log("fn panel auto hide");
				HideOsd();
				_osdKind = "";
				return;
			}
			bool flag = KeyDown(163);
			bool flag2 = KeyDown(17) || KeyDown(162) || flag;
			bool flag3 = KeyDown(16) || KeyDown(160) || KeyDown(161);
			bool flag4 = KeyDown(18) || KeyDown(164) || KeyDown(165);
			bool flag5 = KeyDown(91) || KeyDown(92);
			bool flag6 = flag && !flag3 && !flag4 && !flag5;
			if (flag6 && (_config.RightCtrlFn || !full))
			{
				if (!_fnPanelUp)
				{
					_fnPanelUp = true;
					_lastModMask = -1;
					Log("rctrl -> fn panel");
					ShowModPanel(-1);
				}
				return;
			}
			_fnPanelUp = false;
			int num = 0;
			if (flag2 && !flag6)
			{
				num |= 1;
			}
			if (flag3)
			{
				num |= 2;
			}
			if (flag4)
			{
				num |= 4;
			}
			if (flag5)
			{
				num |= 8;
			}
			switch (num)
			{
			case 2:
				if (_lastModMask != 2)
				{
					_lastModMask = 2;
					if (_osd != null && _osdKind != "fn")
					{
						HideOsd();
					}
				}
				break;
			case 0:
			{
				if (_lastModMask == 0)
				{
					break;
				}
				int lastModMask = _lastModMask;
				_lastModMask = 0;
				if (_osd == null)
				{
					break;
				}
				if (_osdKind == "fn")
				{
					if (lastModMask == -1)
					{
						int num2 = ((_config.FnPanelMs > 0) ? _config.FnPanelMs : 3000);
						Log("fn panel released, keep " + num2 + "ms");
						_fnHideAt = Environment.TickCount + num2;
					}
				}
				else
				{
					Log("mods released");
					HideOsd();
				}
				break;
			}
			default:
				if (num == 0)
				{
					_modPrimary = 0;
				}
				else if (_lastModMask == 0)
				{
					_modPrimary = num;
				}
				if (num != _lastModMask)
				{
					_lastModMask = num;
					ShowModPanel(num);
				}
				break;
			}
		}

		private static string MaskTitle(int m)
		{
			List<string> list = new List<string>();
			if ((m & 1) != 0)
			{
				list.Add("Ctrl");
			}
			if ((m & 8) != 0)
			{
				list.Add("Win");
			}
			if ((m & 4) != 0)
			{
				list.Add("Alt");
			}
			if ((m & 2) != 0)
			{
				list.Add("Shift");
			}
			return string.Join("+", list.ToArray());
		}

		internal static void RebuildRawSet()
		{
			RawHotkeyVks.Clear();
			if (_config == null)
			{
				return;
			}
			foreach (HotkeySpec hotkey in _config.Hotkeys)
			{
				if (hotkey.Modifiers == 0 && hotkey.VirtualKey != 0)
				{
					RawHotkeyVks.Add(hotkey.VirtualKey);
				}
			}
			Log("raw hotkeys=" + RawHotkeyVks.Count);
		}

		internal static bool RawKeySeen(uint vk)
		{
			int tickCount = Environment.TickCount;
			int value;
			if (_rawSeen.TryGetValue(vk, out value) && tickCount - value < 450)
			{
				return true;
			}
			_rawSeen[vk] = tickCount;
			return false;
		}

		internal static bool QueryAutoStart()
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo("schtasks.exe", "/query /tn T75Mate /fo LIST");
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardOutput = true;
				processStartInfo.CreateNoWindow = true;
				using (Process process = Process.Start(processStartInfo))
				{
					string text = process.StandardOutput.ReadToEnd();
					process.WaitForExit(4000);
					return text.IndexOf("Disabled", StringComparison.OrdinalIgnoreCase) < 0;
				}
			}
			catch
			{
				return true;
			}
		}

		internal static bool SetAutoStart(bool on)
		{
			try
			{
				string arguments = "/change /tn T75Mate " + (on ? "/enable" : "/disable");
				ProcessStartInfo processStartInfo = new ProcessStartInfo("schtasks.exe", arguments);
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				using (Process process = Process.Start(processStartInfo))
				{
					process.WaitForExit(6000);
					return process.ExitCode == 0;
				}
			}
			catch (Exception ex)
			{
				Log("autostart fail: " + ex.Message);
				return false;
			}
		}

		internal static bool RunHotkeyByVk(uint vk)
		{
			if (KeyboardGated || !KbProfiles.Current.HotkeysEnabled)
			{
				return false;
			}
			if (_config == null)
			{
				return false;
			}
			foreach (HotkeySpec hotkey in _config.Hotkeys)
			{
				if (hotkey.VirtualKey == vk && hotkey.Modifiers == 0)
				{
					Log("hotkey(raw) " + hotkey.Id + " type=" + hotkey.ActionType);
					HideOsd();
					if (_runner != null)
					{
						_runner.Run(hotkey);
					}
					return true;
				}
			}
			return false;
		}

		private static void ShowPanels()
		{
			try
			{
				using (PanelsForm panelsForm = new PanelsForm())
				{
					panelsForm.ShowDialog();
				}
			}
			catch (Exception ex)
			{
					MessageBox.Show("打开快捷键总览失败：" + ex.Message, "键盘拓展");
			}
		}

		internal static List<OsdItem> PanelItems(string mode)
		{
			List<OsdItem> list = new List<OsdItem>();
			Config config = ((_config != null) ? _config : ConfigLoader.Load());
			if (config == null)
			{
				return list;
			}
			switch (mode)
			{
			case "fn":
				if (!T75FeaturesEnabled)
				{
					list.AddRange(KbProfiles.Current.NewFnItems());
					return list;
				}
				list.AddRange(config.FnOsd);
				MergeFnHotkeys(list, config);
				return list;
			default:
			{
				int num;
				int num2;
				List<OsdItem> list2;
				switch (mode)
				{
				case "alt":
					num = 4;
					goto IL_0121;
				default:
					num = 1;
					goto IL_0121;
				case "win":
					num = 8;
					goto IL_0121;
				case "ctrlalt":
					break;
					IL_0121:
					num2 = num;
					if (mode == "win")
					{
						list2 = config.WinOsd;
					}
					else
					{
						list2 = ((mode == "alt") ? config.AltOsd : config.CtrlOsd);
					}
					foreach (OsdItem item in list2)
					{
						if ((item.Mask & num2) != 0)
						{
							list.Add(item);
						}
					}
					if (T75FeaturesEnabled)
					{
						foreach (HotkeySpec hotkey in config.Hotkeys)
						{
							uint num3 = hotkey.Modifiers & 0xF;
							int num4 = 0;
							if ((num3 & 2) != 0)
							{
								num4 |= 1;
							}
							if ((num3 & 4) != 0)
							{
								num4 |= 2;
							}
							if ((num3 & 1) != 0)
							{
								num4 |= 4;
							}
							if ((num3 & 8) != 0)
							{
								num4 |= 8;
							}
							if ((num4 & num2) != 0)
							{
								list.Add(new OsdItem
								{
									Combo = SettingsForm.Describe(hotkey),
									Desc = SettingsForm.ActionName(hotkey.ActionType),
									Vk = hotkey.VirtualKey,
									Mask = num4
								});
							}
						}
					}
					return list;
				}
				break;
			}
			case "winctrl":
			case "ctrlwin":
			case "winshift":
			case "winalt":
			case "ctrlshift":
				break;
			}
			foreach (OsdItem item2 in config.ComboOsd)
			{
				if (item2.Group == mode)
				{
					list.Add(item2);
				}
			}
			return list;
		}

		private static void MergeFnHotkeys(List<OsdItem> list, Config cfg)
		{
			if (cfg == null)
			{
				return;
			}
			foreach (HotkeySpec hotkey in cfg.Hotkeys)
			{
				if (hotkey.Modifiers != 0 || hotkey.ActionType == "osd")
				{
					continue;
				}
				string combo = (string.IsNullOrEmpty(hotkey.Label) ? ("Fn+VK_0x" + hotkey.VirtualKey.ToString("X2")) : hotkey.Label);
				OsdItem osdItem = new OsdItem();
				osdItem.Combo = combo;
				string text = ((hotkey.Target == null) ? "" : hotkey.Target);
				if (text.StartsWith("http"))
				{
					try
					{
						text = new Uri(text).Host.Replace("www.", "");
					}
					catch
					{
					}
				}
				else
				{
					int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
					if (num >= 0)
					{
						text = text.Substring(num + 1);
					}
				}
				string text2 = text.ToLowerInvariant();
				if (text2.IndexOf("bilibili") >= 0)
				{
					text = "B站";
				}
				else if (text2.IndexOf("deepseek") >= 0)
				{
					text = "DS";
				}
				else if (text2 == "qq.exe")
				{
					text = "QQ";
				}
				else if (text2.IndexOf("weixin") >= 0 || text2.IndexOf("wechat") >= 0)
				{
					text = "微信";
				}
				else if (text2.IndexOf("bing") >= 0)
				{
					text = "Bing";
				}
				else if (text2.EndsWith(".exe"))
				{
					text = text.Substring(0, text.Length - 4);
				}
				osdItem.Desc = "开关" + text;
				osdItem.Vk = ConfigLoader.KeyOfCombo(combo);
				list.Add(osdItem);
			}
		}

		internal static void ShowModPanel(int mask)
		{
			if (_config == null)
			{
				return;
			}
			if (_window != null && _window.InvokeRequired)
			{
				try
				{
					_window.BeginInvoke((Action)(() =>
					{
						ShowModPanel(mask);
					}));
					return;
				}
				catch
				{
					return;
				}
			}
			List<OsdItem> list;
			string header;
			int num;
			if (mask < 0)
			{
				bool full = T75FeaturesEnabled;
				if (full && !_config.EnableFnOsd)
				{
					return;
				}
				if (full)
				{
					list = new List<OsdItem>(_config.FnOsd);
					MergeFnHotkeys(list, _config);
					header = "Fn 组合键（右 Ctrl）";
				}
				else
				{
					int fnLayer = _config.FnLayer;
					if (fnLayer < 1)
					{
						fnLayer = 1;
					}
					if (fnLayer > 3)
					{
						fnLayer = 3;
					}
					list = KbProfiles.Current.GetFnItems(fnLayer);
					header = KbProfiles.Current.Name + " Fn" + fnLayer + " 面板（右 Ctrl）";
				}
				num = 0;
				_fnHideAt = Environment.TickCount + ((_config.FnPanelMs > 0) ? _config.FnPanelMs : 3000);
				_osdKind = "fn";
			}
			else
			{
				string text = ComboGroup(mask, _modPrimary);
				List<OsdItem> list2;
				int num2;
				if (text != null)
				{
					list2 = _config.ComboOsd;
					num2 = ((_modPrimary == 0) ? 1 : _modPrimary);
				}
				else if ((mask & 1) != 0)
				{
					if (!_config.EnableCtrlOsd)
					{
						return;
					}
					list2 = _config.CtrlOsd;
					num2 = 1;
				}
				else if ((mask & 8) != 0)
				{
					if (!_config.EnableWinOsd)
					{
						return;
					}
					list2 = _config.WinOsd;
					num2 = 8;
				}
				else
				{
					if (!_config.EnableAltOsd)
					{
						return;
					}
					list2 = _config.AltOsd;
					num2 = 4;
				}
				list = new List<OsdItem>();
				foreach (OsdItem item in list2)
				{
					if ((text != null) ? (item.Group == text) : (item.Mask == mask))
					{
						list.Add(item);
					}
				}
				if (list.Count == 0 && text == null)
				{
					foreach (OsdItem item2 in list2)
					{
						if ((item2.Mask & num2) != 0)
						{
							list.Add(item2);
						}
					}
				}
				if (T75FeaturesEnabled)
				{
					foreach (HotkeySpec hotkey in _config.Hotkeys)
					{
						uint num3 = hotkey.Modifiers & 0xF;
						int num4 = 0;
						if ((num3 & 2) != 0)
						{
							num4 |= 1;
						}
						if ((num3 & 4) != 0)
						{
							num4 |= 2;
						}
						if ((num3 & 1) != 0)
						{
							num4 |= 4;
						}
						if ((num3 & 8) != 0)
						{
							num4 |= 8;
						}
						if (num4 == mask)
						{
							list.Add(new OsdItem
							{
								Combo = SettingsForm.Describe(hotkey),
								Desc = SettingsForm.ActionName(hotkey.ActionType),
								Vk = hotkey.VirtualKey,
								Mask = num4
							});
						}
					}
				}
				header = ((text != null) ? GroupTitle(text) : MaskTitle(mask));
				_osdKind = "mods";
				num = ((!_config.HoldMode) ? ((_config.OsdHoldMs > 0) ? _config.OsdHoldMs : 2600) : 0);
			}
			RecreateOsd();
			_osd.ShowKeys(header, list);
			if (_osdTimer != null)
			{
				_osdTimer.Stop();
				_osdTimer.Dispose();
				_osdTimer = null;
			}
			if (num > 0)
			{
				_osdTimer = new System.Windows.Forms.Timer();
				_osdTimer.Interval = num;
				_osdTimer.Tick += (object param0, EventArgs param1) =>
				{
					_osdTimer.Stop();
					HideOsd();
					_lastModMask = 0;
				};
				_osdTimer.Start();
			}
			Log("osd show mask=" + mask + " items=" + list.Count + " hold=" + num + " " + _osd.Diag());
		}

		private static void RearmHide(int ms)
		{
			if (_osd != null)
			{
				if (_osdTimer != null)
				{
					_osdTimer.Stop();
					_osdTimer.Dispose();
					_osdTimer = null;
				}
				_osdTimer = new System.Windows.Forms.Timer();
				_osdTimer.Interval = ms;
				_osdTimer.Tick += (object param0, EventArgs param1) =>
				{
					_osdTimer.Stop();
					HideOsd();
					_lastModMask = 0;
				};
				_osdTimer.Start();
			}
		}

		private static void RecreateOsd()
		{
			HideOsd();
			_osd = new OsdForm((_config != null) ? _config.Title : "键盘拓展");
		}

		private static void HideOsd()
		{
			if (_window != null && _window.InvokeRequired)
			{
				try
				{
					_window.BeginInvoke((Action)(() =>
					{
						HideOsd();
					}));
					return;
				}
				catch
				{
					return;
				}
			}
			if (_osd != null)
			{
				try
				{
					_osd.Hide();
					_osd.Dispose();
				}
				catch
				{
				}
				_osd = null;
			}
		}

		internal static void OpenSettings()
		{
			try
			{
				if (_settingsOpen != null && !_settingsOpen.IsDisposed)
				{
					_settingsOpen.Activate();
					return;
				}
				Log("open settings");
				SettingsForm settingsForm = (_settingsOpen = new SettingsForm());
				settingsForm.FormClosed += (object param0, FormClosedEventArgs param1) =>
				{
					_settingsOpen = null;
				};
				settingsForm.ShowDialog(_window);
				_settingsOpen = null;
				Log("settings closed");
			}
			catch (Exception ex)
			{
				Log("settings error " + ex);
				MessageBox.Show("打开设置失败：" + ex.Message, "键盘拓展");
			}
		}

		internal static void ReloadNow()
		{
			Reload();
		}

		private static void Reload()
		{
			_config = ConfigLoader.Load();
			AiVk = _config.AiVk;
			if (_hook != null)
			{
				_hook.Dispose();
			}
			_hook = new KeyboardHook();
			_hook.Install();
			_window.UnregisterAll();
			_window.Register(_config.Hotkeys, (HotkeySpec hk) =>
			{
				if (!KeyboardGated && KbProfiles.Current.HotkeysEnabled)
				{
					HideOsd();
					_runner.Run(hk);
				}
			});
			Balloon("键盘拓展", "配置已重新加载。");
		}

		private static void Exit()
		{
			if (_hook != null)
			{
				_hook.Dispose();
			}
			if (_osd != null)
			{
				HideOsd();
			}
			if (_icon != null)
			{
				_icon.Visible = false;
				_icon.Dispose();
			}
			Application.Exit();
		}

		private static Icon MakeIcon()
		{
			Bitmap bitmap = new Bitmap(32, 32);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.Clear(Color.Transparent);
				using (SolidBrush brush = new SolidBrush(Color.FromArgb(30, 144, 255)))
				{
					graphics.FillEllipse(brush, 1, 1, 30, 30);
				}
				using (Font font = new Font("Consolas", 13f, FontStyle.Bold))
				{
					using (SolidBrush brush2 = new SolidBrush(Color.White))
					{
						graphics.DrawString("T", font, brush2, 8f, 5f);
					}
				}
			}
			return Icon.FromHandle(bitmap.GetHicon());
		}
	}
}
