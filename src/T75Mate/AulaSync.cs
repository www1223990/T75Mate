using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Automation;

namespace T75Mate
{
	internal static class AulaSync
	{
		private class Cell
		{
			public Rect Rect;

			public string Help = "";

			public string Desc = "";
		}

		private class TextNode
		{
			public Rect Rect;

			public string Name;
		}

		private const string LayerBase = "Win Base";

		public static List<OsdItem>[] SyncWin60(List<KeyDef[]> layout)
		{
			List<OsdItem>[] array = new List<OsdItem>[4];
			AutomationElement window = FindWindow();
			if (window == null)
			{
				throw new InvalidOperationException("未找到 Aula Hub 窗口，请先打开 Aula Hub 并切到“改键设置”页面。");
			}
			AutomationElement doc = FindDocument(window);
			if (FindLayerButtons(doc).Count == 0)
			{
				throw new InvalidOperationException("未找到层切换按钮，请先把 Aula Hub 切到“改键设置”页面。");
			}
			for (int i = 1; i <= 3; i++)
			{
				window = FindWindow();
				doc = FindDocument(window);
				Dictionary<string, AutomationElement> dictionary = FindLayerButtons(doc);
				AutomationElement automationElement;
				if (window != null && dictionary.TryGetValue("Win Fn" + i, out automationElement))
				{
					Click(automationElement);
					Thread.Sleep(1700);
					window = FindWindow();
					doc = FindDocument(window);
					if (window != null)
					{
						array[i] = ReadLayer(doc, layout, "Win Fn" + i);
					}
				}
			}
			try
			{
				window = FindWindow();
				doc = FindDocument(window);
				if (window != null)
				{
					Dictionary<string, AutomationElement> dictionary2 = FindLayerButtons(doc);
					AutomationElement automationElement2;
					if (dictionary2.TryGetValue(LayerBase, out automationElement2))
					{
						Click(automationElement2);
					}
				}
			}
			catch
			{
			}
			return array;
		}

		private static AutomationElement FindWindow()
		{
			Process[] processes = Process.GetProcessesByName("Aula Hub");
			for (int i = 0; i < processes.Length; i++)
			{
				if (processes[i].MainWindowHandle != IntPtr.Zero)
				{
					try
					{
						AutomationElement automationElement = AutomationElement.FromHandle(processes[i].MainWindowHandle);
						if (automationElement != null)
						{
							return automationElement;
						}
					}
					catch
					{
					}
				}
			}
			AutomationElementCollection automationElementCollection = AutomationElement.RootElement.FindAll(TreeScope.Children, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Window));
			foreach (AutomationElement automationElement2 in automationElementCollection)
			{
				try
				{
					if (automationElement2.Current.ClassName != "Chrome_WidgetWin_1")
					{
						continue;
					}
					if (automationElement2.FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.NameProperty, "Win Base")) != null)
					{
						return automationElement2;
					}
				}
				catch
				{
				}
			}
			return null;
		}

		private static AutomationElement FindDocument(AutomationElement window)
		{
			AutomationElement automationElement = window.FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Document));
			return (automationElement != null) ? automationElement : window;
		}

		private static Dictionary<string, AutomationElement> FindLayerButtons(AutomationElement doc)
		{
			Dictionary<string, AutomationElement> dictionary = new Dictionary<string, AutomationElement>();
			AutomationElementCollection automationElementCollection = doc.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
			foreach (AutomationElement automationElement in automationElementCollection)
			{
				string name = "";
				try
				{
					name = automationElement.Current.Name;
				}
				catch
				{
					continue;
				}
				if (name == "Win Base" || name == "Win Fn1" || name == "Win Fn2" || name == "Win Fn3")
				{
					AutomationElement automationElement2 = Clickable(automationElement);
					if (automationElement2 != null)
					{
						dictionary[name] = automationElement2;
					}
				}
			}
			return dictionary;
		}

		private static AutomationElement Clickable(AutomationElement element)
		{
			AutomationElement automationElement = element;
			for (int i = 0; i < 4; i++)
			{
				if (automationElement == null)
				{
					return null;
				}
				object pattern;
				if (automationElement.TryGetCurrentPattern(InvokePattern.Pattern, out pattern))
				{
					return automationElement;
				}
				automationElement = TreeWalker.ControlViewWalker.GetParent(automationElement);
			}
			return null;
		}

		private static void Click(AutomationElement element)
		{
			object pattern;
			if (element.TryGetCurrentPattern(InvokePattern.Pattern, out pattern))
			{
				((InvokePattern)pattern).Invoke();
			}
		}

		private static bool IsCell(Rect r, Rect wr)
		{
			if (r.Width < 45.0 || r.Width > 420.0 || r.Height < 45.0 || r.Height > 70.0)
			{
				return false;
			}
			if (double.IsNaN(r.Left) || double.IsInfinity(r.Left))
			{
				return false;
			}
			bool flag = r.Left >= wr.Left + wr.Width * 0.24 && r.Left <= wr.Left + wr.Width * 0.80;
			bool flag2 = r.Top >= wr.Top + wr.Height * 0.15 && r.Top <= wr.Top + wr.Height * 0.50;
			return flag && flag2;
		}

		private static string RectKey(Rect r)
		{
			return Math.Round(r.Left).ToString() + "," + Math.Round(r.Top).ToString() + "," + Math.Round(r.Width).ToString() + "," + Math.Round(r.Height).ToString();
		}

		private static List<OsdItem> ReadLayer(AutomationElement doc, List<KeyDef[]> layout, string layerName)
		{
			Rect wr = doc.Current.BoundingRectangle;
			Dictionary<string, Cell> dictionary = new Dictionary<string, Cell>();
			List<TextNode> list = new List<TextNode>();
			AutomationElementCollection automationElementCollection = doc.FindAll(TreeScope.Descendants, Condition.TrueCondition);
			foreach (AutomationElement automationElement in automationElementCollection)
			{
				Rect r;
				try
				{
					r = automationElement.Current.BoundingRectangle;
				}
				catch
				{
					continue;
				}
				if (r.IsEmpty || double.IsNaN(r.Width) || double.IsInfinity(r.Width))
				{
					continue;
				}
				ControlType controlType = null;
				try
				{
					controlType = automationElement.Current.ControlType;
				}
				catch
				{
					continue;
				}
				if (controlType == ControlType.Group && IsCell(r, wr))
				{
					string key = RectKey(r);
					Cell cell;
					if (!dictionary.TryGetValue(key, out cell))
					{
						cell = new Cell();
						cell.Rect = r;
						dictionary[key] = cell;
					}
					string help = "";
					try
					{
						help = automationElement.Current.HelpText;
					}
					catch
					{
					}
					if (!string.IsNullOrEmpty(help))
					{
						cell.Help = help;
					}
				}
				else if (controlType == ControlType.Text)
				{
					string name = "";
					try
					{
						name = automationElement.Current.Name;
					}
					catch
					{
					}
					if (!string.IsNullOrEmpty(name))
					{
						TextNode textNode = new TextNode();
						textNode.Rect = r;
						textNode.Name = name;
						list.Add(textNode);
					}
				}
			}
			List<Cell> cells = new List<Cell>(dictionary.Values);
			cells.Sort(delegate(Cell a, Cell b)
			{
				int num = a.Rect.Top.CompareTo(b.Rect.Top);
				return (num != 0) ? num : a.Rect.Left.CompareTo(b.Rect.Left);
			});
			List<List<Cell>> rows = new List<List<Cell>>();
			for (int i = 0; i < cells.Count; i++)
			{
				if (rows.Count == 0 || Math.Abs(cells[i].Rect.Top - rows[rows.Count - 1][0].Rect.Top) > 8.0)
				{
					rows.Add(new List<Cell>());
				}
				rows[rows.Count - 1].Add(cells[i]);
			}
			for (int j = 0; j < rows.Count; j++)
			{
				rows[j].Sort(delegate(Cell a, Cell b)
				{
					return a.Rect.Left.CompareTo(b.Rect.Left);
				});
			}
			if (rows.Count != layout.Count)
			{
				throw new InvalidOperationException("Aula " + layerName + " 键位行数识别失败：rows=" + rows.Count + " cells=" + cells.Count);
			}
			List<OsdItem> items = new List<OsdItem>();
			for (int k = 0; k < layout.Count; k++)
			{
				if (rows[k].Count != layout[k].Length)
				{
					throw new InvalidOperationException("Aula " + layerName + " 第 " + (k + 1) + " 行键数识别失败：got=" + rows[k].Count + " expect=" + layout[k].Length);
				}
				for (int l = 0; l < rows[k].Count; l++)
				{
					Cell cell2 = rows[k][l];
					string text = (cell2.Help ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
					if (text.Length == 0)
					{
						for (int m = 0; m < list.Count; m++)
						{
							TextNode textNode2 = list[m];
							if (textNode2.Rect.Left >= cell2.Rect.Left - 3.0 && textNode2.Rect.Right <= cell2.Rect.Right + 3.0 && textNode2.Rect.Top >= cell2.Rect.Top - 3.0 && textNode2.Rect.Bottom <= cell2.Rect.Bottom + 3.0)
							{
								text = (textNode2.Name ?? "").Trim();
								break;
							}
						}
					}
					if (text.Length == 0 || text == "Fn")
					{
						continue;
					}
					KeyDef keyDef = layout[k][l];
					OsdItem osdItem = new OsdItem();
					osdItem.Combo = "Fn" + layerName.Substring(layerName.Length - 1) + "+" + keyDef.Label;
					osdItem.Desc = text;
					osdItem.Vk = keyDef.Vk;
					osdItem.Mask = 0;
					osdItem.Group = "";
					items.Add(osdItem);
				}
			}
			return items;
		}
	}
}
