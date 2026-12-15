using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace T75Mate
{
	internal static class AiKey
	{
		public static bool Enabled = true;

		public static string Target = "DeepSeek Harness";

		public static string ExePath = "";

		public static string WorkingDir = "";

		static AiKey()
		{
			string environmentVariable = Environment.GetEnvironmentVariable("T75MATE_DSH_EXE");
			if (!string.IsNullOrEmpty(environmentVariable))
			{
				ExePath = environmentVariable;
			}
			else
			{
				string[] array = new string[3]
				{
					Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs\\DeepSeek Harness\\DeepSeek Harness.exe"),
					Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "DeepSeek Harness\\DeepSeek Harness.exe"),
					Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "DeepSeek Harness\\DeepSeek Harness.exe")
				};
				ExePath = array[0];
				for (int i = 0; i < array.Length; i++)
				{
					if (File.Exists(array[i]))
					{
						ExePath = array[i];
						break;
					}
				}
			}
			WorkingDir = Environment.GetEnvironmentVariable("T75MATE_DSH_DIR");
			if (string.IsNullOrEmpty(WorkingDir))
			{
				WorkingDir = Path.GetDirectoryName(ExePath);
			}
		}

		public static void Toggle()
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(Target);
				if (processesByName.Length == 0)
				{
					if (!File.Exists(ExePath))
					{
						TrayContext.Log("aikey: exe missing " + ExePath);
						TrayContext.Balloon("T75Mate", "AI 键：找不到 " + ExePath);
						return;
					}
					ProcessStartInfo processStartInfo = new ProcessStartInfo(ExePath);
					processStartInfo.WorkingDirectory = WorkingDir;
					processStartInfo.UseShellExecute = true;
					Process.Start(processStartInfo);
					TrayContext.Log("aikey: launched " + ExePath);
					return;
				}
				Process[] array = processesByName;
				Process[] array2 = array;
				foreach (Process process in array2)
				{
					try
					{
						if (process.MainWindowHandle != IntPtr.Zero)
						{
							process.CloseMainWindow();
							break;
						}
					}
					catch
					{
					}
				}
				DateTime dateTime = DateTime.UtcNow.AddSeconds(1.5);
				while (DateTime.UtcNow < dateTime)
				{
					if (CountAlive() == 0)
					{
						TrayContext.Log("aikey: exited gracefully");
						return;
					}
					Thread.Sleep(200);
				}
				int num = 0;
				array = Process.GetProcessesByName(Target);
				array2 = array;
				foreach (Process process in array2)
				{
					try
					{
						process.Kill();
						num++;
					}
					catch
					{
					}
				}
				TrayContext.Log("aikey: forced exit killed=" + num);
			}
			catch (Exception ex)
			{
				TrayContext.Log("aikey error: " + ex.Message);
			}
		}

		private static int CountAlive()
		{
			try
			{
				return Process.GetProcessesByName(Target).Length;
			}
			catch
			{
				return 0;
			}
		}
	}
}
