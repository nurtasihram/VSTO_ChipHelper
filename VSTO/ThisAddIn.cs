using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Tools.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using Excel = Microsoft.Office.Interop.Excel;
using Office = Microsoft.Office.Core;

namespace ChipHelper {
	public partial class ThisAddIn {
		private void ThisAddIn_Startup(object sender, System.EventArgs e) {
		}

		private void ThisAddIn_Shutdown(object sender, System.EventArgs e) {
		}

		#region VSTO 產生的程式碼

		/// <summary>
		/// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
		/// 這個方法的內容。
		/// </summary>
		private void InternalStartup() {
			this.Startup += new System.EventHandler(ThisAddIn_Startup);
			this.Shutdown += new System.EventHandler(ThisAddIn_Shutdown);
		}

		#endregion
	}

	public enum CellTypes {
		None = 0,
		Number,
		Text,
		Formula,
		Error,
		NA,
	}

	public static class ExcelHelper {
		public static bool IsNumber(object value) => Globals.ThisAddIn.Application.WorksheetFunction.IsNumber(value);
		public static bool IsText(object value) => Globals.ThisAddIn.Application.WorksheetFunction.IsText(value);
		public static bool IsFormula(Range range) => Globals.ThisAddIn.Application.WorksheetFunction.IsFormula(range);
		public static bool IsError(object value) => Globals.ThisAddIn.Application.WorksheetFunction.IsError(value);
		public static bool IsNA(object value) => Globals.ThisAddIn.Application.WorksheetFunction.IsNA(value);
		public static bool IsAddressOf(string address, Excel.Worksheet sheet) {
			Excel.Range range = null;
			try {
				range = sheet.Range[address];
			} catch {
				return false;
			}
			return range != null;
		}
	}


}
