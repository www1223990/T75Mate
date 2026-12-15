using System;
using System.Drawing;
using System.Windows.Forms;

namespace T75Mate
{
	internal class OsdEditForm : Form
	{
		public OsdItem Item;

		private TextBox _combo;

		private TextBox _desc;

		public OsdEditForm(OsdItem src)
		{
			Item = new OsdItem();
			if (src != null)
			{
				Item.Combo = src.Combo;
				Item.Desc = src.Desc;
				Item.Vk = src.Vk;
			}
			Text = "组合键说明";
			StartPosition = FormStartPosition.CenterParent;
			ClientSize = new Size(420, 160);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Font = new Font("Microsoft YaHei UI", 9f);
			Label label = new Label();
			label.Text = "组合键";
			label.SetBounds(18, 20, 60, 20);
			Controls.Add(label);
			_combo = new TextBox();
			_combo.SetBounds(86, 18, 300, 24);
			_combo.Text = Item.Combo ?? "";
			Controls.Add(_combo);
			Label label2 = new Label();
			label2.Text = "说明";
			label2.SetBounds(18, 58, 60, 20);
			Controls.Add(label2);
			_desc = new TextBox();
			_desc.SetBounds(86, 56, 300, 24);
			_desc.Text = Item.Desc ?? "";
			Controls.Add(_desc);
			Button button = new Button();
			button.Text = "确定";
			button.SetBounds(220, 106, 78, 28);
			button.DialogResult = DialogResult.OK;
			button.Click += (object param0, EventArgs param1) =>
			{
				Item.Combo = (_combo.Text ?? "").Trim();
				Item.Desc = (_desc.Text ?? "").Trim();
			};
			Controls.Add(button);
			Button button2 = new Button();
			button2.Text = "取消";
			button2.SetBounds(308, 106, 78, 28);
			button2.DialogResult = DialogResult.Cancel;
			Controls.Add(button2);
			AcceptButton = button;
			CancelButton = button2;
		}
	}
}
