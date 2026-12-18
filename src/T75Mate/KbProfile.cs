using System;
using System.Collections.Generic;

namespace T75Mate
{
	internal class KbProfile
	{
		public string Id;

		public string Name;

		public string[] Tokens;

		public List<KeyDef[]> Rows;

		public bool FullFeatures;

		public bool HotkeysEnabled;

		public List<OsdItem> FnItems;

		public bool Matches(string path)
		{
			if (string.IsNullOrEmpty(path) || Tokens == null)
			{
				return false;
			}
			for (int i = 0; i < Tokens.Length; i++)
			{
				if (path.IndexOf(Tokens[i], StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsPresent()
		{
			if (Tokens == null)
			{
				return false;
			}
			for (int i = 0; i < Tokens.Length; i++)
			{
				if (KbDetect.PresentToken(Tokens[i]))
				{
					return true;
				}
			}
			return false;
		}

		public List<OsdItem> NewFnItems()
		{
			List<OsdItem> list = new List<OsdItem>();
			if (FnItems == null)
			{
				return list;
			}
			for (int i = 0; i < FnItems.Count; i++)
			{
				OsdItem item = FnItems[i];
				OsdItem item2 = new OsdItem();
				item2.Combo = item.Combo;
				item2.Desc = item.Desc;
				item2.Vk = item.Vk;
				item2.Mask = item.Mask;
				item2.Group = item.Group;
				list.Add(item2);
			}
			return list;
		}

		public List<OsdItem> GetFnItems(int layer)
		{
			if (Id == "win60hepro")
			{
				List<OsdItem> list = AulaLayers.Get(Id, layer);
				if (list != null)
				{
					return list;
				}
				if (layer == 1)
				{
					return NewFnItems();
				}
				return new List<OsdItem>();
			}
			return NewFnItems();
		}
	}

	internal static class KbProfiles
	{
		public static readonly KbProfile T75 = CreateT75();

		public static readonly KbProfile Ace68V2 = CreateAce68V2();

		public static readonly KbProfile Win60HEPro = CreateWin60HEPro();

		public static readonly KbProfile[] All = new KbProfile[3] { T75, Ace68V2, Win60HEPro };

		private static KbProfile _current = T75;

		public static KbProfile Current
		{
			get
			{
				return _current ?? T75;
			}
		}

		private static KbProfile CreateT75()
		{
			KbProfile p = new KbProfile();
			p.Id = "t75";
			p.Name = "狼途 T75";
			p.Tokens = new string[1] { "vid_1a2c" };
			p.Rows = KbLayout.Rows;
			p.FullFeatures = true;
			p.HotkeysEnabled = true;
			p.FnItems = null;
			return p;
		}

		private static void Fn(List<OsdItem> list, string combo, string desc, uint vk)
		{
			OsdItem item = new OsdItem();
			item.Combo = combo;
			item.Desc = desc;
			item.Vk = vk;
			item.Mask = 0;
			item.Group = "";
			list.Add(item);
		}

		private static KbProfile CreateAce68V2()
		{
			KbProfile p = new KbProfile();
			p.Id = "ace68v2";
			p.Name = "迈从 Ace 68 V2";
			p.Tokens = new string[1] { "vid_3837&pid_3024" };
			p.Rows = KbLayout.RowsAce68V2;
			p.FullFeatures = false;
			p.HotkeysEnabled = false;
			List<OsdItem> list = new List<OsdItem>();
			Fn(list, "Fn+1", "F1", 49u);
			Fn(list, "Fn+2", "F2", 50u);
			Fn(list, "Fn+3", "F3", 51u);
			Fn(list, "Fn+4", "F4", 52u);
			Fn(list, "Fn+5", "F5", 53u);
			Fn(list, "Fn+6", "F6", 54u);
			Fn(list, "Fn+7", "F7", 55u);
			Fn(list, "Fn+8", "F8", 56u);
			Fn(list, "Fn+9", "F9", 57u);
			Fn(list, "Fn+0", "F10", 48u);
			Fn(list, "Fn+-", "F11", 189u);
			Fn(list, "Fn+=", "F12", 187u);
			Fn(list, "Fn+Esc", "` ~", 27u);
			Fn(list, "Fn+J", "速度+", 74u);
			Fn(list, "Fn+H", "速度-", 72u);
			Fn(list, "Fn+Y", "切换灯色", 89u);
			Fn(list, "Fn+T", "关闭灯光", 84u);
			Fn(list, "Fn+G", "亮度+", 71u);
			Fn(list, "Fn+F", "亮度-", 70u);
			Fn(list, "Fn+U", "灯光-", 85u);
			Fn(list, "Fn+V", "播放/暂停", 86u);
			Fn(list, "Fn+C", "播放", 67u);
			Fn(list, "Fn+X", "下一曲", 88u);
			Fn(list, "Fn+Z", "上一曲", 90u);
			Fn(list, "Fn+B", "静音", 66u);
			Fn(list, "Fn+N", "音量-", 78u);
			Fn(list, "Fn+M", "音量+", 77u);
			Fn(list, "Fn+[", "截屏", 219u);
			Fn(list, "Fn+]", "暂停", 221u);
			Fn(list, "Fn+Insert", "Home", 45u);
			Fn(list, "Fn+Delete", "End", 46u);
			Fn(list, "Fn+Space", "恢复默认", 32u);
			Fn(list, "Fn+Win", "锁定 Win", 91u);
			Fn(list, "Fn+O", "Win 模式", 79u);
			Fn(list, "Fn+P", "Mac 模式", 80u);
			p.FnItems = list;
			return p;
		}

		private static KbProfile CreateWin60HEPro()
		{
			KbProfile p = new KbProfile();
			p.Id = "win60hepro";
			p.Name = "狼蛛 WIN 60 HE PRO";
			p.Tokens = new string[1] { "vid_1ca2&pid_1902" };
			p.Rows = KbLayout.RowsWin60HEPro;
			p.FullFeatures = false;
			p.HotkeysEnabled = true;
			List<OsdItem> list = new List<OsdItem>();
			Fn(list, "Fn+Esc", "` ~", 27u);
			Fn(list, "Fn+1", "F1", 49u);
			Fn(list, "Fn+2", "F2", 50u);
			Fn(list, "Fn+3", "F3", 51u);
			Fn(list, "Fn+4", "F4", 52u);
			Fn(list, "Fn+5", "F5", 53u);
			Fn(list, "Fn+6", "F6", 54u);
			Fn(list, "Fn+7", "F7", 55u);
			Fn(list, "Fn+8", "F8", 56u);
			Fn(list, "Fn+9", "F9", 57u);
			Fn(list, "Fn+0", "F10", 48u);
			Fn(list, "Fn+-", "F11", 189u);
			Fn(list, "Fn+=", "F12", 187u);
			Fn(list, "Fn+Backspace", "主灯开关", 8u);
			Fn(list, "Fn+Tab", "灯效模式+", 9u);
			Fn(list, "Fn+Q", "Media", 81u);
			Fn(list, "Fn+W", "↑", 87u);
			Fn(list, "Fn+E", "声音-", 69u);
			Fn(list, "Fn+R", "声音+", 82u);
			Fn(list, "Fn+T", "静音", 84u);
			Fn(list, "Fn+Y", "上一首", 89u);
			Fn(list, "Fn+U", "下一首", 85u);
			Fn(list, "Fn+I", "播放", 73u);
			Fn(list, "Fn+O", "Email", 79u);
			Fn(list, "Fn+P", "www", 80u);
			Fn(list, "Fn+[", "File", 219u);
			Fn(list, "Fn+]", "Calc", 221u);
			Fn(list, "Fn+\\", "灯光方向", 220u);
			Fn(list, "Fn+A", "←", 65u);
			Fn(list, "Fn+S", "↓", 83u);
			Fn(list, "Fn+D", "→", 68u);
			Fn(list, "Fn+F", "主灯亮度+", 70u);
			Fn(list, "Fn+J", "主灯亮度-", 74u);
			Fn(list, "Fn+;", "Home", 186u);
			Fn(list, "Fn+'", "Ins", 222u);
			Fn(list, "Fn+Z", "Win", 90u);
			Fn(list, "Fn+X", "Mac", 88u);
			Fn(list, "Fn+M", "End", 77u);
			Fn(list, "Fn+,", "PgUp", 188u);
			Fn(list, "Fn+.", "PgDn", 190u);
			Fn(list, "Fn+/", "Del", 191u);
			Fn(list, "Fn+Win", "LockWin", 91u);
			Fn(list, "Fn+Alt", "主灯速度+", 18u);
			Fn(list, "Fn+Space", "恢复", 32u);
			Fn(list, "Fn+右Alt", "主灯速度-", 165u);
			p.FnItems = list;
			return p;
		}

		public static KbProfile Match(string path)
		{
			for (int i = 0; i < All.Length; i++)
			{
				if (All[i].Matches(path))
				{
					return All[i];
				}
			}
			return null;
		}

		public static void SetCurrent(KbProfile p, string why)
		{
			if (p == null || p == _current)
			{
				return;
			}
			_current = p;
			TrayContext.Log("keyboard profile -> " + p.Id + " (" + why + ")");
		}

		public static void OnDevicePath(string path, string why)
		{
			KbProfile p = Match(path);
			if (p != null)
			{
				SetCurrent(p, why);
			}
		}

		public static void Refresh()
		{
			if (Current.IsPresent())
			{
				return;
			}
			for (int i = 0; i < All.Length; i++)
			{
				if (All[i].IsPresent())
				{
					SetCurrent(All[i], "presence");
					return;
				}
			}
		}
	}
}
