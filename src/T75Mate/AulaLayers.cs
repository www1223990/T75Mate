using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace T75Mate
{
	internal static class AulaLayers
	{
		private static Dictionary<string, Dictionary<int, List<OsdItem>>> _data;

		private static string FilePath
		{
			get
			{
				return Path.Combine(ConfigLoader.Dir, "aula_layers.txt");
			}
		}

		public static void Reload()
		{
			_data = new Dictionary<string, Dictionary<int, List<OsdItem>>>();
			try
			{
				if (!File.Exists(FilePath))
				{
					return;
				}
				string[] lines = File.ReadAllLines(FilePath, Encoding.UTF8);
				for (int i = 0; i < lines.Length; i++)
				{
					string text = lines[i];
					if (string.IsNullOrEmpty(text) || text.StartsWith("#"))
					{
						continue;
					}
					string[] array = text.Split('\t');
					if (array.Length < 2)
					{
						continue;
					}
					int layer;
					if (!int.TryParse(array[1], out layer) || layer < 1 || layer > 3)
					{
						continue;
					}
					List<OsdItem> list = ListFor(array[0], layer);
					if (array.Length < 6 || array[2] == "-")
					{
						continue;
					}
					uint vk;
					uint.TryParse(array[4], out vk);
					int mask;
					int.TryParse(array[5], out mask);
					OsdItem item = new OsdItem();
					item.Combo = array[2];
					item.Desc = array[3];
					item.Vk = vk;
					item.Mask = mask;
					item.Group = (array.Length > 6) ? array[6] : "";
					list.Add(item);
				}
			}
			catch
			{
				_data = new Dictionary<string, Dictionary<int, List<OsdItem>>>();
			}
		}

		private static void Ensure()
		{
			if (_data == null)
			{
				Reload();
			}
		}

		private static List<OsdItem> ListFor(string profile, int layer)
		{
			Dictionary<int, List<OsdItem>> dictionary;
			if (!_data.TryGetValue(profile, out dictionary))
			{
				dictionary = new Dictionary<int, List<OsdItem>>();
				_data[profile] = dictionary;
			}
			List<OsdItem> list;
			if (!dictionary.TryGetValue(layer, out list))
			{
				list = new List<OsdItem>();
				dictionary[layer] = list;
			}
			return list;
		}

		public static List<OsdItem> Get(string profile, int layer)
		{
			Ensure();
			Dictionary<int, List<OsdItem>> dictionary;
			if (!_data.TryGetValue(profile, out dictionary))
			{
				return null;
			}
			List<OsdItem> list;
			if (!dictionary.TryGetValue(layer, out list))
			{
				return null;
			}
			List<OsdItem> list2 = new List<OsdItem>();
			for (int i = 0; i < list.Count; i++)
			{
				OsdItem osdItem = list[i];
				OsdItem osdItem2 = new OsdItem();
				osdItem2.Combo = osdItem.Combo;
				osdItem2.Desc = osdItem.Desc;
				osdItem2.Vk = osdItem.Vk;
				osdItem2.Mask = osdItem.Mask;
				osdItem2.Group = osdItem.Group;
				list2.Add(osdItem2);
			}
			return list2;
		}

		public static void SaveLayer(string profile, int layer, List<OsdItem> items)
		{
			Ensure();
			List<OsdItem> list = ListFor(profile, layer);
			list.Clear();
			if (items != null)
			{
				for (int i = 0; i < items.Count; i++)
				{
					OsdItem osdItem = items[i];
					OsdItem osdItem2 = new OsdItem();
					osdItem2.Combo = osdItem.Combo;
					osdItem2.Desc = osdItem.Desc;
					osdItem2.Vk = osdItem.Vk;
					osdItem2.Mask = osdItem.Mask;
					osdItem2.Group = osdItem.Group;
					list.Add(osdItem2);
				}
			}
			Write();
		}

		private static void Write()
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("# profile\tlayer\tcombo\tdesc\tvk\tmask\tgroup");
				foreach (KeyValuePair<string, Dictionary<int, List<OsdItem>>> keyValuePair in _data)
				{
					foreach (KeyValuePair<int, List<OsdItem>> keyValuePair2 in keyValuePair.Value)
					{
						List<OsdItem> list = keyValuePair2.Value;
						if (list == null || list.Count == 0)
						{
							stringBuilder.AppendLine(keyValuePair.Key + "\t" + keyValuePair2.Key + "\t-\t-\t0\t0\t-");
							continue;
						}
						for (int i = 0; i < list.Count; i++)
						{
							OsdItem osdItem = list[i];
							stringBuilder.Append(keyValuePair.Key).Append('\t').Append(keyValuePair2.Key).Append('\t')
								.Append(Clean(osdItem.Combo)).Append('\t').Append(Clean(osdItem.Desc)).Append('\t')
								.Append(osdItem.Vk).Append('\t').Append(osdItem.Mask).Append('\t')
								.Append(Clean(osdItem.Group)).AppendLine();
						}
					}
				}
				File.WriteAllText(FilePath, stringBuilder.ToString(), new UTF8Encoding(true));
			}
			catch
			{
			}
		}

		private static string Clean(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "";
			}
			return value.Replace("\t", " ").Replace("\r", " ").Replace("\n", " ");
		}
	}
}
