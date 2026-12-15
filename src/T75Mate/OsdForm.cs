using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace T75Mate
{
	internal class OsdForm : Form
	{
		private string _header = "";

		private List<KeyDef[]> _rows = KbLayout.Rows;

		private readonly HashSet<uint> _hl = new HashSet<uint>();

		private readonly Dictionary<uint, string> _labels = new Dictionary<uint, string>();

		private static readonly Color KeyColor = Color.FromArgb(255, 0, 255);

		private Rectangle _panel = Rectangle.Empty;

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 134217728;
				createParams.ExStyle |= 128;
				createParams.ExStyle |= 524288;
				return createParams;
			}
		}

		[DllImport("user32.dll")]
		private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

		[DllImport("user32.dll")]
		private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll")]
		private static extern bool IsWindowVisible(IntPtr hWnd);

		[DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
		private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

		[DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
		private static extern int SetWindowLong(IntPtr hWnd, int nIndex, IntPtr newLong);

		[DllImport("user32.dll")]
		private static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

		[DllImport("user32.dll")]
		private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

		[DllImport("user32.dll")]
		private static extern bool BringWindowToTop(IntPtr hWnd);

		[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
		private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

		[DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
		private static extern IntPtr SetWindowLongPtr32(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

		private static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
		{
			return (IntPtr.Size == 8) ? SetWindowLongPtr64(hWnd, nIndex, dwNewLong) : SetWindowLongPtr32(hWnd, nIndex, dwNewLong);
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern int GetWindowTextW(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

		internal static string WinDesc(IntPtr h)
		{
			if (h == IntPtr.Zero)
			{
				return "none";
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder(128);
				GetClassName(h, stringBuilder, 256);
				StringBuilder stringBuilder2 = new StringBuilder(128);
				GetWindowTextW(h, stringBuilder2, 256);
				return stringBuilder.ToString() + "|" + stringBuilder2.ToString();
			}
			catch
			{
				return "?";
			}
		}

		[DllImport("dwmapi.dll")]
		private static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out int value, int size);

		public OsdForm(string title)
		{
			_header = title ?? "";
			FormBorderStyle = FormBorderStyle.None;
			ShowInTaskbar = false;
			TopMost = true;
			StartPosition = FormStartPosition.Manual;
			BackColor = Color.FromArgb(24, 24, 28);
			DoubleBuffered = true;
		}

		private static string Shorten(string v, int n)
		{
			if (string.IsNullOrEmpty(v))
			{
				return v;
			}
			string text = v;
			int num = text.LastIndexOf('：');
			if (num < 0)
			{
				num = text.LastIndexOf(':');
			}
			if (num >= 0 && num + 1 < text.Length)
			{
				text = text.Substring(num + 1);
			}
			int num2 = text.IndexOfAny(new char[5] { '（', '(', '，', ',', '、' });
			if (num2 > 0)
			{
				text = text.Substring(0, num2);
			}
			if (text.Length > n)
			{
				text = text.Substring(0, n);
			}
			return text.Trim();
		}

		public void ShowKeys(string header, List<OsdItem> items, bool atTop = false)
		{
			_header = header ?? "";
			_rows = KbProfiles.Current.Rows ?? KbLayout.Rows;
			_hl.Clear();
			_labels.Clear();
			if (items != null)
			{
				foreach (OsdItem item in items)
				{
					if (item.Vk != 0)
					{
						_hl.Add(item.Vk);
						if (!string.IsNullOrEmpty(item.Desc))
						{
							_labels[item.Vk] = Shorten(item.Desc, 6);
						}
					}
				}
			}
			int count = _rows.Count;
			int num = 34;
			int num2 = 1080;
			int num3 = 42 + count * num + 12;
			Screen primaryScreen = Screen.PrimaryScreen;
			Width = num2;
			Height = num3;
			Left = primaryScreen.Bounds.Left + (primaryScreen.Bounds.Width - num2) / 2;
			Top = primaryScreen.Bounds.Top + (primaryScreen.Bounds.Height - num3) / 2;
			try
			{
				Region = new Region(RoundedPath(new Rectangle(0, 0, num2, num3), 14));
			}
			catch
			{
			}
			TopMost = true;
			ShowNoActivate();
		}

		internal void ShowNoActivate()
		{
			IntPtr h = Handle;
			try
			{
				SetWindowLongPtr(h, -8, IntPtr.Zero);
			}
			catch
			{
			}
			ShowWindow(h, 4);
			try
			{
				SetLayeredWindowAttributes(h, 0u, 235, 2u);
			}
			catch
			{
			}
			SetWindowPos(h, new IntPtr(-1), 0, 0, 0, 0, 83u);
			SetWindowPos(h, new IntPtr(-1), 0, 0, 0, 0, 83u);
			try
			{
				BringWindowToTop(h);
			}
			catch
			{
			}
			Invalidate();
			Update();
			try
			{
				Timer t = new Timer();
				t.Interval = 120;
				t.Tick += (object param0, EventArgs param1) =>
				{
					t.Stop();
					t.Dispose();
					try
					{
						if (IsWindowVisible(h))
						{
							SetWindowPos(h, new IntPtr(-1), 0, 0, 0, 0, 83u);
							BringWindowToTop(h);
						}
					}
					catch
					{
					}
				};
				t.Start();
			}
			catch
			{
			}
		}

		internal string Diag()
		{
			int value = -1;
			try
			{
				DwmGetWindowAttribute(Handle, 14, out value, 4);
			}
			catch
			{
			}
			int num = 0;
			try
			{
				num = GetWindowLong(Handle, -20);
			}
			catch
			{
			}
			return string.Concat("hwnd=", Handle, " vis=", Visible, " iswin=", IsWindowVisible(Handle), " cloaked=", value, " bounds=", Bounds, " ex=0x", num.ToString("X"), " topmost=", TopMost, " region=", Region != null, " owner=", GetWindow(Handle, 4u), "(", WinDesc(GetWindow(Handle, 4u)), ") onTopVis=", IsWindowVisible(GetWindow(Handle, 4u)));
		}

		private static GraphicsPath RoundedPath(Rectangle r, int rad)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			int num = rad * 2;
			graphicsPath.AddArc(r.X, r.Y, num, num, 180f, 90f);
			graphicsPath.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
			graphicsPath.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
			graphicsPath.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (SolidBrush brush = new SolidBrush(Color.FromArgb(242, 24, 24, 28)))
			{
				graphics.FillRectangle(brush, ClientRectangle);
			}
			using (Pen pen = new Pen(Color.FromArgb(90, 70, 70, 82), 1f))
			{
				graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
			}
			using (Font font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold))
			{
				using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(170, 172, 184)))
				{
					graphics.DrawString(_header, font, brush2, 18f, 12f);
				}
			}
			using (SolidBrush brush3 = new SolidBrush(Color.FromArgb(120, 200, 255)))
			{
				graphics.FillRectangle(brush3, 12, 13, 3, 12);
			}
			using (Font font2 = new Font("Microsoft YaHei UI", 8f))
			{
				using (SolidBrush brush4 = new SolidBrush(Color.FromArgb(128, 132, 142)))
				{
					graphics.DrawString("高亮 = 已绑定功能", font2, brush4, Width - 138, 14f);
				}
			}
			Rectangle b = new Rectangle(14, 34, Width - 28, Height - 44);
			KbLayout.Draw(graphics, b, _hl, 0u, _labels, _rows);
		}
	}
}
