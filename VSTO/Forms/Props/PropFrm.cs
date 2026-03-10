using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace ChipHelper {
	public class PropFrm<FrmSub> where FrmSub : Form {
		public FrmSub frm;
		public ChipViewer parent;
		public PropFrm(ChipViewer parent) {
			this.parent = parent;
		}
		private void SetPropFrmEvents() {
			frm.FormClosed += (s, e) => frm = null;
			frm.Resize += (s, e) => {
				switch (frm.WindowState) {
				case FormWindowState.Minimized:
					frm.Hide();
					break;
				default:
					return;
				}
				frm.WindowState = FormWindowState.Normal;
			};
		}
		private void CreateSubForm() {
			frm = (FrmSub)Activator.CreateInstance(typeof(FrmSub), parent);
			frm.Location = new Point(parent.Location.X + parent.Width, parent.Location.Y);
			frm.StartPosition = FormStartPosition.Manual;
			SetPropFrmEvents();
		}
		public bool Visible {
			get {
				if (frm == null)
					return false;
				if (frm.IsDisposed) {
					frm = null;
					return false;
				}
				return frm.Visible;
			}
			set {
				if (frm == null || frm.IsDisposed)
					CreateSubForm();
				frm.Visible = value;
			}
		}
	}
}
