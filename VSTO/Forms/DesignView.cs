using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ChipHelper.VSTO.Forms {

	[DesignerCategory("Code")]
	internal partial class DesignView : Panel {
		private const int ResizeGripSize = 8;
		private const int MinControlSize = 10;
		private Control activeControl;
		private bool isDragging;
		private bool isResizing;
		private Point dragStartScreen;
		private Rectangle originalBounds;

		public DesignView() {
			InitializeDesignerSurface();
		}

		public Control CreateDesignControl(Type controlType) {
			if (controlType == null) {
				throw new ArgumentNullException(nameof(controlType));
			}

			var control = Activator.CreateInstance(controlType) as Control;
			if (control != null) {
				control.Location = Point.Empty;
				Controls.Add(control);
				RegisterDesignControl(control);
			}

			return control;
		}

		private void InitializeDesignerSurface() {
			ControlAdded += OnDesignViewControlAdded;
			foreach (Control control in Controls) {
				RegisterDesignControl(control);
			}
		}

		private void OnDesignViewControlAdded(object sender, ControlEventArgs e) {
			RegisterDesignControl(e.Control);
		}

		private void RegisterDesignControl(Control control) {
			if (control == null) {
				return;
			}

			control.MouseDown += DesignControl_MouseDown;
			control.MouseMove += DesignControl_MouseMove;
			control.MouseUp += DesignControl_MouseUp;
			control.ControlAdded += (s, e) => RegisterDesignControl(e.Control);
		}

		private void DesignControl_MouseDown(object sender, MouseEventArgs e) {
			if (e.Button != MouseButtons.Left) {
				return;
			}

			var target = sender as Control;
			if (target == null || target == this) {
				return;
			}

			StartDragOrResize(target, e.Location);
		}

		private void DesignControl_MouseMove(object sender, MouseEventArgs e) {
			if (activeControl != null && (isDragging || isResizing)) {
				UpdateDragOrResize();
				return;
			}

			var target = sender as Control;
			if (target == null || target == this) {
				Cursor = Cursors.Default;
				return;
			}

			Cursor = IsInResizeGrip(target, e.Location) ? Cursors.SizeNWSE : Cursors.SizeAll;
		}

		private void DesignControl_MouseUp(object sender, MouseEventArgs e) {
			if (e.Button != MouseButtons.Left) {
				return;
			}

			StopDragOrResize();
		}

		private void StartDragOrResize(Control target, Point localPoint) {
			activeControl = target;
			dragStartScreen = Control.MousePosition;
			originalBounds = target.Bounds;
			isResizing = IsInResizeGrip(target, localPoint);
			isDragging = !isResizing;
			Capture = true;
		}

		private void UpdateDragOrResize() {
			var delta = new Point(Control.MousePosition.X - dragStartScreen.X, Control.MousePosition.Y - dragStartScreen.Y);
			var newBounds = originalBounds;

			if (isDragging) {
				newBounds.X += delta.X;
				newBounds.Y += delta.Y;
			} else if (isResizing) {
				newBounds.Width = Math.Max(MinControlSize, originalBounds.Width + delta.X);
				newBounds.Height = Math.Max(MinControlSize, originalBounds.Height + delta.Y);
			}

			activeControl.Bounds = newBounds;
		}

		private void StopDragOrResize() {
			isDragging = false;
			isResizing = false;
			activeControl = null;
			Capture = false;
			Cursor = Cursors.Default;
		}

		private static bool IsInResizeGrip(Control control, Point localPoint) {
			return localPoint.X >= control.Width - ResizeGripSize
				&& localPoint.Y >= control.Height - ResizeGripSize;
		}
	}
}
