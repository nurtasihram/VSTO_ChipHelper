using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace ChipHelper {
	public partial class MainRibbon { 

		private void MainRibbon_Load(object sender, RibbonUIEventArgs e) {

		}

		private void btnCfgPage_Click(object sender, RibbonControlEventArgs e) {
			var application = Globals.ThisAddIn.Application;
			var workbook = application.ActiveWorkbook;

		}

		private void btnCfgBySheet_Click(object sender, RibbonControlEventArgs e) {

		}

		public static ChipViewer cv = null;
		private void btnOpenChipView_Click(object sender, RibbonControlEventArgs e) {
			if (cv == null || cv.IsDisposed)
				cv = new ChipViewer();
			cv.Visible = true;
		}
	}
}
