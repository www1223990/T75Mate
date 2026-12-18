using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace T75Mate
{
	internal class SettingsForm : Form
	{
		private List<HotkeySpec> _hotkeys = new List<HotkeySpec>();

		private Config _cfg;

		private ListView _list;

		private ComboBox _src;

		private CheckBox _hold;

		private CheckBox _rctrl;

		private NumericUpDown _fnms;

		private KbPanel _kb;

		private bool _init = true;

		private static readonly string[] SrcNames = new string[11]
		{
			"全局热键", "Ctrl 组合键", "Win 组合键", "Alt 组合键", "Fn 组合键", "Win+Ctrl 组合键（Win 先按）", "Ctrl+Win 组合键（Ctrl 先按）", "Win+Shift 组合键", "Win+Alt 组合键", "Ctrl+Shift 组合键",
			"Ctrl+Alt 组合键"
		};

		private static readonly string[] SrcPrefix = new string[11]
		{
			"", "Ctrl+", "Win+", "Alt+", "Fn+", "Win+Ctrl+", "Ctrl+Win+", "Win+Shift+", "Win+Alt+", "Ctrl+Shift+",
			"Ctrl+Alt+"
		};

		private int CurIndex
		{
			get
			{
				return (_src != null) ? _src.SelectedIndex : 0;
			}
		}

		public SettingsForm()
		{
			Text = "键盘拓展 按键映射";
			StartPosition = FormStartPosition.CenterScreen;
			ClientSize = new Size(940, 596);
			MinimumSize = new Size(820, 560);
			Font = new Font("Microsoft YaHei UI", 9f);
			BackColor = Color.FromArgb(246, 247, 250);
			Label label = new Label();
			label.Text = "按键映射与面板";
			label.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
			label.SetBounds(18, 12, 300, 26);
			Controls.Add(label);
			Label label2 = new Label();
			label2.Text = "点键盘上的按键即可绑定「打开/关闭程序」「打开/关闭网页」「运行命令」；用下拉框切换要编辑的组合键面板。";
			label2.ForeColor = Color.FromArgb(110, 115, 125);
			label2.SetBounds(18, 42, 900, 20);
			Controls.Add(label2);
			_kb = new KbPanel();
			_kb.Rows = KbProfiles.Current.Rows ?? KbLayout.Rows;
			_kb.SetBounds(18, 68, 904, 252);
			KbPanel kb = _kb;
			EventHandler value = (object param0, EventArgs param1) =>
			{
				OnKeyPicked();
			};
			kb.SelectedChanged += value;
			Controls.Add(_kb);
			Label label3 = new Label();
			label3.Text = "编辑内容";
			label3.SetBounds(18, 331, 62, 22);
			Controls.Add(label3);
			_src = new ComboBox();
			_src.DropDownStyle = ComboBoxStyle.DropDownList;
			_src.SetBounds(84, 327, 180, 26);
			string[] srcNames = SrcNames;
			string[] array = srcNames;
			foreach (string item in array)
			{
				_src.Items.Add(item);
			}
			Controls.Add(_src);
			_list = new ListView();
			_list.View = View.Details;
			_list.FullRowSelect = true;
			_list.MultiSelect = false;
			_list.HideSelection = false;
			_list.SetBounds(18, 360, 904, 118);
			_list.Columns.Add("按键", 200);
			_list.Columns.Add("动作 / 说明", 200);
			_list.Columns.Add("目标 / 键位", 480);
			_list.DoubleClick += (object param0, EventArgs param1) =>
			{
				EditSelected();
			};
			Controls.Add(_list);
			AddButton("添加", 18, 490, (object param0, EventArgs param1) =>
			{
				AddItem();
			});
			AddButton("编辑", 104, 490, (object param0, EventArgs param1) =>
			{
				EditSelected();
			});
			AddButton("删除", 190, 490, (object param0, EventArgs param1) =>
			{
				DeleteSelected();
			});
			_hold = new CheckBox();
			_hold.Text = "按住显示、松开隐藏（Ctrl / Win / Alt）";
			_hold.SetBounds(300, 480, 300, 22);
			Controls.Add(_hold);
			_rctrl = new CheckBox();
			_rctrl.Text = "右 Ctrl 显示 Fn 面板";
			_rctrl.SetBounds(300, 504, 200, 22);
			Controls.Add(_rctrl);
			Label label4 = new Label();
			label4.Text = "Fn 面板停留";
			label4.SetBounds(520, 505, 80, 20);
			Controls.Add(label4);
			_fnms = new NumericUpDown();
			_fnms.Minimum = 1m;
			_fnms.Maximum = 10m;
			_fnms.SetBounds(602, 502, 56, 24);
			Controls.Add(_fnms);
			Label label5 = new Label();
			label5.Text = "秒";
			label5.SetBounds(664, 505, 20, 20);
			Controls.Add(label5);
			Button button = AddButton("保存并生效", 690, 490, (object param0, EventArgs param1) =>
			{
				SaveAll();
			});
			button.BackColor = Color.FromArgb(30, 144, 255);
			button.ForeColor = Color.White;
			button.FlatStyle = FlatStyle.Flat;
			AddButton("关闭", 806, 490, (object param0, EventArgs param1) =>
			{
				Close();
			});
			Label label6 = new Label();
			label6.Text = "提示：Fn 单键在电脑侧没有按键事件，所以用「右 Ctrl」触发 Fn 组合键面板；面板内容随这里的增删即时更新。";
			label6.ForeColor = Color.FromArgb(130, 134, 142);
			label6.SetBounds(18, 536, 900, 20);
			Controls.Add(label6);
			_init = false;
			_src.SelectedIndex = 0;
			LoadItems();
		}

		private Button AddButton(string text, int x, int y, EventHandler onClick)
		{
			Button button = new Button();
			button.Text = text;
			button.SetBounds(x, y, 78, 28);
			button.Click += onClick;
			Controls.Add(button);
			return button;
		}

		private List<OsdItem> CurrentOsd()
		{
			if (_cfg == null)
			{
				return null;
			}
			switch (CurIndex)
			{
			case 1:
				return _cfg.CtrlOsd;
			case 2:
				return _cfg.WinOsd;
			case 3:
				return _cfg.AltOsd;
			case 4:
				return _cfg.FnOsd;
			case 5:
				return _cfg.WinCtrlOsd;
			case 6:
				return _cfg.CtrlWinOsd;
			case 7:
				return _cfg.WinShiftOsd;
			case 8:
				return _cfg.WinAltOsd;
			case 9:
				return _cfg.CtrlShiftOsd;
			case 10:
				return _cfg.CtrlAltOsd;
			default:
				return null;
			}
		}

		private void LoadItems()
		{
			if (_init || _list == null)
			{
				return;
			}
			try
			{
				_cfg = ConfigLoader.Load();
			}
			catch
			{
				_cfg = ConfigLoader.Default();
			}
			if (_cfg == null)
			{
				return;
			}
			_hotkeys = new List<HotkeySpec>(_cfg.Hotkeys);
			if (_kb != null)
			{
				_kb.Rows = KbProfiles.Current.Rows ?? KbLayout.Rows;
			}
			if (_hold != null)
			{
				_hold.Checked = _cfg.HoldMode;
			}
			if (_rctrl != null)
			{
				_rctrl.Checked = _cfg.RightCtrlFn;
			}
			if (_fnms != null)
			{
				int num = ((_cfg.FnPanelMs > 0) ? (_cfg.FnPanelMs / 1000) : 3);
				if (num < 1)
				{
					num = 1;
				}
				if (num > 10)
				{
					num = 10;
				}
				_fnms.Value = num;
			}
			RefreshList();
		}

		private void RefreshList()
		{
			if (_list == null)
			{
				return;
			}
			_list.BeginUpdate();
			_list.Items.Clear();
			HashSet<uint> highlight = _kb.Highlight;
			highlight.Clear();
			List<OsdItem> list = CurrentOsd();
			if (list == null)
			{
				foreach (HotkeySpec hotkey in _hotkeys)
				{
					if (hotkey.VirtualKey != 0)
					{
						highlight.Add(hotkey.VirtualKey);
					}
					ListViewItem listViewItem = new ListViewItem(Describe(hotkey));
					listViewItem.SubItems.Add(ActionName(hotkey.ActionType));
					listViewItem.SubItems.Add(hotkey.Target ?? "");
					listViewItem.Tag = hotkey;
					_list.Items.Add(listViewItem);
				}
			}
			else
			{
				foreach (OsdItem item in list)
				{
					if (item.Vk != 0)
					{
						highlight.Add(item.Vk);
					}
					ListViewItem listViewItem = new ListViewItem(item.Combo ?? "");
					listViewItem.SubItems.Add(item.Desc ?? "");
					listViewItem.SubItems.Add((item.Vk != 0) ? KeyName(item.Vk) : "");
					listViewItem.Tag = item;
					_list.Items.Add(listViewItem);
				}
			}
			_list.EndUpdate();
			_kb.Invalidate();
		}

		internal static string ActionName(string t)
		{
			switch ((t ?? "").ToLowerInvariant())
			{
			case "launch":
				return "打开程序";
			case "kill":
				return "关闭程序";
			case "toggle":
				return "开关程序";
			case "url":
				return "打开网页";
			case "urlapp":
				return "开关网页";
			case "urltoggle":
				return "开关网页";
			case "appwin":
				return "显示/隐藏程序窗口";
			case "cmd":
				return "运行命令";
			case "osd":
				return "预览提示";
			default:
				return t ?? "";
			}
		}

		internal static string Describe(HotkeySpec h)
		{
			List<string> list = new List<string>();
			if ((h.Modifiers & 2) != 0)
			{
				list.Add("Ctrl");
			}
			if ((h.Modifiers & 1) != 0)
			{
				list.Add("Alt");
			}
			if ((h.Modifiers & 4) != 0)
			{
				list.Add("Shift");
			}
			if ((h.Modifiers & 8) != 0)
			{
				list.Add("Win");
			}
			list.Add(KeyName(h.VirtualKey));
			return string.Join("+", list.ToArray());
		}

		internal static string KeyName(uint vk)
		{
			if (vk >= 112 && vk <= 135)
			{
				return "F" + (vk - 111);
			}
			if (vk >= 48 && vk <= 57)
			{
				return ((char)vk).ToString();
			}
			if (vk >= 65 && vk <= 90)
			{
				return ((char)vk).ToString();
			}
			switch (vk)
			{
			case 32u:
				return "Space";
			case 13u:
				return "Enter";
			case 27u:
				return "Esc";
			case 9u:
				return "Tab";
			case 8u:
				return "Back";
			case 45u:
				return "Ins";
			case 46u:
				return "Del";
			case 36u:
				return "Home";
			case 35u:
				return "End";
			case 33u:
				return "PgUp";
			case 34u:
				return "PgDn";
			case 37u:
				return "Left";
			case 38u:
				return "Up";
			case 39u:
				return "Right";
			case 40u:
				return "Down";
			default:
				return "0x" + vk.ToString("X2");
			}
		}

		private void OnKeyPicked()
		{
			uint selected = _kb.Selected;
			if (selected == 0)
			{
				return;
			}
			List<OsdItem> list = CurrentOsd();
			if (list != null)
			{
				string combo = SrcPrefix[CurIndex] + KeyName(selected);
				OsdItem osdItem = null;
				foreach (OsdItem item in list)
				{
					if (item.Vk == selected)
					{
						osdItem = item;
						break;
					}
				}
				if (osdItem != null)
				{
					EditOsd(osdItem);
					return;
				}
				OsdItem osdItem2 = new OsdItem();
				osdItem2.Combo = combo;
				osdItem2.Desc = "";
				osdItem2.Vk = selected;
				osdItem2.Mask = ConfigLoader.MaskOf(combo);
				OsdItem src = osdItem2;
				OsdEditForm osdEditForm = new OsdEditForm(src);
				if (osdEditForm.ShowDialog(this) == DialogResult.OK)
				{
					list.Add(osdEditForm.Item);
					RefreshList();
				}
				return;
			}
			HotkeySpec hotkeySpec = null;
			foreach (HotkeySpec hotkey in _hotkeys)
			{
				if (hotkey.VirtualKey == selected)
				{
					hotkeySpec = hotkey;
					break;
				}
			}
			if (hotkeySpec != null)
			{
				EditSpec(hotkeySpec, true);
				return;
			}
			HotkeySpec hotkeySpec2 = new HotkeySpec();
			hotkeySpec2.Id = "hk-" + selected.ToString("X2");
			hotkeySpec2.VirtualKey = selected;
			hotkeySpec2.ActionType = "launch";
			HotkeySpec src2 = hotkeySpec2;
			KeyEditForm keyEditForm = new KeyEditForm(src2);
			if (keyEditForm.ShowDialog(this) == DialogResult.OK)
			{
				_hotkeys.Add(keyEditForm.Spec);
				RefreshList();
			}
		}

		private void AddItem()
		{
			List<OsdItem> list = CurrentOsd();
			if (list != null)
			{
				uint selected = _kb.Selected;
				string combo = ((selected != 0) ? (SrcPrefix[CurIndex] + KeyName(selected)) : "");
				OsdItem osdItem = new OsdItem();
				osdItem.Combo = combo;
				osdItem.Desc = "";
				osdItem.Vk = selected;
				osdItem.Mask = ConfigLoader.MaskOf(combo);
				OsdItem src = osdItem;
				OsdEditForm osdEditForm = new OsdEditForm(src);
				if (osdEditForm.ShowDialog(this) == DialogResult.OK)
				{
					list.Add(osdEditForm.Item);
					RefreshList();
				}
			}
			else
			{
				HotkeySpec hotkeySpec = new HotkeySpec();
				hotkeySpec.ActionType = "launch";
				HotkeySpec hotkeySpec2 = hotkeySpec;
				if (_kb.Selected != 0)
				{
					hotkeySpec2.VirtualKey = _kb.Selected;
				}
				KeyEditForm keyEditForm = new KeyEditForm(hotkeySpec2);
				if (keyEditForm.ShowDialog(this) == DialogResult.OK)
				{
					_hotkeys.Add(keyEditForm.Spec);
					RefreshList();
				}
			}
		}

		private void EditSelected()
		{
			if (_list.SelectedItems.Count == 0)
			{
				return;
			}
			object tag = _list.SelectedItems[0].Tag;
			OsdItem osdItem = tag as OsdItem;
			if (osdItem != null)
			{
				EditOsd(osdItem);
				return;
			}
			HotkeySpec hotkeySpec = tag as HotkeySpec;
			if (hotkeySpec != null)
			{
				EditSpec(hotkeySpec, false);
			}
		}

		private void EditOsd(OsdItem o)
		{
			OsdEditForm osdEditForm = new OsdEditForm(o);
			if (osdEditForm.ShowDialog(this) == DialogResult.OK)
			{
				o.Combo = osdEditForm.Item.Combo;
				o.Desc = osdEditForm.Item.Desc;
				o.Mask = ConfigLoader.MaskOf(o.Combo);
				o.Vk = ConfigLoader.KeyOfCombo(o.Combo);
				RefreshList();
			}
		}

		private void EditSpec(HotkeySpec h, bool keepKey)
		{
			KeyEditForm keyEditForm = new KeyEditForm(h);
			if (keyEditForm.ShowDialog(this) == DialogResult.OK)
			{
				h.Label = keyEditForm.Spec.Label;
				h.Modifiers = keyEditForm.Spec.Modifiers;
				h.VirtualKey = (keepKey ? h.VirtualKey : keyEditForm.Spec.VirtualKey);
				h.ActionType = keyEditForm.Spec.ActionType;
				h.Target = keyEditForm.Spec.Target;
				h.Args = keyEditForm.Spec.Args;
				RefreshList();
			}
		}

		private void DeleteSelected()
		{
			if (_list.SelectedItems.Count == 0)
			{
				return;
			}
			object tag = _list.SelectedItems[0].Tag;
			OsdItem osdItem = tag as OsdItem;
			if (osdItem != null)
			{
				List<OsdItem> list = CurrentOsd();
				if (list != null)
				{
					list.Remove(osdItem);
				}
				RefreshList();
			}
			else
			{
				HotkeySpec hotkeySpec = tag as HotkeySpec;
				if (hotkeySpec != null)
				{
					_hotkeys.Remove(hotkeySpec);
					RefreshList();
				}
			}
		}

		private void SaveAll()
		{
			try
			{
				if (_cfg == null)
				{
					_cfg = ConfigLoader.Load();
				}
				_cfg.Hotkeys = new List<HotkeySpec>(_hotkeys);
				if (_hold != null)
				{
					_cfg.HoldMode = _hold.Checked;
				}
				if (_rctrl != null)
				{
					_cfg.RightCtrlFn = _rctrl.Checked;
				}
				if (_fnms != null)
				{
					_cfg.FnPanelMs = (int)_fnms.Value * 1000;
				}
				ConfigLoader.Save(_cfg);
				TrayContext.ReloadNow();
				MessageBox.Show(this, "已保存并生效。", "键盘拓展", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "保存失败：" + ex.Message, "键盘拓展", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
	}
}
