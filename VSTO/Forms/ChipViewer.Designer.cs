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

namespace ChipHelper {
	partial class ChipViewer {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			ComponentResourceManager resources = new ComponentResourceManager(typeof(ChipViewer));
			sbar = new StatusStrip();
			tsLabUnit = new ToolStripStatusLabel();
			tsLabScale = new ToolStripStatusLabel();
			tsProg = new ToolStripProgressBar();
			menuMain = new MenuStrip();
			menuWindow = new ToolStripMenuItem();
			menuConfig = new ToolStripMenuItem();
			menuPadList = new ToolStripMenuItem();
			menuHelp = new ToolStripMenuItem();
			menuAbout = new ToolStripMenuItem();
			tabPage1 = new TabPage();
			tabView = new ChipHelper.Dockables.TabView();
			sbar.SuspendLayout();
			menuMain.SuspendLayout();
			SuspendLayout();
			// 
			// sbar
			// 
			sbar.ImageScalingSize = new Size(24, 24);
			sbar.Items.AddRange(new ToolStripItem[] { tsLabUnit, tsLabScale, tsProg });
			sbar.Location = new Point(0, 853);
			sbar.Name = "sbar";
			sbar.Padding = new Padding(1, 0, 20, 0);
			sbar.Size = new Size(1332, 42);
			sbar.TabIndex = 0;
			sbar.Text = "statusStrip1";
			// 
			// tsLabUnit
			// 
			tsLabUnit.Name = "tsLabUnit";
			tsLabUnit.Size = new Size(56, 35);
			tsLabUnit.Text = "[unit]";
			// 
			// tsLabScale
			// 
			tsLabScale.Name = "tsLabScale";
			tsLabScale.Size = new Size(193, 35);
			tsLabScale.Text = "Scale: 100% x 200 DPI";
			// 
			// tsProg
			// 
			tsProg.Name = "tsProg";
			tsProg.Size = new Size(144, 34);
			// 
			// menuMain
			// 
			menuMain.ImageScalingSize = new Size(24, 24);
			menuMain.Items.AddRange(new ToolStripItem[] { menuWindow, menuHelp });
			menuMain.Location = new Point(0, 0);
			menuMain.Name = "menuMain";
			menuMain.Padding = new Padding(13, 5, 0, 5);
			menuMain.Size = new Size(1332, 37);
			menuMain.TabIndex = 1;
			menuMain.Text = "menuStrip1";
			// 
			// menuWindow
			// 
			menuWindow.DropDownItems.AddRange(new ToolStripItem[] { menuConfig, menuPadList });
			menuWindow.Name = "menuWindow";
			menuWindow.Size = new Size(96, 27);
			menuWindow.Text = "&Window";
			menuWindow.Click += menuWindow_Click;
			// 
			// menuConfig
			// 
			menuConfig.Name = "menuConfig";
			menuConfig.Size = new Size(202, 34);
			menuConfig.Text = "Configures";
			menuConfig.Click += menuConfig_Click;
			// 
			// menuPadList
			// 
			menuPadList.Name = "menuPadList";
			menuPadList.Size = new Size(202, 34);
			menuPadList.Text = "Pad List";
			menuPadList.Click += menuPadList_Click;
			// 
			// menuHelp
			// 
			menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuAbout });
			menuHelp.Name = "menuHelp";
			menuHelp.Size = new Size(66, 27);
			menuHelp.Text = "&Help";
			// 
			// menuAbout
			// 
			menuAbout.Name = "menuAbout";
			menuAbout.Size = new Size(162, 34);
			menuAbout.Text = "&About";
			menuAbout.Click += menuAbout_Click;
			// 
			// tabPage1
			// 
			tabPage1.Location = new Point(4, 4);
			tabPage1.Name = "tabPage1";
			tabPage1.Padding = new Padding(3);
			tabPage1.Size = new Size(1529, 915);
			tabPage1.TabIndex = 0;
			tabPage1.Text = "tabPage1";
			tabPage1.UseVisualStyleBackColor = true;
			// 
			// tabView
			// 
			tabView.Alignment = TabAlignment.Top;
			tabView.Dock = DockStyle.Fill;
			tabView.ImeMode = ImeMode.NoControl;
			tabView.Location = new Point(0, 37);
			tabView.Margin = new Padding(0);
			tabView.Name = "tabView";
			tabView.Padding = new Padding(6, 5, 6, 5);
			tabView.SelectedPage = null;
			tabView.Size = new Size(1332, 816);
			tabView.TabIndex = 2;
			// 
			// ChipViewer
			// 
			AutoScaleDimensions = new SizeF(13F, 28F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1332, 895);
			Controls.Add(tabView);
			Controls.Add(sbar);
			Controls.Add(menuMain);
			Font = new Font("Cambria", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = (Icon)resources.GetObject("$this.Icon");
			MainMenuStrip = menuMain;
			Margin = new Padding(5);
			Name = "ChipViewer";
			Text = "Chip Viewer";
			Load += ChipViewer_Load;
			sbar.ResumeLayout(false);
			sbar.PerformLayout();
			menuMain.ResumeLayout(false);
			menuMain.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.StatusStrip sbar;
		private System.Windows.Forms.MenuStrip menuMain;
		private System.Windows.Forms.ToolStripMenuItem menuHelp;
		private System.Windows.Forms.ToolStripMenuItem menuAbout;
		private System.Windows.Forms.ToolStripStatusLabel tsLabScale;
		private System.Windows.Forms.ToolStripMenuItem menuWindow;
		private System.Windows.Forms.ToolStripMenuItem menuConfig;
		private System.Windows.Forms.ToolStripMenuItem menuPadList;
		private ToolStripProgressBar tsProg;
		private ToolStripStatusLabel tsLabUnit;
		private TabPage tabPage1;
		private Dockables.TabView tabView;
	}
}