using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace T75Mate
{
	internal static class KbLayout
	{
		public const float TotalUnits = 16f;

		public static readonly List<KeyDef[]> Rows = Build();

		public static readonly List<KeyDef[]> RowsAce68V2 = BuildAce68V2();

		public static readonly List<KeyDef[]> RowsWin60HEPro = BuildWin60HEPro();

		private static List<KeyDef[]> BuildWin60HEPro()
		{
			List<KeyDef[]> list = new List<KeyDef[]>();
			List<KeyDef> row1 = new List<KeyDef>();
			row1.Add(new KeyDef("Esc", 27u, 1f));
			string[] n1 = new string[12]
			{
				"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
				"-", "="
			};
			uint[] v1 = new uint[12]
			{
				49u, 50u, 51u, 52u, 53u, 54u, 55u, 56u, 57u, 48u,
				189u, 187u
			};
			for (int i = 0; i < n1.Length; i++)
			{
				row1.Add(new KeyDef(n1[i], v1[i], 1f));
			}
			row1.Add(new KeyDef("Back", 8u, 2f));
			list.Add(row1.ToArray());
			List<KeyDef> row2 = new List<KeyDef>();
			row2.Add(new KeyDef("Tab", 9u, 1.5f));
			string[] n2 = new string[10] { "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P" };
			foreach (string s in n2)
			{
				row2.Add(new KeyDef(s, (uint)s[0], 1f));
			}
			row2.Add(new KeyDef("[", 219u, 1f));
			row2.Add(new KeyDef("]", 221u, 1f));
			row2.Add(new KeyDef("\\", 220u, 1.5f));
			list.Add(row2.ToArray());
			List<KeyDef> row3 = new List<KeyDef>();
			row3.Add(new KeyDef("Caps", 20u, 1.75f));
			string[] n3 = new string[9] { "A", "S", "D", "F", "G", "H", "J", "K", "L" };
			foreach (string s in n3)
			{
				row3.Add(new KeyDef(s, (uint)s[0], 1f));
			}
			row3.Add(new KeyDef(";", 186u, 1f));
			row3.Add(new KeyDef("'", 222u, 1f));
			row3.Add(new KeyDef("Enter", 13u, 2.25f));
			list.Add(row3.ToArray());
			List<KeyDef> row4 = new List<KeyDef>();
			row4.Add(new KeyDef("Shift", 16u, 2.25f));
			string[] n4 = new string[7] { "Z", "X", "C", "V", "B", "N", "M" };
			foreach (string s in n4)
			{
				row4.Add(new KeyDef(s, (uint)s[0], 1f));
			}
			row4.Add(new KeyDef(",", 188u, 1f));
			row4.Add(new KeyDef(".", 190u, 1f));
			row4.Add(new KeyDef("/", 191u, 1f));
			row4.Add(new KeyDef("Shift", 16u, 2.75f));
			list.Add(row4.ToArray());
			List<KeyDef> row5 = new List<KeyDef>();
			row5.Add(new KeyDef("Ctrl", 17u, 1.25f));
			row5.Add(new KeyDef("Win", 91u, 1.25f));
			row5.Add(new KeyDef("Alt", 18u, 1.25f));
			row5.Add(new KeyDef("Space", 32u, 6.25f));
			row5.Add(new KeyDef("Alt", 165u, 1.25f));
			row5.Add(new KeyDef("App", 93u, 1.25f));
			row5.Add(new KeyDef("Ctrl", 163u, 1.25f));
			row5.Add(new KeyDef("Fn", 0u, 1.25f));
			list.Add(row5.ToArray());
			return list;
		}

		private static List<KeyDef[]> BuildAce68V2()
		{
			List<KeyDef[]> list = new List<KeyDef[]>();
			List<KeyDef> row1 = new List<KeyDef>();
			row1.Add(new KeyDef("Esc", 27u, 1f));
			string[] n1 = new string[12]
			{
				"1", "2", "3", "4", "5", "6", "7", "8", "9", "0",
				"-", "="
			};
			uint[] v1 = new uint[12]
			{
				49u, 50u, 51u, 52u, 53u, 54u, 55u, 56u, 57u, 48u,
				189u, 187u
			};
			for (int i = 0; i < n1.Length; i++)
			{
				row1.Add(new KeyDef(n1[i], v1[i], 1f));
			}
			row1.Add(new KeyDef("Back", 8u, 2f));
			row1.Add(new KeyDef("Ins", 45u, 1f));
			list.Add(row1.ToArray());
			List<KeyDef> row2 = new List<KeyDef>();
			row2.Add(new KeyDef("Tab", 9u, 1.5f));
			string[] n2 = new string[10] { "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P" };
			foreach (string s in n2)
			{
				row2.Add(new KeyDef(s, (uint)s[0], 1f));
			}
			row2.Add(new KeyDef("[", 219u, 1f));
			row2.Add(new KeyDef("]", 221u, 1f));
			row2.Add(new KeyDef("\\", 220u, 1.5f));
			row2.Add(new KeyDef("Del", 46u, 1f));
			list.Add(row2.ToArray());
			List<KeyDef> row3 = new List<KeyDef>();
			row3.Add(new KeyDef("Caps", 20u, 1.75f));
			string[] n3 = new string[9] { "A", "S", "D", "F", "G", "H", "J", "K", "L" };
			foreach (string s in n3)
			{
				row3.Add(new KeyDef(s, (uint)s[0], 1f));
			}
			row3.Add(new KeyDef(";", 186u, 1f));
			row3.Add(new KeyDef("'", 222u, 1f));
			row3.Add(new KeyDef("Enter", 13u, 2.25f));
			row3.Add(new KeyDef("PgUp", 33u, 1f));
			list.Add(row3.ToArray());
			List<KeyDef> row4 = new List<KeyDef>();
			row4.Add(new KeyDef("Shift", 16u, 2.25f));
			string[] n4 = new string[7] { "Z", "X", "C", "V", "B", "N", "M" };
			foreach (string s in n4)
			{
				row4.Add(new KeyDef(s, (uint)s[0], 1f));
			}
			row4.Add(new KeyDef(",", 188u, 1f));
			row4.Add(new KeyDef(".", 190u, 1f));
			row4.Add(new KeyDef("/", 191u, 1f));
			row4.Add(new KeyDef("Shift", 16u, 1.75f));
			row4.Add(new KeyDef("↑", 38u, 1f));
			row4.Add(new KeyDef("PgDn", 34u, 1f));
			list.Add(row4.ToArray());
			List<KeyDef> row5 = new List<KeyDef>();
			row5.Add(new KeyDef("Ctrl", 17u, 1.25f));
			row5.Add(new KeyDef("Win", 91u, 1.25f));
			row5.Add(new KeyDef("Alt", 18u, 1.25f));
			row5.Add(new KeyDef("Space", 32u, 6.25f));
			row5.Add(new KeyDef("Alt", 18u, 1f));
			row5.Add(new KeyDef("Fn", 0u, 1f));
			row5.Add(new KeyDef("Ctrl", 163u, 1f));
			row5.Add(new KeyDef("←", 37u, 1f));
			row5.Add(new KeyDef("↓", 40u, 1f));
			row5.Add(new KeyDef("→", 39u, 1f));
			list.Add(row5.ToArray());
			return list;
		}

		private static List<KeyDef[]> Build()
		{
			List<KeyDef[]> list = new List<KeyDef[]>();
			List<KeyDef> list2 = new List<KeyDef>();
			list2.Add(new KeyDef("Esc", 27u, 1.25f));
			list2.Add(new KeyDef("", 0u, 0.25f));
			for (int i = 1; i <= 12; i++)
			{
				list2.Add(new KeyDef("F" + i, (uint)(111 + i), 1f));
			}
			list2.Add(new KeyDef("", 0u, 0.25f));
			list2.Add(new KeyDef("Ins", 45u, 1f));
			list2.Add(new KeyDef("Del", 46u, 1.25f));
			list.Add(list2.ToArray());
			List<KeyDef> list3 = new List<KeyDef>();
			string[] array = new string[13]
			{
				"`", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"0", "-", "="
			};
			uint[] array2 = new uint[13]
			{
				192u, 49u, 50u, 51u, 52u, 53u, 54u, 55u, 56u, 57u,
				48u, 189u, 187u
			};
			for (int i = 0; i < array.Length; i++)
			{
				list3.Add(new KeyDef(array[i], array2[i], 1f));
			}
			list3.Add(new KeyDef("Back", 8u, 2f));
			list3.Add(new KeyDef("Home", 36u, 1f));
			list.Add(list3.ToArray());
			List<KeyDef> list4 = new List<KeyDef>();
			list4.Add(new KeyDef("Tab", 9u, 1.5f));
			string[] array3 = new string[10] { "Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P" };
			string[] array4 = array3;
			string[] array5 = array4;
			foreach (string text in array5)
			{
				list4.Add(new KeyDef(text, text[0], 1f));
			}
			list4.Add(new KeyDef("[", 219u, 1f));
			list4.Add(new KeyDef("]", 221u, 1f));
			list4.Add(new KeyDef("\\", 220u, 1.5f));
			list4.Add(new KeyDef("PgUp", 33u, 1f));
			list.Add(list4.ToArray());
			List<KeyDef> list5 = new List<KeyDef>();
			list5.Add(new KeyDef("Caps", 20u, 1.75f));
			string[] array6 = new string[9] { "A", "S", "D", "F", "G", "H", "J", "K", "L" };
			array4 = array6;
			array5 = array4;
			foreach (string text2 in array5)
			{
				list5.Add(new KeyDef(text2, text2[0], 1f));
			}
			list5.Add(new KeyDef(";", 186u, 1f));
			list5.Add(new KeyDef("'", 222u, 1f));
			list5.Add(new KeyDef("Enter", 13u, 2.25f));
			list5.Add(new KeyDef("End", 35u, 1f));
			list.Add(list5.ToArray());
			List<KeyDef> list6 = new List<KeyDef>();
			list6.Add(new KeyDef("Shift", 16u, 2.25f));
			string[] array7 = new string[7] { "Z", "X", "C", "V", "B", "N", "M" };
			array4 = array7;
			array5 = array4;
			foreach (string text3 in array5)
			{
				list6.Add(new KeyDef(text3, text3[0], 1f));
			}
			list6.Add(new KeyDef(",", 188u, 1f));
			list6.Add(new KeyDef(".", 190u, 1f));
			list6.Add(new KeyDef("/", 191u, 1f));
			list6.Add(new KeyDef("Shift", 16u, 1.75f));
			list6.Add(new KeyDef("↑", 38u, 1f));
			list6.Add(new KeyDef("PgDn", 34u, 1f));
			list.Add(list6.ToArray());
			List<KeyDef> list7 = new List<KeyDef>();
			list7.Add(new KeyDef("Ctrl", 17u, 1.25f));
			list7.Add(new KeyDef("Win", 91u, 1.25f));
			list7.Add(new KeyDef("Alt", 18u, 1.25f));
			list7.Add(new KeyDef("Space", 32u, 5f));
			list7.Add(new KeyDef("Alt", 18u, 1f));
			list7.Add(new KeyDef("Fn", 0u, 1f));
			list7.Add(new KeyDef("Ctrl", 163u, 1f));
			list7.Add(new KeyDef("Menu", 93u, 1.25f));
			list7.Add(new KeyDef("←", 37u, 1f));
			list7.Add(new KeyDef("↓", 40u, 1f));
			list7.Add(new KeyDef("→", 39u, 1f));
			list.Add(list7.ToArray());
			return list;
		}

		public static void Draw(Graphics g, Rectangle b, HashSet<uint> highlight, uint selected)
		{
			Draw(g, b, highlight, selected, null);
		}

		public static void Draw(Graphics g, Rectangle b, HashSet<uint> highlight, uint selected, Dictionary<uint, string> labels)
		{
			Draw(g, b, highlight, selected, labels, Rows);
		}

		public static void Draw(Graphics g, Rectangle b, HashSet<uint> highlight, uint selected, Dictionary<uint, string> labels, List<KeyDef[]> rows)
		{
			if (rows == null || rows.Count == 0)
			{
				rows = Rows;
			}
			float num = Math.Max(3f, (float)b.Width / 220f);
			float num2 = (float)b.Width / Units(rows);
			float num3 = ((float)b.Height - num * (float)(rows.Count - 1)) / (float)rows.Count;
			if (num3 <= 3f)
			{
				return;
			}
			g.SmoothingMode = SmoothingMode.AntiAlias;
			float num4 = Math.Max(7f, Math.Min(num3 * 0.42f, num2 * 0.42f));
			using (Font font = new Font("Consolas", num4, FontStyle.Bold))
			{
				using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(42, 44, 52)))
				{
					using (SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(26, 84, 128)))
					{
						using (SolidBrush solidBrush3 = new SolidBrush(Color.FromArgb(38, 128, 190)))
						{
							using (Pen pen = new Pen(Color.FromArgb(72, 76, 88), 1f))
							{
								using (Pen pen2 = new Pen(Color.FromArgb(70, 170, 240), 1.4f))
								{
									using (SolidBrush solidBrush4 = new SolidBrush(Color.FromArgb(196, 200, 210)))
									{
										using (SolidBrush solidBrush5 = new SolidBrush(Color.White))
										{
											using (StringFormat stringFormat = new StringFormat())
											{
												stringFormat.Alignment = StringAlignment.Center;
												stringFormat.LineAlignment = StringAlignment.Center;
												stringFormat.FormatFlags = StringFormatFlags.NoWrap;
												stringFormat.Trimming = StringTrimming.EllipsisCharacter;
												StringFormat stringFormat2 = new StringFormat();
												stringFormat2.Alignment = StringAlignment.Center;
												stringFormat2.LineAlignment = StringAlignment.Center;
												stringFormat2.Trimming = StringTrimming.EllipsisCharacter;
												stringFormat2.FormatFlags = StringFormatFlags.NoWrap;
												for (int i = 0; i < rows.Count; i++)
												{
													float num5 = b.Left;
													float y = (float)b.Top + (float)i * (num3 + num);
													KeyDef[] array = rows[i];
													KeyDef[] array2 = array;
													foreach (KeyDef keyDef in array2)
													{
														float num6 = keyDef.W * num2;
														if (keyDef.Vk == 0 && keyDef.Label.Length == 0)
														{
															num5 += num6;
															continue;
														}
														RectangleF rectangleF = new RectangleF(num5 + num * 0.5f, y, Math.Max(2f, num6 - num), num3);
														bool flag = keyDef.Vk != 0 && highlight != null && highlight.Contains(keyDef.Vk);
														bool flag2 = keyDef.Vk != 0 && selected != 0 && selected == keyDef.Vk;
														Brush brush;
														if (flag2)
														{
															brush = solidBrush3;
														}
														else
														{
															brush = (flag ? solidBrush2 : solidBrush);
														}
														g.FillRectangle(brush, rectangleF);
														g.DrawRectangle((flag || flag2) ? pen2 : pen, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
														if (keyDef.Label.Length > 0)
														{
															string value = null;
															if (flag && labels != null && labels.TryGetValue(keyDef.Vk, out value) && !string.IsNullOrEmpty(value))
															{
																g.DrawString(layoutRectangle: new RectangleF(rectangleF.X, rectangleF.Y + rectangleF.Height * 0.1f, rectangleF.Width, rectangleF.Height * 0.46f), s: keyDef.Label, font: font, brush: solidBrush5, format: stringFormat);
																float emSize = Math.Max(5.5f, Math.Min(num4 * 0.58f, 8.5f));
																using (Font font2 = new Font("Microsoft YaHei UI", emSize, FontStyle.Regular))
																{
																	using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(186, 224, 252)))
																	{
																		g.DrawString(layoutRectangle: new RectangleF(rectangleF.X, rectangleF.Y + rectangleF.Height * 0.52f, rectangleF.Width, rectangleF.Height * 0.46f), s: value, font: font2, brush: brush2, format: stringFormat2);
																	}
																}
															}
															else
															{
																g.DrawString(keyDef.Label, font, (flag || flag2) ? solidBrush5 : solidBrush4, rectangleF, stringFormat);
															}
														}
														num5 += num6;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		public static uint HitTest(Rectangle b, Point p)
		{
			return HitTest(b, p, Rows);
		}

		public static uint HitTest(Rectangle b, Point p, List<KeyDef[]> rows)
		{
			if (rows == null || rows.Count == 0)
			{
				rows = Rows;
			}
			float num = Math.Max(3f, (float)b.Width / 220f);
			float num2 = (float)b.Width / Units(rows);
			float num3 = ((float)b.Height - num * (float)(rows.Count - 1)) / (float)rows.Count;
			for (int i = 0; i < rows.Count; i++)
			{
				float num4 = b.Left;
				float num5 = (float)b.Top + (float)i * (num3 + num);
				KeyDef[] array = rows[i];
				KeyDef[] array2 = array;
				foreach (KeyDef keyDef in array2)
				{
					float num6 = keyDef.W * num2;
					if (keyDef.Vk != 0 && (float)p.X >= num4 && (float)p.X <= num4 + num6 && (float)p.Y >= num5 && (float)p.Y <= num5 + num3)
					{
						return keyDef.Vk;
					}
					num4 += num6;
				}
			}
			return 0u;
		}

		public static string LabelOf(uint vk)
		{
			return LabelOf(vk, Rows);
		}

		public static float Units(List<KeyDef[]> rows)
		{
			float max = 0f;
			if (rows != null)
			{
				for (int i = 0; i < rows.Count; i++)
				{
					KeyDef[] row = rows[i];
					float sum = 0f;
					if (row != null)
					{
						for (int j = 0; j < row.Length; j++)
						{
							sum += row[j].W;
						}
					}
					if (sum > max)
					{
						max = sum;
					}
				}
			}
			return (max > 0f) ? max : TotalUnits;
		}

		public static string LabelOf(uint vk, List<KeyDef[]> rows)
		{
			if (rows == null || rows.Count == 0)
			{
				rows = Rows;
			}
			foreach (KeyDef[] row in rows)
			{
				KeyDef[] array = row;
				KeyDef[] array2 = array;
				foreach (KeyDef keyDef in array2)
				{
					if (keyDef.Vk == vk && keyDef.Label.Length > 0)
					{
						return keyDef.Label;
					}
				}
			}
			if (vk >= 112 && vk <= 135)
			{
				return "F" + (vk - 111);
			}
			return ((char)vk).ToString();
		}
	}
}
