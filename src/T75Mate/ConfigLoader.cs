using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace T75Mate
{
	internal static class ConfigLoader
	{
		public static string Dir
		{
			get
			{
				string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "profile");
				Directory.CreateDirectory(text);
				return text;
			}
		}

		public static string PathName
		{
			get
			{
				return Path.Combine(Dir, "config.json");
			}
		}

		public static Config Load()
		{
			Config config = new Config();
			try
			{
				if (!File.Exists(PathName))
				{
					Save(Default());
					return Load();
				}
				string input = File.ReadAllText(PathName, Encoding.UTF8);
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				Dictionary<string, object> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, object>>(input);
				if (dictionary == null)
				{
					return config;
				}
				object value;
				if (dictionary.TryGetValue("title", out value) && value != null)
				{
					config.Title = Convert.ToString(value);
					if (string.IsNullOrEmpty(config.Title) || config.Title == "T75")
					{
						config.Title = "键盘拓展";
					}
				}
				if (dictionary.TryGetValue("ctrlOsd", out value))
				{
					config.EnableCtrlOsd = ToBool(value, true);
				}
				if (dictionary.TryGetValue("fnOsd", out value))
				{
					config.EnableFnOsd = ToBool(value, true);
				}
				if (dictionary.TryGetValue("winOsd", out value))
				{
					config.EnableWinOsd = ToBool(value, true);
				}
				if (dictionary.TryGetValue("osdHoldMs", out value))
				{
					try
					{
						config.OsdHoldMs = Convert.ToInt32(value);
					}
					catch
					{
					}
				}
				if (dictionary.TryGetValue("demoOnStart", out value))
				{
					config.DemoOnStart = ToBool(value, false);
				}
				if (dictionary.TryGetValue("debugWindow", out value))
				{
					config.DebugWindow = ToBool(value, false);
				}
				if (dictionary.TryGetValue("runOnStart", out value) && value != null)
				{
					config.RunOnStart = Convert.ToString(value);
				}
				if (dictionary.TryGetValue("settingsOnStart", out value))
				{
					config.SettingsOnStart = ToBool(value, false);
				}
				if (dictionary.TryGetValue("logKeys", out value))
				{
					config.LogKeys = ToBool(value, false);
				}
				if (dictionary.TryGetValue("altOsd", out value))
				{
					config.EnableAltOsd = ToBool(value, true);
				}
				if (dictionary.TryGetValue("holdMode", out value))
				{
					config.HoldMode = ToBool(value, true);
				}
				if (dictionary.TryGetValue("rightCtrlFn", out value))
				{
					config.RightCtrlFn = ToBool(value, true);
				}
				if (dictionary.TryGetValue("fnPanelMs", out value))
				{
					try
					{
						config.FnPanelMs = Convert.ToInt32(value);
					}
					catch
					{
					}
				}
				if (dictionary.TryGetValue("fnLayer", out value))
				{
					try
					{
						int fnLayer = Convert.ToInt32(value);
						if (fnLayer < 1)
						{
							fnLayer = 1;
						}
						if (fnLayer > 3)
						{
							fnLayer = 3;
						}
						config.FnLayer = fnLayer;
					}
					catch
					{
					}
				}
				if (dictionary.TryGetValue("aiVk", out value))
				{
					try
					{
						config.AiVk = Convert.ToInt32(value);
					}
					catch
					{
					}
				}
				if (dictionary.TryGetValue("browser", out value))
				{
					config.Browser = Str(dictionary, "browser");
				}
				object[] array = null;
				if (dictionary.TryGetValue("hotkeys", out value))
				{
					array = AsArray(value);
				}
				if (array != null)
				{
					object[] array2 = array;
					object[] array3 = array2;
					foreach (object obj4 in array3)
					{
						Dictionary<string, object> dictionary2 = obj4 as Dictionary<string, object>;
						if (dictionary2 != null)
						{
							HotkeySpec hotkeySpec = new HotkeySpec();
							hotkeySpec.Id = Str(dictionary2, "id");
							hotkeySpec.Label = Str(dictionary2, "label");
							hotkeySpec.Modifiers = ParseMods(Str(dictionary2, "mods"));
							hotkeySpec.VirtualKey = ParseKey(Str(dictionary2, "key"));
							object value2;
							if (dictionary2.TryGetValue("action", out value2) && value2 is Dictionary<string, object>)
							{
								Dictionary<string, object> d = (Dictionary<string, object>)value2;
								hotkeySpec.ActionType = Str(d, "type").ToLowerInvariant();
								hotkeySpec.Target = Str(d, "target");
								hotkeySpec.Args = Str(d, "args");
							}
							if (hotkeySpec.VirtualKey != 0)
							{
								config.Hotkeys.Add(hotkeySpec);
							}
						}
					}
				}
				LoadOsd(dictionary, "ctrlKeys", config.CtrlOsd);
				LoadOsd(dictionary, "fnKeys", config.FnOsd);
				LoadOsd(dictionary, "winKeys", config.WinOsd);
				LoadOsd(dictionary, "comboKeys", config.ComboOsd);
				foreach (OsdItem item in config.ComboOsd)
				{
					if (item.Group == "winctrl")
					{
						config.WinCtrlOsd.Add(item);
					}
					else if (item.Group == "ctrlwin")
					{
						config.CtrlWinOsd.Add(item);
					}
					else if (item.Group == "winshift")
					{
						config.WinShiftOsd.Add(item);
					}
					else if (item.Group == "winalt")
					{
						config.WinAltOsd.Add(item);
					}
					else if (item.Group == "ctrlshift")
					{
						config.CtrlShiftOsd.Add(item);
					}
					else if (item.Group == "ctrlalt")
					{
						config.CtrlAltOsd.Add(item);
					}
				}
				LoadOsd(dictionary, "altKeys", config.AltOsd);
				object value3;
				if (dictionary.TryGetValue("requireKeyboard", out value3))
				{
					config.RequireKeyboard = ToBool(value3, true);
				}
				if (dictionary.TryGetValue("autoStart", out value3))
				{
					config.AutoStart = ToBool(value3, true);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("config.json 解析失败：" + ex.Message + "\n\n将使用默认配置。", "键盘拓展");
			}
			return config;
		}

		internal static uint KeyOfCombo(string combo)
		{
			string text = combo ?? "";
			int num = text.LastIndexOf('+');
			string text2 = ((num >= 0) ? text.Substring(num + 1) : text).Trim().ToUpperInvariant();
			if (text2.Length == 0)
			{
				return 0u;
			}
			if (text2.Length == 1)
			{
				char c = text2[0];
				if (c >= 'A' && c <= 'Z')
				{
					return c;
				}
				if (c >= '0' && c <= '9')
				{
					return c;
				}
			}
			int result;
			if (text2.Length >= 2 && text2[0] == 'F' && int.TryParse(text2.Substring(1), out result) && result >= 1 && result <= 24)
			{
				return (uint)(111 + result);
			}
			switch (text2)
			{
			case "SPACE":
				return 32u;
			case "ENTER":
			case "RETURN":
				return 13u;
			case "ESC":
			case "ESCAPE":
				return 27u;
			case "TAB":
				return 9u;
			case "PAUSE":
			case "BREAK":
				return 19u;
			case "SCROLLLOCK":
			case "SCROLL":
				return 145u;
			case "PRINTSCREEN":
			case "PRTSC":
				return 44u;
			case "SEARCH":
			case "BROWSERSEARCH":
				return 170u;
			case "MAIL":
			case "LAUNCHMAIL":
				return 166u;
			case "BROWSERHOME":
				return 172u;
			case "PLAYER":
			case "LAUNCHMEDIA":
			case "MUSIC":
			case "MEDIA":
				return 181u;
			case "CALC":
			case "CALCULATOR":
				return 183u;
			case "MAILBOX":
				return 166u;
			case "BACK":
			case "BACKSPACE":
				return 8u;
			case "INS":
			case "INSERT":
				return 45u;
			case "DEL":
			case "DELETE":
				return 46u;
			case "HOME":
				return 36u;
			case "END":
				return 35u;
			case "PGUP":
				return 33u;
			case "PGDN":
				return 34u;
			case "LEFT":
				return 37u;
			case "UP":
				return 38u;
			case "RIGHT":
				return 39u;
			case "DOWN":
				return 40u;
			case "WIN":
			case "WINDOWS":
			case "WINKEY":
				return 91u;
			case "MENU":
			case "APPS":
				return 93u;
			case "CTRL":
				return 162u;
			case "RCTRL":
			case "RIGHTCTRL":
				return 163u;
			default:
				if (text2.IndexOf("CTRL", StringComparison.Ordinal) >= 0 && text2.IndexOf("右", StringComparison.Ordinal) >= 0)
				{
					return 163u;
				}
				return 0u;
			}
		}

		internal static int MaskOf(string combo)
		{
			int num = 0;
			string[] array = (combo ?? "").Split('+');
			for (int i = 0; i < array.Length - 1; i++)
			{
				string text = array[i].Trim().ToLowerInvariant();
				if (text == "ctrl" || text == "ctl")
				{
					num |= 1;
					continue;
				}
				switch (text)
				{
				case "shift":
					num |= 2;
					continue;
				case "alt":
					num |= 4;
					continue;
				default:
					if (!(text == "meta"))
					{
						continue;
					}
					break;
				case "win":
				case "windows":
					break;
				}
				num |= 8;
			}
			return num;
		}

		private static object[] AsArray(object v)
		{
			if (v is object[])
			{
				return (object[])v;
			}
			ArrayList arrayList = v as ArrayList;
			return (arrayList != null) ? arrayList.ToArray() : null;
		}

		private static void LoadOsd(Dictionary<string, object> raw, string key, List<OsdItem> into)
		{
			object[] array = null;
			object value;
			if (raw.TryGetValue(key, out value))
			{
				array = AsArray(value);
			}
			if (array == null)
			{
				return;
			}
			object[] array2 = array;
			object[] array3 = array2;
			foreach (object obj in array3)
			{
				Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
				if (dictionary != null)
				{
					OsdItem osdItem = new OsdItem();
					osdItem.Combo = Str(dictionary, "combo");
					osdItem.Desc = Str(dictionary, "desc");
					osdItem.Group = Str(dictionary, "group");
					OsdItem osdItem2 = osdItem;
					string text = osdItem2.Combo ?? "";
					int num = text.LastIndexOf('+');
					osdItem2.Vk = KeyOfCombo(text);
					osdItem2.Mask = MaskOf(text);
					into.Add(osdItem2);
				}
			}
		}

		private static bool ToBool(object v, bool fallback)
		{
			if (v == null)
			{
				return fallback;
			}
			if (v is bool)
			{
				return (bool)v;
			}
			bool result;
			if (bool.TryParse(Convert.ToString(v), out result))
			{
				return result;
			}
			return fallback;
		}

		private static string Str(Dictionary<string, object> d, string k)
		{
			object value;
			return (d.TryGetValue(k, out value) && value != null) ? Convert.ToString(value) : "";
		}

		private static uint ParseMods(string s)
		{
			uint num = 0u;
			string[] array = (s ?? "").Split(new char[3] { '+', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				switch (text.Trim().ToLowerInvariant())
				{
				case "ctrl":
				case "control":
					num |= 2;
					break;
				case "alt":
					num |= 1;
					break;
				case "shift":
					num |= 4;
					break;
				case "win":
					num |= 8;
					break;
				}
			}
			return num;
		}

		private static uint ParseKey(string s)
		{
			if (string.IsNullOrWhiteSpace(s))
			{
				return 0u;
			}
			s = s.Trim();
			if (s.Length == 1)
			{
				char c = char.ToUpperInvariant(s[0]);
				if (c >= 'A' && c <= 'Z')
				{
					return c;
				}
				if (c >= '0' && c <= '9')
				{
					return c;
				}
			}
			string text = s.ToUpperInvariant();
			uint result;
			if ((text.StartsWith("VK_0X") || text.StartsWith("VK_0x")) && uint.TryParse(text.Substring(5), NumberStyles.HexNumber, null, out result))
			{
				return result;
			}
			int result2;
			if (text.StartsWith("F") && text.Length <= 3 && int.TryParse(text.Substring(1), out result2) && result2 >= 1 && result2 <= 24)
			{
				return (uint)(112 + result2 - 1);
			}
			switch (text)
			{
			case "SPACE":
				return 32u;
			case "TAB":
				return 9u;
			case "PAUSE":
			case "BREAK":
				return 19u;
			case "SCROLLLOCK":
			case "SCROLL":
				return 145u;
			case "PRINTSCREEN":
			case "PRTSC":
				return 44u;
			case "SEARCH":
			case "BROWSERSEARCH":
				return 170u;
			case "MAIL":
			case "LAUNCHMAIL":
				return 166u;
			case "BROWSERHOME":
				return 172u;
			case "PLAYER":
			case "LAUNCHMEDIA":
			case "MUSIC":
			case "MEDIA":
				return 181u;
			case "CALC":
			case "CALCULATOR":
				return 183u;
			case "MAILBOX":
				return 166u;
			case "ENTER":
				return 13u;
			case "ESC":
			case "ESCAPE":
				return 27u;
			case "HOME":
				return 36u;
			case "END":
				return 35u;
			case "INSERT":
				return 45u;
			case "DELETE":
			case "DEL":
				return 46u;
			case "PAGEUP":
				return 33u;
			case "PAGEDOWN":
				return 34u;
			case "LEFT":
				return 37u;
			case "UP":
				return 38u;
			case "RIGHT":
				return 39u;
			case "DOWN":
				return 40u;
			case "`":
				return 192u;
			case "-":
				return 189u;
			case "=":
				return 187u;
			case "[":
				return 219u;
			case "]":
				return 221u;
			case ";":
				return 186u;
			case "'":
				return 222u;
			case ",":
				return 188u;
			case ".":
				return 190u;
			case "/":
				return 191u;
			case "\\":
				return 220u;
			default:
				return 0u;
			}
		}

		public static void RebuildCombo(Config cfg)
		{
			cfg.ComboOsd.Clear();
			foreach (OsdItem item in cfg.WinCtrlOsd)
			{
				item.Group = "winctrl";
				cfg.ComboOsd.Add(item);
			}
			foreach (OsdItem item2 in cfg.CtrlWinOsd)
			{
				item2.Group = "ctrlwin";
				cfg.ComboOsd.Add(item2);
			}
			foreach (OsdItem item3 in cfg.WinShiftOsd)
			{
				item3.Group = "winshift";
				cfg.ComboOsd.Add(item3);
			}
			foreach (OsdItem item4 in cfg.WinAltOsd)
			{
				item4.Group = "winalt";
				cfg.ComboOsd.Add(item4);
			}
			foreach (OsdItem item5 in cfg.CtrlShiftOsd)
			{
				item5.Group = "ctrlshift";
				cfg.ComboOsd.Add(item5);
			}
			foreach (OsdItem item6 in cfg.CtrlAltOsd)
			{
				item6.Group = "ctrlalt";
				cfg.ComboOsd.Add(item6);
			}
		}

		internal static void Save(Config cfg)
		{
			try
			{
				RebuildCombo(cfg);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("{");
				stringBuilder.AppendLine("  \"title\": \"" + (cfg.Title ?? "键盘拓展") + "\",");
				stringBuilder.AppendLine("  \"aiVk\": " + cfg.AiVk + ",");
				stringBuilder.AppendLine("  \"requireKeyboard\": " + (cfg.RequireKeyboard ? "true" : "false") + ",");
				stringBuilder.AppendLine("  \"autoStart\": " + (cfg.AutoStart ? "true" : "false") + ",");
				stringBuilder.AppendLine("  \"ctrlOsd\": true,");
				stringBuilder.AppendLine("  \"fnOsd\": true,");
				stringBuilder.AppendLine("  \"hotkeys\": [");
				for (int i = 0; i < cfg.Hotkeys.Count; i++)
				{
					HotkeySpec hotkeySpec = cfg.Hotkeys[i];
					stringBuilder.AppendLine("    { \"id\": \"" + hotkeySpec.Id + "\", \"mods\": \"" + ModsToString(hotkeySpec.Modifiers) + "\", \"key\": \"" + KeyToString(hotkeySpec.VirtualKey) + "\",");
					stringBuilder.AppendLine("      \"action\": { \"type\": \"" + hotkeySpec.ActionType + "\", \"target\": " + JsonStr(hotkeySpec.Target) + (string.IsNullOrEmpty(hotkeySpec.Args) ? "" : (", \"args\": " + JsonStr(hotkeySpec.Args))) + " } }" + ((i + 1 < cfg.Hotkeys.Count) ? "," : ""));
				}
				stringBuilder.AppendLine("  ],");
				stringBuilder.AppendLine("  \"ctrlKeys\": [");
				for (int i = 0; i < cfg.CtrlOsd.Count; i++)
				{
					stringBuilder.AppendLine("    { \"combo\": " + JsonStr(cfg.CtrlOsd[i].Combo) + ", \"desc\": " + JsonStr(cfg.CtrlOsd[i].Desc) + " }" + ((i + 1 < cfg.CtrlOsd.Count) ? "," : ""));
				}
				stringBuilder.AppendLine("  ],");
				stringBuilder.AppendLine("  \"winKeys\": [");
				for (int i = 0; i < cfg.WinOsd.Count; i++)
				{
					stringBuilder.AppendLine("    { \"combo\": " + JsonStr(cfg.WinOsd[i].Combo) + ", \"desc\": " + JsonStr(cfg.WinOsd[i].Desc) + " }" + ((i + 1 < cfg.WinOsd.Count) ? "," : ""));
				}
				stringBuilder.AppendLine("  ],");
				stringBuilder.AppendLine("  \"fnKeys\": [");
				for (int i = 0; i < cfg.FnOsd.Count; i++)
				{
					stringBuilder.AppendLine("    { \"combo\": " + JsonStr(cfg.FnOsd[i].Combo) + ", \"desc\": " + JsonStr(cfg.FnOsd[i].Desc) + " }" + ((i + 1 < cfg.FnOsd.Count) ? "," : ""));
				}
				stringBuilder.AppendLine("  ],");
				stringBuilder.AppendLine("  \"comboKeys\": [");
				for (int i = 0; i < cfg.ComboOsd.Count; i++)
				{
					OsdItem osdItem = cfg.ComboOsd[i];
					stringBuilder.AppendLine("    { \"combo\": " + JsonStr(osdItem.Combo) + ", \"desc\": " + JsonStr(osdItem.Desc) + ", \"group\": " + JsonStr(osdItem.Group) + " }" + ((i + 1 < cfg.ComboOsd.Count) ? "," : ""));
				}
				stringBuilder.AppendLine("  ],");
				stringBuilder.AppendLine("  \"altKeys\": [");
				for (int i = 0; i < cfg.AltOsd.Count; i++)
				{
					stringBuilder.AppendLine("    { \"combo\": " + JsonStr(cfg.AltOsd[i].Combo) + ", \"desc\": " + JsonStr(cfg.AltOsd[i].Desc) + " }" + ((i + 1 < cfg.AltOsd.Count) ? "," : ""));
				}
				stringBuilder.AppendLine("  ],");
				stringBuilder.AppendLine("  \"altOsd\": " + (cfg.EnableAltOsd ? "true" : "false") + ",");
				stringBuilder.AppendLine("  \"holdMode\": " + (cfg.HoldMode ? "true" : "false") + ",");
				stringBuilder.AppendLine("  \"rightCtrlFn\": " + (cfg.RightCtrlFn ? "true" : "false") + ",");
				stringBuilder.AppendLine("  \"fnPanelMs\": " + cfg.FnPanelMs + ",");
				stringBuilder.AppendLine("  \"fnLayer\": " + cfg.FnLayer);
				stringBuilder.AppendLine("}");
				File.WriteAllText(PathName, stringBuilder.ToString(), new UTF8Encoding(true));
			}
			catch
			{
			}
		}

		private static string KeyName(uint vk)
		{
			switch (vk)
			{
			case 19u:
				return "Pause";
			case 44u:
				return "PrintScreen";
			case 144u:
				return "NumLock";
			case 145u:
				return "ScrollLock";
			case 166u:
				return "Mail";
			case 170u:
				return "Search";
			case 172u:
				return "BrowserHome";
			case 181u:
				return "MediaSelect";
			case 183u:
				return "Calculator";
			case 173u:
				return "VolumeMute";
			case 174u:
				return "VolumeDown";
			case 175u:
				return "VolumeUp";
			default:
				return null;
			}
		}

		public static string KeyToString(uint vk)
		{
			if (vk >= 112 && vk <= 135)
			{
				return "F" + (vk - 112 + 1);
			}
			if (vk >= 48 && vk <= 57)
			{
				return ((char)vk).ToString();
			}
			if (vk >= 65 && vk <= 90)
			{
				return ((char)vk).ToString();
			}
			string text = KeyName(vk);
			if (text != null)
			{
				return text;
			}
			if (vk >= 32 && vk < 127)
			{
				return ((char)vk).ToString();
			}
			return "VK_0x" + vk.ToString("X2");
		}

		public static string JsonStr(string s)
		{
			if (s == null)
			{
				return "\"\"";
			}
			return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
		}

		public static string ModsToString(uint mods)
		{
			List<string> list = new List<string>();
			if ((mods & 2) != 0)
			{
				list.Add("ctrl");
			}
			if ((mods & 1) != 0)
			{
				list.Add("alt");
			}
			if ((mods & 4) != 0)
			{
				list.Add("shift");
			}
			if ((mods & 8) != 0)
			{
				list.Add("win");
			}
			return string.Join("+", list.ToArray());
		}

		public static Config Default()
		{
			Config config = new Config();
			config.Hotkeys.Add(new HotkeySpec
			{
				Id = "hk-notepad",
				Modifiers = 3u,
				VirtualKey = 78u,
				ActionType = "toggle",
				Target = "notepad.exe"
			});
			config.Hotkeys.Add(new HotkeySpec
			{
				Id = "hk-web",
				Modifiers = 3u,
				VirtualKey = 66u,
				ActionType = "urlapp",
				Target = "https://www.bing.com"
			});
			config.Hotkeys.Add(new HotkeySpec
			{
				Id = "hk-osd",
				Modifiers = 0u,
				VirtualKey = 119u,
				ActionType = "osd"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+C",
				Desc = "复制"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+V",
				Desc = "粘贴"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+Z",
				Desc = "撤销"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+S",
				Desc = "保存"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+A",
				Desc = "全选"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+F",
				Desc = "查找"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+X",
				Desc = "剪切"
			});
			config.CtrlOsd.Add(new OsdItem
			{
				Combo = "Ctrl+Shift+Esc",
				Desc = "任务管理器"
			});
			config.WinOsd.Add(new OsdItem
			{
				Combo = "Win+D",
				Desc = "显示桌面"
			});
			config.WinOsd.Add(new OsdItem
			{
				Combo = "Win+E",
				Desc = "资源管理器"
			});
			config.WinOsd.Add(new OsdItem
			{
				Combo = "Win+R",
				Desc = "运行"
			});
			config.WinOsd.Add(new OsdItem
			{
				Combo = "Win+L",
				Desc = "锁定屏幕"
			});
			config.WinOsd.Add(new OsdItem
			{
				Combo = "Win+S",
				Desc = "搜索"
			});
			config.WinOsd.Add(new OsdItem
			{
				Combo = "Win+Tab",
				Desc = "任务视图"
			});
			config.AltOsd.Add(new OsdItem
			{
				Combo = "Alt+Tab",
				Desc = "切换窗口"
			});
			config.AltOsd.Add(new OsdItem
			{
				Combo = "Alt+F4",
				Desc = "关闭窗口"
			});
			config.AltOsd.Add(new OsdItem
			{
				Combo = "Alt+Space",
				Desc = "窗口菜单"
			});
			config.AltOsd.Add(new OsdItem
			{
				Combo = "Alt+Enter",
				Desc = "属性"
			});
			config.AltOsd.Add(new OsdItem
			{
				Combo = "Alt+Left",
				Desc = "后退"
			});
			config.AltOsd.Add(new OsdItem
			{
				Combo = "Alt+Right",
				Desc = "前进"
			});
			return config;
		}
	}
}
