using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace T75Mate
{
	internal class KbPanel : Control
	{
		public readonly HashSet<uint> Highlight = new HashSet<uint>();

		public uint Selected;

		public List<KeyDef[]> Rows = KbLayout.Rows;

		private Rectangle KeyArea
		{
			get
			{
				return new Rectangle(6, 6, Width - 12, Height - 12);
			}
		}

		public event EventHandler SelectedChanged;

		public KbPanel()
		{
			DoubleBuffered = true;
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
			BackColor = Color.FromArgb(32, 33, 38);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			using (SolidBrush brush = new SolidBrush(BackColor))
			{
				graphics.FillRectangle(brush, ClientRectangle);
			}
			KbLayout.Draw(graphics, KeyArea, Highlight, Selected, null, Rows);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			uint num = KbLayout.HitTest(KeyArea, e.Location, Rows);
			if (num != 0)
			{
				Selected = num;
				Invalidate();
				if (SelectedChanged != null)
				{
					SelectedChanged(this, EventArgs.Empty);
				}
			}
		}
	}
}
