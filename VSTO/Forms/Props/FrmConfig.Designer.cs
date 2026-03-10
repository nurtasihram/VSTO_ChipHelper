namespace ChipHelper {
	partial class FrmConfig {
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConfig));
			this.splitMain = new System.Windows.Forms.SplitContainer();
			this.propsView = new System.Windows.Forms.PropertyGrid();
			this.splitSub = new System.Windows.Forms.SplitContainer();
			this.btnRefresh = new System.Windows.Forms.Button();
			this.cbxBook = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
			this.splitMain.Panel1.SuspendLayout();
			this.splitMain.Panel2.SuspendLayout();
			this.splitMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.splitSub)).BeginInit();
			this.splitSub.Panel1.SuspendLayout();
			this.splitSub.Panel2.SuspendLayout();
			this.splitSub.SuspendLayout();
			this.SuspendLayout();
			// 
			// splitMain
			// 
			resources.ApplyResources(this.splitMain, "splitMain");
			this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
			this.splitMain.Name = "splitMain";
			// 
			// splitMain.Panel1
			// 
			this.splitMain.Panel1.Controls.Add(this.propsView);
			// 
			// splitMain.Panel2
			// 
			this.splitMain.Panel2.Controls.Add(this.splitSub);
			this.splitMain.TabStop = false;
			// 
			// propsView
			// 
			resources.ApplyResources(this.propsView, "propsView");
			this.propsView.Name = "propsView";
			// 
			// splitSub
			// 
			resources.ApplyResources(this.splitSub, "splitSub");
			this.splitSub.Name = "splitSub";
			// 
			// splitSub.Panel1
			// 
			this.splitSub.Panel1.Controls.Add(this.btnRefresh);
			// 
			// splitSub.Panel2
			// 
			this.splitSub.Panel2.Controls.Add(this.cbxBook);
			// 
			// btnRefresh
			// 
			resources.ApplyResources(this.btnRefresh, "btnRefresh");
			this.btnRefresh.Name = "btnRefresh";
			this.btnRefresh.UseVisualStyleBackColor = true;
			this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
			// 
			// cbxBook
			// 
			resources.ApplyResources(this.cbxBook, "cbxBook");
			this.cbxBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbxBook.FormattingEnabled = true;
			this.cbxBook.Name = "cbxBook";
			this.cbxBook.SelectedIndexChanged += new System.EventHandler(this.cbxBook_SelectedIndexChanged);
			this.cbxBook.Click += new System.EventHandler(this.cbxBook_DropDown);
			// 
			// FrmConfig
			// 
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.Controls.Add(this.splitMain);
			this.DoubleBuffered = true;
			this.Name = "FrmConfig";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.TopMost = true;
			this.Load += new System.EventHandler(this.ChipViewConfig_Load);
			this.splitMain.Panel1.ResumeLayout(false);
			this.splitMain.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
			this.splitMain.ResumeLayout(false);
			this.splitSub.Panel1.ResumeLayout(false);
			this.splitSub.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitSub)).EndInit();
			this.splitSub.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Button btnRefresh;
		private System.Windows.Forms.ComboBox cbxBook;
		private System.Windows.Forms.PropertyGrid propsView;
		private System.Windows.Forms.SplitContainer splitMain;
		private System.Windows.Forms.SplitContainer splitSub;
	}
}