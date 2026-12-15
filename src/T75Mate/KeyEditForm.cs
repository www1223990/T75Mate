using System;
using System.Drawing;
using System.Windows.Forms;

namespace T75Mate
{
	internal class KeyEditForm : Form
	{
		public HotkeySpec Spec;

		private TextBox _key;

		private ComboBox _action;

		private TextBox _target;

		private Button _browse;

		private uint _vk;

		private uint _mods;

		public KeyEditForm(HotkeySpec src)
		{
			Spec = new HotkeySpec();
			if (src != null)
			{
				Spec.Id = src.Id;
				Spec.Label = src.Label;
				Spec.Modifiers = src.Modifiers;
				Spec.VirtualKey = src.VirtualKey;
				Spec.ActionType = src.ActionType;
				Spec.Target = src.Target;
				Spec.Args = src.Args;
			}
			_vk = Spec.VirtualKey;
			_mods = Spec.Modifiers;
			Text = "编辑动作";
			StartPosition = FormStartPosition.CenterParent;
			ClientSize = new Size(470, 210);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Font = new Font("Microsoft YaHei UI", 9f);
			Label label = new Label();
			label.Text = "按键";
			label.SetBounds(18, 20, 60, 20);
			Controls.Add(label);
			_key = new TextBox();
			_key.SetBounds(86, 18, 160, 24);
			_key.Text = SettingsForm.Describe(Spec);
			_key.ReadOnly = true;
			_key.KeyDown += (object s, KeyEventArgs e) =>
			{
				e.SuppressKeyPress = true;
				if (e.KeyCode != Keys.ControlKey && e.KeyCode != Keys.ShiftKey && e.KeyCode != Keys.Menu)
				{
					_mods = 0u;
					if (e.Control)
					{
						_mods |= 2u;
					}
					if (e.Alt)
					{
						_mods |= 1u;
					}
					if (e.Shift)
					{
						_mods |= 4u;
					}
					_vk = (uint)e.KeyCode;
					HotkeySpec h = new HotkeySpec
					{
						Modifiers = _mods,
						VirtualKey = _vk
					};
					_key.Text = SettingsForm.Describe(h);
				}
			};
			Controls.Add(_key);
			Label label2 = new Label();
			label2.Text = "动作";
			label2.SetBounds(18, 58, 60, 20);
			Controls.Add(label2);
			_action = new ComboBox();
			_action.DropDownStyle = ComboBoxStyle.DropDownList;
			_action.SetBounds(86, 56, 340, 24);
			_action.Items.AddRange(new object[8] { "打开程序", "关闭程序", "开关程序", "打开网页", "开关网页", "显示/隐藏程序窗口", "运行命令", "预览提示" });
			_action.SelectedIndex = TypeIndexOf(Spec.ActionType);
			_action.SelectedIndexChanged += (object param0, EventArgs param1) =>
			{
				UpdateTarget();
			};
			Controls.Add(_action);
			Label label3 = new Label();
			label3.Text = "目标";
			label3.SetBounds(18, 96, 60, 20);
			Controls.Add(label3);
			_target = new TextBox();
			_target.SetBounds(86, 94, 280, 24);
			_target.Text = Spec.Target ?? "";
			Controls.Add(_target);
			_browse = new Button();
			_browse.Text = "浏览…";
			_browse.SetBounds(374, 93, 52, 26);
			_browse.Click += (object param0, EventArgs param1) =>
			{
				using (OpenFileDialog openFileDialog = new OpenFileDialog())
				{
					openFileDialog.Filter = "程序 (*.exe)|*.exe|所有文件 (*.*)|*.*";
					if (openFileDialog.ShowDialog(this) == DialogResult.OK)
					{
						_target.Text = openFileDialog.FileName;
					}
				}
			};
			Controls.Add(_browse);
			Button button = new Button();
			button.Text = "确定";
			button.SetBounds(288, 156, 78, 28);
			button.DialogResult = DialogResult.OK;
			button.Click += (object param0, EventArgs param1) =>
			{
				Commit();
			};
			Controls.Add(button);
			Button button2 = new Button();
			button2.Text = "取消";
			button2.SetBounds(374, 156, 78, 28);
			button2.DialogResult = DialogResult.Cancel;
			Controls.Add(button2);
			AcceptButton = button;
			CancelButton = button2;
			UpdateTarget();
		}

		internal static int TypeIndexOf(string t)
		{
			switch ((t ?? "").ToLowerInvariant())
			{
			case "launch":
				return 0;
			case "kill":
				return 1;
			case "toggle":
				return 2;
			case "url":
				return 3;
			case "urlapp":
				return 4;
			case "appwin":
				return 5;
			case "cmd":
				return 6;
			case "osd":
				return 7;
			default:
				return 0;
			}
		}

		internal static string TypeOf(int idx)
		{
			switch (idx)
			{
			case 1:
				return "kill";
			case 2:
				return "toggle";
			case 3:
				return "url";
			case 4:
				return "urlapp";
			case 5:
				return "appwin";
			case 6:
				return "cmd";
			case 7:
				return "osd";
			default:
				return "launch";
			}
		}

		private void UpdateTarget()
		{
			string text = TypeOf(_action.SelectedIndex);
			bool flag = text != "osd";
			_target.Enabled = flag;
			_browse.Enabled = flag && (text == "launch" || text == "toggle" || text == "kill");
		}

		private void Commit()
		{
			Spec.Modifiers = _mods;
			Spec.VirtualKey = _vk;
			Spec.ActionType = TypeOf(_action.SelectedIndex);
			Spec.Target = _target.Text.Trim();
			Spec.Label = _key.Text;
		}
	}
}
