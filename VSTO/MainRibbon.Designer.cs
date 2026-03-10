namespace ChipHelper {
	partial class MainRibbon : Microsoft.Office.Tools.Ribbon.RibbonBase {
		/// <summary>
		/// 設計工具所需的變數。
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		public MainRibbon()
			: base(Globals.Factory.GetRibbonFactory()) {
			InitializeComponent();
		}

		/// <summary> 
		/// 清除任何使用中的資源。
		/// </summary>
		/// <param name="disposing">如果應該處置 Managed 資源則為 true，否則為 false。</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region 元件設計工具產生的程式碼

		/// <summary>
		/// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
		/// 這個方法的內容。
		/// </summary>
		private void InitializeComponent() {
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainRibbon));
			this.tab1 = this.Factory.CreateRibbonTab();
			this.group4 = this.Factory.CreateRibbonGroup();
			this.btnOpenChipView = this.Factory.CreateRibbonButton();
			this.group1 = this.Factory.CreateRibbonGroup();
			this.btnCfgByBook = this.Factory.CreateRibbonButton();
			this.btnCfgBySheet = this.Factory.CreateRibbonButton();
			this.group2 = this.Factory.CreateRibbonGroup();
			this.button1 = this.Factory.CreateRibbonButton();
			this.group3 = this.Factory.CreateRibbonGroup();
			this.button2 = this.Factory.CreateRibbonButton();
			this.printDialog1 = new System.Windows.Forms.PrintDialog();
			this.tab1.SuspendLayout();
			this.group4.SuspendLayout();
			this.group1.SuspendLayout();
			this.group2.SuspendLayout();
			this.group3.SuspendLayout();
			this.SuspendLayout();
			// 
			// tab1
			// 
			this.tab1.ControlId.ControlIdType = Microsoft.Office.Tools.Ribbon.RibbonControlIdType.Office;
			this.tab1.Groups.Add(this.group4);
			this.tab1.Groups.Add(this.group1);
			this.tab1.Groups.Add(this.group2);
			this.tab1.Groups.Add(this.group3);
			resources.ApplyResources(this.tab1, "tab1");
			this.tab1.Name = "tab1";
			// 
			// group4
			// 
			this.group4.Items.Add(this.btnOpenChipView);
			resources.ApplyResources(this.group4, "group4");
			this.group4.Name = "group4";
			// 
			// btnOpenChipView
			// 
			resources.ApplyResources(this.btnOpenChipView, "btnOpenChipView");
			this.btnOpenChipView.Name = "btnOpenChipView";
			this.btnOpenChipView.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnOpenChipView_Click);
			// 
			// group1
			// 
			this.group1.Items.Add(this.btnCfgByBook);
			this.group1.Items.Add(this.btnCfgBySheet);
			resources.ApplyResources(this.group1, "group1");
			this.group1.Name = "group1";
			// 
			// btnCfgByBook
			// 
			resources.ApplyResources(this.btnCfgByBook, "btnCfgByBook");
			this.btnCfgByBook.Name = "btnCfgByBook";
			this.btnCfgByBook.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnCfgPage_Click);
			// 
			// btnCfgBySheet
			// 
			resources.ApplyResources(this.btnCfgBySheet, "btnCfgBySheet");
			this.btnCfgBySheet.Name = "btnCfgBySheet";
			this.btnCfgBySheet.Click += new Microsoft.Office.Tools.Ribbon.RibbonControlEventHandler(this.btnCfgBySheet_Click);
			// 
			// group2
			// 
			this.group2.Items.Add(this.button1);
			resources.ApplyResources(this.group2, "group2");
			this.group2.Name = "group2";
			// 
			// button1
			// 
			resources.ApplyResources(this.button1, "button1");
			this.button1.Name = "button1";
			// 
			// group3
			// 
			this.group3.Items.Add(this.button2);
			resources.ApplyResources(this.group3, "group3");
			this.group3.Name = "group3";
			// 
			// button2
			// 
			resources.ApplyResources(this.button2, "button2");
			this.button2.Name = "button2";
			// 
			// printDialog1
			// 
			this.printDialog1.UseEXDialog = true;
			// 
			// MainRibbon
			// 
			this.Name = "MainRibbon";
			this.RibbonType = "Microsoft.Excel.Workbook";
			this.Tabs.Add(this.tab1);
			this.Load += new Microsoft.Office.Tools.Ribbon.RibbonUIEventHandler(this.MainRibbon_Load);
			this.tab1.ResumeLayout(false);
			this.tab1.PerformLayout();
			this.group4.ResumeLayout(false);
			this.group4.PerformLayout();
			this.group1.ResumeLayout(false);
			this.group1.PerformLayout();
			this.group2.ResumeLayout(false);
			this.group2.PerformLayout();
			this.group3.ResumeLayout(false);
			this.group3.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		internal Microsoft.Office.Tools.Ribbon.RibbonTab tab1;
		internal Microsoft.Office.Tools.Ribbon.RibbonGroup group1;
		internal Microsoft.Office.Tools.Ribbon.RibbonButton btnCfgByBook;
		private System.Windows.Forms.PrintDialog printDialog1;
		internal Microsoft.Office.Tools.Ribbon.RibbonButton btnCfgBySheet;
		internal Microsoft.Office.Tools.Ribbon.RibbonGroup group2;
		internal Microsoft.Office.Tools.Ribbon.RibbonButton button1;
		internal Microsoft.Office.Tools.Ribbon.RibbonGroup group3;
		internal Microsoft.Office.Tools.Ribbon.RibbonButton button2;
		internal Microsoft.Office.Tools.Ribbon.RibbonGroup group4;
		internal Microsoft.Office.Tools.Ribbon.RibbonButton btnOpenChipView;
	}

	partial class ThisRibbonCollection {
		internal MainRibbon MainRibbon {
			get {
				return this.GetRibbon<MainRibbon>();
			}
		}
	}
}
