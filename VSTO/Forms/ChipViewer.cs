using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChipHelper.Dockables;

namespace ChipHelper {
	public partial class ChipViewer : Form {

		private PropFrm<FrmConfig> frmConfig;
		private PropFrm<FrmPadsList> frmPadList;

		public ChipViewer() {
			frmConfig = new PropFrm<FrmConfig>(this);
			frmPadList = new PropFrm<FrmPadsList>(this);
			//designView = new DesignView();
			InitializeComponent();
		}

		private void ChipViewer_Load(object sender, EventArgs e) {
			tabView.AddPage(new PanelView() { Text = "AAA1asd" });
			tabView.AddPage(new PanelView() { Text = "AAA22" });
			var testPanel = new PanelView() { Text = "BBBvv" };
			testPanel.Controls.Add(new Button() {
				Text = "Test",
				Size = new Size(100, 50),
				Location = new Point(10, 10)
			});
			tabView.AddPage(testPanel, 0);
			tabView.Alignment = TabAlignment.Top;
			//tabView.AlignmentButton = ContentAlignment.MiddleLeft;
			//tabView.TabPages.Add("Test");
			//designView.Parent = mainView;
			//var btn = new Button();
			//designView.Controls.Add(btn);
			//btn.Visible = false;
			//btn.Text = "Test";
			//btn.Size = new Size(100, 50);
		}

		#region MenuStrip
		private void menuConfig_Click(object sender, EventArgs e) => frmConfig.Visible = !frmConfig.Visible;
		private void menuPadList_Click(object sender, EventArgs e) => frmPadList.Visible = !frmPadList.Visible;

		private void menuWindow_Click(object sender, EventArgs e) {
			menuConfig.Checked = frmConfig.Visible;
			menuPadList.Checked = frmPadList.Visible;
		}
		private void menuAbout_Click(object sender, EventArgs e) {

		}
		#endregion

		#region StatusStrip
		#endregion

		private void tabView_SelectedIndexChanged(object sender, EventArgs e) {

		}

		private void tabView_SelectedIndexChanged_1(object sender, EventArgs e) {

		}
	}
}
