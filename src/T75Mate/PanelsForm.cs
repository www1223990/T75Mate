using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace T75Mate
{
	internal class PanelsForm : Form
	{
		private ComboBox _sel;

		private KbPanel _kb;

		private ListView _list;

		private Label _cnt;

		private Label _hint;

		private string Mode
		{
			get
			{
				switch ((_sel != null) ? _sel.SelectedIndex : 0)
				{
				case 1:
					return "win";
				case 2:
					return "alt";
				case 3:
					return "fn";
				case 4:
					return "winctrl";
				case 5:
					return "ctrlwin";
				case 6:
					return "winshift";
				case 7:
					return "winalt";
				case 8:
					return "ctrlshift";
				case 9:
					return "ctrlalt";
				default:
					return "ctrl";
				}
			}
		}

		public PanelsForm()
		{
			Text = "T75Mate 快捷键总览";
			ClientSize = new Size(1004, 690);
			StartPosition = FormStartPosition.CenterScreen;
			BackColor = Color.FromArgb(30, 32, 38);
			ForeColor = Color.Gainsboro;
			Font = new Font("Microsoft YaHei UI", 9f);
			Label label = new Label();
			label.Text = "面板：";
			label.SetBounds(18, 18, 48, 22);
			Controls.Add(label);
			_sel = new ComboBox();
			_sel.DropDownStyle = ComboBoxStyle.DropDownList;
			_sel.Items.AddRange(new object[10] { "Ctrl 面板", "Win 面板", "Alt 面板", "Fn 面板", "Win+Ctrl（Win 先按）", "Ctrl+Win（Ctrl 先按）", "Win+Shift", "Win+Alt", "Ctrl+Shift", "Ctrl+Alt" });
			_sel.SetBounds(70, 16, 150, 24);
			_sel.SelectedIndex = 0;
			ComboBox sel = _sel;
			EventHandler value = (object param0, EventArgs param1) =>
			{
				Reload();
			};
			sel.SelectedIndexChanged += value;
			Controls.Add(_sel);
			_hint = new Label();
			_hint.Text = "上方是面板在屏幕上的实际显示效果（高亮的键就是面板里会出现的键），下方是完整清单。";
			_hint.SetBounds(238, 20, 740, 20);
			_hint.ForeColor = Color.Gray;
			Controls.Add(_hint);
			_kb = new KbPanel();
			_kb.SetBounds(18, 52, 968, 296);
			Controls.Add(_kb);
			_list = new ListView();
			_list.View = View.Details;
			_list.FullRowSelect = true;
			_list.Columns.Add("组合键", 200);
			_list.Columns.Add("功能", 750);
			_list.SetBounds(18, 360, 968, 286);
			Controls.Add(_list);
			_cnt = new Label();
			_cnt.SetBounds(18, 654, 968, 22);
			_cnt.ForeColor = Color.Gray;
			Controls.Add(_cnt);
			Shown += (object param0, EventArgs param1) =>
			{
				Reload();
			};
			KbProfile prof = KbProfiles.Current;
			Text = "T75Mate 快捷键总览 - " + prof.Name;
		}

		private void Reload()
		{
			List<OsdItem> list = TrayContext.PanelItems(Mode);
			_kb.Rows = KbProfiles.Current.Rows ?? KbLayout.Rows;
			_kb.Highlight.Clear();
			_list.BeginUpdate();
			_list.Items.Clear();
			foreach (OsdItem item in list)
			{
				if (item.Vk != 0)
				{
					_kb.Highlight.Add(item.Vk);
				}
				ListViewItem listViewItem = new ListViewItem(string.IsNullOrEmpty(item.Combo) ? "(空)" : item.Combo);
				listViewItem.SubItems.Add((item.Desc == null) ? "" : item.Desc);
				_list.Items.Add(listViewItem);
			}
			_list.EndUpdate();
			_kb.Invalidate();
			_cnt.Text = "共 " + list.Count + " 条；当前键盘：" + KbProfiles.Current.Name;
		}
	}
}
