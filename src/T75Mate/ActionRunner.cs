using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace T75Mate
{
	internal class ActionRunner
	{
		private delegate bool EnumWinProc(IntPtr hWnd, IntPtr lParam);

		private readonly Dictionary<string, Process> _appWindows = new Dictionary<string, Process>();

		private static readonly Dictionary<string, DateTime> _appOpenedAt = new Dictionary<string, DateTime>();

		public void Run(HotkeySpec hk)
		{
			try
			{
				switch ((hk.ActionType ?? "").Trim())
				{
				case "launch":
					Launch(hk.Target, hk.Args);
					break;
				case "kill":
					KillByName(hk.Target);
					break;
				case "toggle":
					Toggle(hk.Target, hk.Args);
					break;
				case "url":
					OpenUrl(hk.Target);
					break;
				case "urlapp":
					ToggleAppWindow(hk.Target);
					break;
				case "urltoggle":
					ToggleAppWindow(hk.Target);
					break;
				case "appwin":
					AppWin(hk.Target);
					break;
				case "cmd":
				{
					ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd.exe", "/c " + hk.Target);
					processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
					Process.Start(processStartInfo);
					break;
				}
				case "osd":
					TrayContext.ShowOsdDemo();
					break;
				}
			}
			catch (Exception ex)
			{
				TrayContext.Balloon("T75Mate", "执行失败：" + ex.Message);
			}
		}

		private static void OpenUrl(string url)
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo("explorer.exe", url);
				processStartInfo.UseShellExecute = true;
				Process.Start(processStartInfo);
				TrayContext.Log("url: explorer open " + url);
			}
			catch (Exception ex)
			{
				TrayContext.Log("url: explorer failed " + ex.Message);
				try
				{
					ProcessStartInfo processStartInfo2 = new ProcessStartInfo(url);
					processStartInfo2.UseShellExecute = true;
					Process.Start(processStartInfo2);
				}
				catch (Exception ex2)
				{
					TrayContext.Log("url: shell failed " + ex2.Message);
				}
			}
		}

		[DllImport("user32.dll")]
		private static extern bool IsIconic(IntPtr h);

		[DllImport("user32.dll")]
		private static extern bool ShowWindow(IntPtr h, int cmd);

		[DllImport("user32.dll")]
		private static extern bool SetForegroundWindow(IntPtr h);

		[DllImport("user32.dll")]
		private static extern IntPtr GetForegroundWindow();

		[DllImport("user32.dll")]
		private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

		[DllImport("user32.dll")]
		private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

		[DllImport("kernel32.dll")]
		private static extern uint GetCurrentThreadId();

		[DllImport("user32.dll")]
		private static extern bool BringWindowToTop(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern bool IsWindowVisible(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern int GetWindowTextLength(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern bool EnumWindows(EnumWinProc cb, IntPtr lParam);

		private static void ForceForeground(IntPtr h)
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			uint pid;
			uint num = ((!(foregroundWindow == IntPtr.Zero)) ? GetWindowThreadProcessId(foregroundWindow, out pid) : 0u);
			uint currentThreadId = GetCurrentThreadId();
			bool flag = false;
			try
			{
				if (num != 0 && num != currentThreadId)
				{
					flag = AttachThreadInput(currentThreadId, num, true);
				}
				ShowWindow(h, 9);
				SetForegroundWindow(h);
				BringWindowToTop(h);
			}
			catch
			{
			}
			finally
			{
				if (flag)
				{
					try
					{
						AttachThreadInput(currentThreadId, num, false);
					}
					catch
					{
					}
				}
			}
		}

		private static void AppWin(string target)
		{
			try
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(target);
				Process[] array = null;
				string text = target.ToLowerInvariant();
				List<string> list = new List<string>();
				list.Add(fileNameWithoutExtension);
				if (text.IndexOf("weixin") >= 0 || text.IndexOf("wechat") >= 0)
				{
					list.Add("Weixin");
					list.Add("WeChat");
				}
				else if (text.IndexOf("qq") >= 0)
				{
					list.Add("QQ");
					list.Add("QQNT");
				}
				foreach (string item in list)
				{
					Process[] processesByName = Process.GetProcessesByName(item);
					if (processesByName.Length > 0)
					{
						array = processesByName;
						break;
					}
				}
				if (array == null || array.Length == 0)
				{
					TrayContext.Log("appwin: launch " + target);
					ProcessStartInfo processStartInfo = new ProcessStartInfo(target);
					processStartInfo.UseShellExecute = true;
					Process.Start(processStartInfo);
					return;
				}
				HashSet<uint> pids = new HashSet<uint>();
				Process[] array2 = array;
				Process[] array3 = array2;
				foreach (Process process in array3)
				{
					try
					{
						pids.Add((uint)process.Id);
					}
					catch
					{
					}
				}
				IntPtr found = IntPtr.Zero;
				IntPtr foundNoTitle = IntPtr.Zero;
				EnumWindows((IntPtr h, IntPtr lp) =>
				{
					uint pid;
					GetWindowThreadProcessId(h, out pid);
					if (!pids.Contains(pid))
					{
						return true;
					}
					if (!IsWindowVisible(h))
					{
						return true;
					}
					if (GetWindowTextLength(h) > 0)
					{
						if (found == IntPtr.Zero)
						{
							found = h;
						}
					}
					else if (foundNoTitle == IntPtr.Zero)
					{
						foundNoTitle = h;
					}
					return true;
				}, IntPtr.Zero);
				IntPtr intPtr = ((found != IntPtr.Zero) ? found : foundNoTitle);
				if (intPtr == IntPtr.Zero)
				{
					TrayContext.Log("appwin: no window, launch again");
					ProcessStartInfo processStartInfo2 = new ProcessStartInfo(target);
					processStartInfo2.UseShellExecute = true;
					Process.Start(processStartInfo2);
				}
				else if (IsIconic(intPtr) || GetForegroundWindow() != intPtr)
				{
					if (IsIconic(intPtr))
					{
						ShowWindow(intPtr, 9);
					}
					ForceForeground(intPtr);
					TrayContext.Log("appwin: show " + fileNameWithoutExtension);
				}
				else
				{
					ShowWindow(intPtr, 6);
					TrayContext.Log("appwin: minimize " + fileNameWithoutExtension);
				}
			}
			catch (Exception ex)
			{
				TrayContext.Log("appwin: err " + ex.Message);
			}
		}

		private static void Launch(string target, string args)
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(target, args ?? "");
			processStartInfo.UseShellExecute = true;
			Process.Start(processStartInfo);
		}

		private static void KillByName(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return;
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(name.Trim());
			Process[] processesByName = Process.GetProcessesByName(fileNameWithoutExtension);
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				try
				{
					if (process.MainWindowHandle != IntPtr.Zero)
					{
						process.CloseMainWindow();
					}
				}
				catch
				{
				}
			}
		}

		private static void Toggle(string target, string args)
		{
			if (string.IsNullOrWhiteSpace(target))
			{
				return;
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(target.Trim());
			Process[] processesByName = Process.GetProcessesByName(fileNameWithoutExtension);
			bool flag = false;
			Process[] array = processesByName;
			Process[] array2 = array;
			foreach (Process process in array2)
			{
				if (!process.HasExited)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				array = processesByName;
				array2 = array;
				foreach (Process process in array2)
				{
					try
					{
						if (process.MainWindowHandle != IntPtr.Zero)
						{
							process.CloseMainWindow();
						}
						else
						{
							process.Kill();
						}
					}
					catch
					{
					}
				}
			}
			else
			{
				Launch(target, args);
			}
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern int GetWindowTextW(IntPtr hWnd, StringBuilder text, int max);

		[DllImport("user32.dll")]
		private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wp, IntPtr lp);

		private static string[] UrlKeywords(string url)
		{
			string text = url.ToLowerInvariant();
			if (text.Contains("bilibili"))
			{
				return new string[2] { "bilibili", "哔哩哔哩" };
			}
			if (text.Contains("deepseek"))
			{
				return new string[1] { "deepseek" };
			}
			string text2 = "";
			try
			{
				text2 = new Uri(url).Host.ToLowerInvariant().Replace("www.", "");
			}
			catch
			{
			}
			string text3 = text2.Split('.')[0];
			return new string[2] { text2, text3 };
		}

		private void ToggleAppWindow(string url)
		{
			string[] array = UrlKeywords(url);
			DateTime value;
			bool flag = _appOpenedAt.TryGetValue(url, out value);
			int num = 0;
			string[] array2 = new string[2] { "msedge", "chrome" };
			string[] array3 = array2;
			foreach (string text in array3)
			{
				Process[] processesByName = Process.GetProcessesByName(text);
				Process[] array4 = processesByName;
				Process[] array5 = array4;
				foreach (Process process in array5)
				{
					try
					{
						IntPtr mainWindowHandle = process.MainWindowHandle;
						if (mainWindowHandle == IntPtr.Zero)
						{
							continue;
						}
						StringBuilder stringBuilder = new StringBuilder(512);
						GetWindowTextW(mainWindowHandle, stringBuilder, stringBuilder.Capacity);
						string text2 = stringBuilder.ToString().ToLowerInvariant();
						bool flag2 = false;
						string[] array6 = array;
						string[] array7 = array6;
						foreach (string text3 in array7)
						{
							if (text3.Length > 0 && text2.Contains(text3))
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2 && flag)
						{
							try
							{
								if (process.StartTime >= value.AddSeconds(-5.0) && text2.Length > 0)
								{
									flag2 = true;
								}
							}
							catch
							{
							}
						}
						if (flag2)
						{
							PostMessage(mainWindowHandle, 16u, IntPtr.Zero, IntPtr.Zero);
							TrayContext.Log("urltoggle: closed " + text + " pid=" + process.Id + " title=" + text2);
							num++;
						}
					}
					catch
					{
					}
				}
			}
			if (num > 0)
			{
				_appOpenedAt.Remove(url);
				return;
			}
			string text4 = FindBrowser();
			if (text4 == null)
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(url);
				processStartInfo.UseShellExecute = true;
				Process.Start(processStartInfo);
				return;
			}
			try
			{
				Process.Start(new ProcessStartInfo(text4, "--new-window \"" + url + "\""));
				_appOpenedAt[url] = DateTime.Now;
				TrayContext.Log("urltoggle: open new window " + url);
			}
			catch (Exception ex)
			{
				TrayContext.Log("urltoggle: fail " + ex.Message);
			}
		}

		private static string FindBrowser()
		{
			string[] array = new string[4]
			{
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft\\Edge\\Application\\msedge.exe"),
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft\\Edge\\Application\\msedge.exe"),
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Google\\Chrome\\Application\\chrome.exe"),
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Google\\Chrome\\Application\\chrome.exe")
			};
			string[] array2 = array;
			string[] array3 = array2;
			foreach (string text in array3)
			{
				if (File.Exists(text))
				{
					return text;
				}
			}
			return null;
		}
	}
}
