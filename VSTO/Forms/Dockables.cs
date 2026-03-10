using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChipHelper.Dockables {

	[StructLayout(LayoutKind.Sequential)]
	public struct Rect {
		public int Left, Top, Right, Bottom;

		public int X0 {
			get => Left; set => Left = value;
		}
		public int Y0 {
			get => Top; set => Top = value;
		}
		public int X1 {
			get => Right; set => Right = value;
		}
		public int Y1 {
			get => Bottom; set => Bottom = value;
		}

		public Point LeftTop {
			get => new Point(Left, Top);
			set {
				Left = value.X;
				Top = value.Y;
			}
		}
		public Point RightTop {
			get => new Point(Right, Top);
			set { 
				Right = value.X;
				Top = value.Y;
			}
		}
		public Point LeftBottom {
			get => new Point(Left, Bottom);
			set {
				Left = value.X;
				Bottom = value.Y;
			}
		}
		public Point RightBottom {
			get => new Point(Right, Bottom);
			set {
				Right = value.X;
				Bottom = value.Y;
			}
		}

		public int Width => Right - Left + 1;
		public int Height => Bottom - Top + 1;
		public System.Drawing.Size Size => new Size(Width, Height);

		public Rect(int i = 0) {
			Left = Top = Right = Bottom = i;
		}
		public Rect(Point p) {
			Left = Right = p.X;
			Top = Bottom = p.Y;
		}
		public Rect(Size s) {
			Left = Top = 0;
			Right = s.Width - 1;
			Bottom = s.Height - 1;
		}
		public Rect(Point p, Size s) {
			Left = p.X;
			Top = p.Y;
			Right = p.X + s.Width - 1;
			Bottom = p.Y + s.Height - 1;
		}
		public Rect(Size s, Point p) {
			Right = p.X;
			Bottom = p.Y;
			Left = Right - s.Width + 1;
			Top = Bottom - s.Height + 1;
		}
		public Rect(int left, int top, int right, int bottom) {
			Left = left;
			Top = top;
			Right = right;
			Bottom = bottom;
		}

		public static implicit operator Rectangle(Rect r) => new Rectangle(r.LeftTop, r.Size);
		public static implicit operator Rect(Rectangle r) => new Rect(r.Left, r.Top, r.Right, r.Bottom);
		public static implicit operator bool(Rect r) => r.Left <= r.Right && r.Top <= r.Bottom;

		public static bool operator <=(Point p, Rect r) =>
			r.Left <= p.X && p.X <= r.Right &&
			r.Top <= p.Y && p.Y <= r.Bottom;
		public static bool operator >=(Point p, Rect r) => p <= r;

		#region 
		public static Rect operator +(Point off, Rect r1) => r1 + off;
		public static Rect operator -(Point off, Rect r1) => r1 - off;
		public static Rect operator +(int off, Rect r1) => r1 + off;
		public static Rect operator -(int off, Rect r1) => r1 - off;

		public static Rect operator +(Rect r1, Rect r2) => new Rect(
			r1.Left + r2.Left, r1.Top + r2.Top,
			r1.Right + r2.Right, r1.Bottom + r2.Bottom);
		public static Rect operator -(Rect r1, Rect r2) => new Rect(
			r1.Left - r2.Left, r1.Top - r2.Top,
			r1.Right - r2.Right, r1.Bottom - r2.Bottom);

		public static Rect operator +(Rect r1, int off) => new Rect(
			r1.Left + off, r1.Top + off,
			r1.Right + off, r1.Bottom + off);
		public static Rect operator -(Rect r1, int off) => new Rect(
			r1.Left - off, r1.Top - off,
			r1.Right - off, r1.Bottom - off);

		public static Rect operator +(Rect r1, Point off) => new Rect(
			r1.Left + off.X, r1.Top + off.Y,
			r1.Right + off.X, r1.Bottom + off.Y);
		public static Rect operator -(Rect r1, Point off) => new Rect(
			r1.Left - off.X, r1.Top - off.Y,
			r1.Right - off.X, r1.Bottom - off.Y);

		public static Rect operator *(Rect r1, int off) => new Rect(
			r1.Left - off, r1.Top - off,
			r1.Right + off, r1.Bottom + off);
		public static Rect operator /(Rect r1, int off) => new Rect(
			r1.Left + off, r1.Top + off,
			r1.Right - off, r1.Bottom - off);

		public static Rect operator *(Rect r1, Point off) => new Rect(
			r1.Left - off.X, r1.Top - off.Y,
			r1.Right + off.X, r1.Bottom + off.Y);
		public static Rect operator /(Rect r1, Point off) => new Rect(
			r1.Left + off.X, r1.Top + off.Y,
			r1.Right - off.X, r1.Bottom - off.Y);

		public static Rect operator &(Rect r1, Rect r2) => new Rect(
			Math.Max(r1.Left, r2.Left), Math.Max(r1.Top, r2.Top),
			Math.Min(r1.Right, r2.Right), Math.Min(r1.Bottom, r2.Bottom));
		#endregion
	}

	internal static partial class Helpers {
		#region WinAPI 
		[DllImport("user32.dll")]
		private static extern IntPtr WindowFromPoint(Point point);

		private const uint GaRoot = 2;
		[DllImport("user32.dll")]
		private static extern IntPtr GetAncestor(IntPtr hWnd, uint flags);

		private const uint GwHwndNext = 2;
		[DllImport("user32.dll")]
		private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

		[DllImport("user32.dll")]
		private static extern bool IsWindowVisible(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern bool GetWindowRect(IntPtr hWnd, out Rect rect);
		#endregion

		public static PanelView Find(Form excludeForm, Point screenPoint) {
			foreach (var form in GetOpenFormsForHitTest(excludeForm)) {
				var panel = FindInChild(form, screenPoint);
				if (panel != null && !IsCovered(excludeForm, panel, screenPoint))
					return panel;
			}
			return null;
		}

		private static Form[] GetOpenFormsForHitTest(Form excludeForm) {
			return Application.OpenForms.Cast<Form>()
				.Where(form => form != excludeForm && form.Visible && !form.IsDisposed)
				.ToArray();
		}

		private static bool IsCovered(Form excludeForm, PanelView panel, Point screenPoint) {
			var panelForm = panel.FindForm();
			if (panelForm == null)
				return true;
			var topForm = GetTopmost(excludeForm, screenPoint);
			if (topForm == null || topForm == excludeForm || topForm != panelForm)
				return true;
			var hitControl = GetDeepest(panelForm, screenPoint);
			return hitControl == null || !IsAncestor(panel, hitControl);
		}

		private static Form GetTopmost(Form excludeForm, Point screenPoint) {
			var handle = WindowFromPoint(screenPoint);
			var root = handle == IntPtr.Zero ? IntPtr.Zero : GetAncestor(handle, GaRoot);
			var excludeHandle = excludeForm?.Handle ?? IntPtr.Zero;
			while (root != IntPtr.Zero) {
				if (root != excludeHandle && IsWindowVisible(root) && IsWindow(root, screenPoint)) {
					var control = Control.FromHandle(root);
					if (control is Form form)
						return form;
					return control?.FindForm();
				}
				root = GetWindow(root, GwHwndNext);
			}
			return null;
		}

		private static Control GetDeepest(Control root, Point screenPoint) {
			if (!root.Visible)
				return null;
			var clientPoint = root.PointToClient(screenPoint);
			var child = root.GetChildAtPoint(clientPoint, GetChildAtPointSkip.Disabled | GetChildAtPointSkip.Invisible);
			if (child == null)
				return root;
			return GetDeepest(child, screenPoint) ?? child;
		}

		private static bool IsWindow(IntPtr hWnd, Point screenPoint) {
			if (!GetWindowRect(hWnd, out var rect))
				return false;
			return screenPoint >= rect;
		}

		private static PanelView FindInChild(Control root, Point screenPoint) {
			if (root is PanelView panel) {
				var panelBounds = panel.RectangleToScreen(panel.ClientRectangle);
				if (panelBounds.Contains(screenPoint))
					return panel;
			}
			foreach (Control child in root.Controls) {
				var found = FindInChild(child, screenPoint);
				if (found != null)
					return found;
			}
			return null;
		}

		public static Control GetAncestor(Control control) {
			var current = control;
			while (current?.Parent != null)
				current = current.Parent;
			return current;
		}
		public static bool IsAncestor(Control ancestor, Control control) {
			for (var current = control; current != null; current = current.Parent)
				if (current == ancestor)
					return true;
			return false;
		}
	}

	[Flags]
	public enum DockDirection {
		None = 0,
		Center = 1, Up = 2, Down = 4, Left = 8, Right = 16,
		Vertical = Up | Down, Horizontal = Left | Right,
		All = Center | Vertical | Horizontal
	}
	public enum DockPositions {
		None = 0,
		Centers, Edges
	}
	public enum DockableTabButton {
		Pin,
		Close
	}

	public partial class TabView : UserControl {
		private readonly Header header = new Header();
		private readonly ContentPanel content = new ContentPanel();
		private readonly List<PanelView> pages = new List<PanelView>();
		private PanelView selectedPage;
		private bool initializing;
		private TabAlignment alignment = TabAlignment.Top;
		public static int TabBorderRadius = 8;
		public static int TabBorderThickness = 3;
		public static Color TabBorderColor = Color.FromArgb(0xff, 145, 132, 238);
		private readonly TabTag tabDragTag = new TabTag();
		private bool tabDragStarted;
		private PanelView dragStartPage;

		public bool HasPages => pages.Count > 0;
		public bool FirstPageSelected => selectedPage == pages.FirstOrDefault();

		private sealed class ContentPanel : Panel {
			private readonly PanelView dockableArea = new PanelView() { Dock = DockStyle.Fill };

			public ContentPanel() {
				Dock = DockStyle.Fill;
				dockableArea.Parent = this;
				dockableArea.BringToFront();
				SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
				UpdateStyles();
			}

			public new TabView Parent {
				get => base.Parent as TabView;
				set => base.Parent = value;
			}
		}
		private class Header : FlowLayoutPanel {
			private readonly Dictionary<PanelView, Label> pageButtons = new Dictionary<PanelView, Label>();

			public class Label : Control {
				private TabAlignment alignment;

				public static int TextWidthMax = 0;
				private static string Ellipsis = "...";
				private static int TabIconMinSize = 10;
				private static int TabIconPadding = 6;
				private static int TextButtonPadding = 8;
				private static string PinGlyph = "↸", CloseGlyph = "×";
				private static StringFormat formatLabels = new StringFormat {
					Alignment = StringAlignment.Near,
					LineAlignment = StringAlignment.Center,
					FormatFlags = StringFormatFlags.NoWrap,
					Trimming = StringTrimming.None
				};

				private DockableTabButton? hoverButton;
				private DockableTabButton? pressedButton;

				private bool isHovered;
				private bool isSelected;
				private bool suppressClick;
				private bool isDragging;
				private bool dragStarted;
				private Point dragStartPoint;

				public Label(PanelView page, string text) {
					Page = page ?? throw new ArgumentNullException(nameof(page));
					Text = text;
					AutoSize = true;
					Padding = new Padding(0);
					Margin = new Padding(TabBorderThickness);
					SetStyle(
						ControlStyles.AllPaintingInWmPaint |
						ControlStyles.UserPaint |
						ControlStyles.OptimizedDoubleBuffer, true);
					UpdateStyles();
				}

				#region Properties
				public PanelView Page {
					get;
				}
				public new Header Parent {
					get => base.Parent as Header;
					set => base.Parent = value;
				}

				public TabAlignment Alignment {
					get => alignment;
					set {
						if (alignment == value)
							return;
						alignment = value;
						PerformLayout();
						Invalidate();
					}
				}

				public bool IsSelected {
					get => isSelected;
					set {
						if (isSelected == value)
							return;
						isSelected = value;
						Invalidate();
					}
				}
				#endregion

				#region Overrides
				protected override void OnTextChanged(EventArgs e) {
					PerformLayout();
					Invalidate();
				}

				protected override void OnFontChanged(EventArgs e) {
					PerformLayout();
					Invalidate();
				}

				public override Size GetPreferredSize(Size proposedSize) {
					var text = Text ?? string.Empty;
					using (var graphics = CreateGraphics()) {
						var size = graphics.MeasureString(text, Font, int.MaxValue, formatLabels);
						var width = (int)Math.Ceiling(size.Width);
						var height = (int)Math.Ceiling(size.Height);
						if (TextWidthMax > 0)
							width = Math.Min(width, TextWidthMax);
						var preferred = new Size(
							 width + Padding.Horizontal,
							 height + Padding.Vertical);
						if (alignment == TabAlignment.Top || alignment == TabAlignment.Bottom) {
							var iconSize = GetTabIconSize();
                        preferred = new Size(preferred.Width + (iconSize * 2) + TabIconPadding + (TextButtonPadding * 2), preferred.Height);
						}
						return alignment == TabAlignment.Left || alignment == TabAlignment.Right
							? new Size(preferred.Height, preferred.Width)
							: preferred;
					}
				}
				#endregion

				#region Mouse Events
				protected override void OnMouseMove(MouseEventArgs e) {
                    if (isDragging && !dragStarted && e.Button == MouseButtons.Left) {
						if (!ClientRectangle.Contains(e.Location)) {
							dragStarted = true;
							suppressClick = true;
							Parent?.BeginTabDrag(Page, this);
						}
					}
					var newHoverButton = GetButtonAtPoint(e.Location);
					if (!isHovered || newHoverButton != hoverButton) {
						isHovered = true;
						hoverButton = newHoverButton;
						Invalidate();
					}
				}

				protected override void OnMouseLeave(EventArgs e) {
					if (isHovered || hoverButton != null || pressedButton != null) {
						isHovered = false;
						hoverButton = null;
						pressedButton = null;
						Invalidate();
					}
				}

				protected override void OnMouseDown(MouseEventArgs e) {
					if (e.Button != MouseButtons.Left)
						return;
					var button = GetButtonAtPoint(e.Location);
                 if (button != null) {
						pressedButton = button;
						Invalidate();
						return;
					}
					isDragging = true;
					dragStarted = false;
					dragStartPoint = e.Location;
					Capture = true;
				}

				protected override void OnMouseUp(MouseEventArgs e) {
                  if (dragStarted) {
						Parent?.EndTabDrag();
						dragStarted = false;
						isDragging = false;
						Capture = false;
						return;
					}
                  if (pressedButton == null) {
						if (isDragging) {
							isDragging = false;
							Capture = false;
						}
						return;
					}
					var releasedButton = GetButtonAtPoint(e.Location);
					var clickedButton = pressedButton == releasedButton ? pressedButton : null;
					pressedButton = null;
					Parent?.OnLabelClick(Page);
					Invalidate();
					if (clickedButton.HasValue) {
						suppressClick = true;
						Parent.OnLabelButton(Page, clickedButton.Value);
					}
				}

				protected override void OnClick(EventArgs e) {
					if (suppressClick) {
						suppressClick = false;
						return;
					}
					Parent?.OnLabelClick(Page);
				}

				private DockableTabButton? GetButtonAtPoint(Point location) {
					if (alignment != TabAlignment.Top)
						return null;
					var showButtons = isSelected || isHovered;
					if (!TryGetPageButtonBounds(new Rectangle(0, 0, Width, Height), showButtons, out var pinRect, out var closeRect))
						return null;
					if (closeRect.Contains(location))
						return DockableTabButton.Close;
					if (pinRect.Contains(location))
						return DockableTabButton.Pin;
					return null;
				}
				#endregion

				#region Drawings
				protected override void OnPaint(PaintEventArgs e) {
					e.Graphics.Clear(BackColor);
					var bounds = new Rectangle(0, 0, Width, Height);
					var textBounds = bounds;
					var radius = Math.Min(TabBorderRadius, Math.Min(bounds.Width, bounds.Height) / 2);
                   var showButtons = alignment == TabAlignment.Top && (isSelected || isHovered);
					if (alignment == TabAlignment.Top) {
						var cornerCenter = bounds.Left + radius;
						textBounds.X = cornerCenter;
						textBounds.Width = Math.Max(0, textBounds.Width - (cornerCenter - bounds.Left));
                     var text = Text ?? string.Empty;
						var textSize = e.Graphics.MeasureString(text, Font, int.MaxValue, formatLabels);
						var textWidth = (int)Math.Ceiling(textSize.Width);
						if (TextWidthMax > 0)
							textWidth = Math.Min(textWidth, TextWidthMax);
						textBounds.Width = Math.Min(textBounds.Width, textWidth);
						if (showButtons) {
							var iconSize = GetTabIconSize();
							var iconY = bounds.Top + (bounds.Height - iconSize) / 2;
                            var pinLeft = textBounds.Right + TextButtonPadding;
							var closeLeft = pinLeft + iconSize + TabIconPadding;
                            if (closeLeft + iconSize <= bounds.Right - TextButtonPadding) {
								var pinRect = new Rectangle(pinLeft, iconY, iconSize, iconSize);
								var closeRect = new Rectangle(closeLeft, iconY, iconSize, iconSize);
								DrawTabButtons(e.Graphics, pinRect, closeRect);
							} else if (TryGetPageButtonBounds(bounds, true, out var pinRect, out var closeRect)) {
								DrawTabButtons(e.Graphics, pinRect, closeRect);
							}
						}
					} else if (showButtons && TryGetPageButtonBounds(bounds, showButtons, out var pinRect, out var closeRect)) {
                        textBounds.Width = Math.Max(0, pinRect.Left - textBounds.Left - TextButtonPadding);
						DrawTabButtons(e.Graphics, pinRect, closeRect);
					}
					var availableTextWidth = alignment == TabAlignment.Left || alignment == TabAlignment.Right
						  ? Math.Max(0, textBounds.Height)
						  : textBounds.Width;
					var displayText = GetDisplayText(e.Graphics, availableTextWidth);
					using (var brush = new SolidBrush(ForeColor)) {
						if (alignment == TabAlignment.Left || alignment == TabAlignment.Right) {
							var state = e.Graphics.Save();
							try {
								e.Graphics.TranslateTransform(Width / 2f, Height / 2f);
								e.Graphics.RotateTransform(alignment == TabAlignment.Left ? -90f : 90f);
								var rect = new RectangleF(-textBounds.Height / 2f, -textBounds.Width / 2f, textBounds.Height, textBounds.Width);
								e.Graphics.DrawString(displayText, Font, brush, rect, formatLabels);
							} finally {
								e.Graphics.Restore(state);
							}
						} else {
							var rect = new RectangleF(textBounds.Left, textBounds.Top, textBounds.Width, textBounds.Height);
							e.Graphics.DrawString(displayText, Font, brush, rect, formatLabels);
						}
					}
				}

				private void DrawTabButtons(Graphics graphics, Rectangle pinRect, Rectangle closeRect) {
					var pinHovered = hoverButton == DockableTabButton.Pin;
					var closeHovered = hoverButton == DockableTabButton.Close;
					var pinPressed = pressedButton == DockableTabButton.Pin;
					var closePressed = pressedButton == DockableTabButton.Close;
					var pinForeColor = pinPressed || pinHovered ? ControlPaint.Dark(ForeColor) : ForeColor;
					var closeForeColor = closePressed || closeHovered ? ControlPaint.Dark(ForeColor) : ForeColor;
					var pinBackColor = pinPressed ? GetPressedBackColor(BackColor) : pinHovered ? GetHighlightBackColor(BackColor) : Color.Transparent;
					var closeBackColor = closePressed ? GetPressedBackColor(BackColor) : closeHovered ? GetHighlightBackColor(BackColor) : Color.Transparent;
					DrawPinIcon(graphics, pinRect, pinForeColor, pinBackColor);
					DrawCloseIcon(graphics, closeRect, closeForeColor, closeBackColor);
				}

				private string GetDisplayText(Graphics graphics, int textWidthMax) {
					var text = Text ?? string.Empty;
					var effectiveMax = TextWidthMax > 0 ? Math.Min(TextWidthMax, textWidthMax) : textWidthMax;
					if (effectiveMax <= 0) {
						return text;
					}
					var fullSize = graphics.MeasureString(text, Font, int.MaxValue, formatLabels);
					if (fullSize.Width <= effectiveMax) {
						return text;
					}
					var left = 0;
					var right = text.Length;
					while (left < right) {
						var mid = (left + right) / 2;
						var candidate = text.Substring(0, mid) + Ellipsis;
						var size = graphics.MeasureString(candidate, Font, int.MaxValue, formatLabels);
						if (size.Width <= effectiveMax) {
							left = mid + 1;
						} else {
							right = mid;
						}
					}
					var length = Math.Max(0, left - 1);
					return length == 0 ? Ellipsis : text.Substring(0, length) + Ellipsis;
				}

				private bool TryGetPageButtonBounds(Rectangle bounds, bool applyPadding, out Rectangle pinRect, out Rectangle closeRect) {
					pinRect = Rectangle.Empty;
					closeRect = Rectangle.Empty;
                    if (applyPadding)
						bounds.Inflate(-TextButtonPadding, -TextButtonPadding);
					if (bounds.Width <= 0 || bounds.Height <= 0)
						return false;
					var iconSize = GetTabIconSize();
                   if (bounds.Width < (iconSize * 2) + TabIconPadding)
						return false;
					var iconY = bounds.Top + (bounds.Height - iconSize) / 2;
                 closeRect = new Rectangle(bounds.Right - iconSize, iconY, iconSize, iconSize);
					pinRect = new Rectangle(closeRect.Left - TabIconPadding - iconSize, iconY, iconSize, iconSize);
					return true;
				}

				private int GetTabIconSize() {
					return Math.Max(TabIconMinSize, Font.Height - 4);
				}

				private void DrawCloseIcon(Graphics graphics, Rectangle bounds, Color foreColor, Color backColor) {
					if (TryDrawGlyphIcon(graphics, bounds, foreColor, backColor, CloseGlyph))
						return;
					FillIconBackground(graphics, bounds, backColor);
					using (var borderPen = new Pen(foreColor, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
						graphics.DrawLine(borderPen, bounds.Left + 2, bounds.Top + 2, bounds.Right - 2, bounds.Bottom - 2);
						graphics.DrawLine(borderPen, bounds.Right - 2, bounds.Top + 2, bounds.Left + 2, bounds.Bottom - 2);
					}
				}

				private void DrawPinIcon(Graphics graphics, Rectangle bounds, Color foreColor, Color backColor) {
					if (TryDrawGlyphIcon(graphics, bounds, foreColor, backColor, PinGlyph))
						return;
					FillIconBackground(graphics, bounds, backColor);
					using (var borderPen = new Pen(foreColor, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
						var centerX = bounds.Left + bounds.Width / 2;
						var topY = bounds.Top + 2;
						var midY = bounds.Top + bounds.Height / 2;
						var bottomY = bounds.Bottom - 2;
						graphics.DrawLine(borderPen, bounds.Left + 2, topY + 2, bounds.Right - 2, topY + 2);
						graphics.DrawLine(borderPen, centerX, topY + 2, centerX, bottomY - 3);
						graphics.DrawLine(borderPen, centerX - 3, bottomY - 3, centerX + 3, bottomY - 3);
						using (var brush = new SolidBrush(foreColor))
							graphics.FillEllipse(brush, centerX - 2, midY - 2, 4, 4);
					}
				}

				private static void FillIconBackground(Graphics graphics, Rectangle bounds, Color backColor) {
					if (backColor.A == 0)
						return;
					using (var backBrush = new SolidBrush(backColor))
						graphics.FillRectangle(backBrush, bounds);
				}

				private bool TryDrawGlyphIcon(Graphics graphics, Rectangle bounds, Color foreColor, Color backColor, string glyph) {
					if (string.IsNullOrWhiteSpace(glyph))
						return false;
					using (var glyphFont = new Font(Font.FontFamily, Math.Max(6f, bounds.Height - 2), Font.Style, GraphicsUnit.Pixel)) {
						if (!IsGlyphAvailable(graphics, glyphFont, glyph))
							return false;
						FillIconBackground(graphics, bounds, backColor);
						TextRenderer.DrawText(
							graphics,
							glyph,
							glyphFont,
							bounds,
							foreColor,
							TextFormatFlags.HorizontalCenter |
							TextFormatFlags.VerticalCenter |
							TextFormatFlags.NoPadding |
							TextFormatFlags.NoClipping);
						return true;
					}
				}

				private static bool IsGlyphAvailable(Graphics graphics, Font font, string glyph) {
					using (var format = new StringFormat(StringFormatFlags.NoWrap | StringFormatFlags.NoFontFallback)) {
						var glyphSize = graphics.MeasureString(glyph, font, int.MaxValue, format);
						var missingSize = graphics.MeasureString("\uFFFD", font, int.MaxValue, format);
						return Math.Abs(glyphSize.Width - missingSize.Width) > 0.1f
							|| Math.Abs(glyphSize.Height - missingSize.Height) > 0.1f;
					}
				}

				private static Color GetHighlightBackColor(Color baseColor) {
					var lightened = ControlPaint.Light(baseColor, 0.4f);
					return Color.FromArgb(180, lightened);
				}

				private static Color GetPressedBackColor(Color baseColor) {
					var lightened = ControlPaint.Light(baseColor, 0.55f);
					return Color.FromArgb(220, lightened);
				}
				#endregion
			}

			public Header() {
				AutoSize = true;
				WrapContents = false;
				Padding = Margin = new Padding(0);
				Dock = DockStyle.Top;
				BackColor = Color.Transparent;
			}

			public TabAlignment Alignment {
				set {
					switch (value) {
					case TabAlignment.Right:
						Dock = DockStyle.Right;
						FlowDirection = FlowDirection.TopDown;
						break;
					case TabAlignment.Left:
						Dock = DockStyle.Left;
						FlowDirection = FlowDirection.TopDown;
						break;
					case TabAlignment.Bottom:
						Dock = DockStyle.Bottom;
						FlowDirection = FlowDirection.LeftToRight;
						break;
					case TabAlignment.Top:
						Dock = DockStyle.Top;
						FlowDirection = FlowDirection.LeftToRight;
						break;
					}
					foreach (var pair in pageButtons)
						pair.Value.Alignment = value;
					Parent?.Invalidate();
					Invalidate();
				}
			}
			public new TabView Parent {
				get => base.Parent as TabView;
				set => base.Parent = value;
			}

			internal void BeginTabDrag(PanelView page, Control label) => Parent?.BeginTabDrag(page, label);
			internal void EndTabDrag() => Parent?.EndTabDrag();

			public void Add(PanelView page, string text, int insert) {
				var label = new Label(page, text) {
					Alignment = Parent.alignment
				};
				pageButtons[page] = label;
               Controls.Add(label);
				if (insert < 0)
					insert = 0;
				else if (insert > Controls.Count - 1)
					insert = Controls.Count - 1;
				Controls.SetChildIndex(label, insert);
			}

			public void Move(PanelView page, int insert) {
				if (!pageButtons.TryGetValue(page, out var label))
					return;
				if (insert < 0)
					insert = 0;
				else if (insert > Controls.Count - 1)
					insert = Controls.Count - 1;
				Controls.SetChildIndex(label, insert);
				PerformLayout();
				Invalidate();
			}
			public void Remove(PanelView page) {
				if (pageButtons.TryGetValue(page, out var label)) {
					Controls.Remove(label);
					label.Dispose();
					pageButtons.Remove(page);
				}
			}

			public void UpdateHighlight(PanelView selectedPage) {
				foreach (var pair in pageButtons) {
					var selected = pair.Key == selectedPage;
					pair.Value.IsSelected = selected;
					pair.Value.BackColor = selected ? SystemColors.ControlLight : SystemColors.Control;
				}
			}

			protected override void OnPaint(PaintEventArgs e) {
				base.OnPaint(e);
			}
			private void OnLabelButton(PanelView page, DockableTabButton button) => Parent.OnPageButton(page, button);
			private void OnLabelClick(PanelView page) {
				if (page == null)
					return;
				Invalidate();
				Parent.SelectedPage = page;
			}
		}

		public TabView() {
			initializing = true;
			SetStyle(
				ControlStyles.AllPaintingInWmPaint |
				ControlStyles.UserPaint |
				ControlStyles.OptimizedDoubleBuffer |
				ControlStyles.ResizeRedraw, true);
			UpdateStyles();
          tabDragTag.DragEndRequested += TabDragTag_DragEndRequested;
			Controls.Add(content);
			Controls.Add(header);
			initializing = false;
		}

		public TabAlignment Alignment {
			get => alignment;
			set {
				if (alignment == value)
					return;
				header.Alignment = alignment = value;
				Invalidate();
			}
		}
		public PanelView SelectedPage {
			get => selectedPage;
			set {
				if (value == null) {
					SelectPage(null);
					return;
				}
				if (!pages.Contains(value))
					AddPage(value);
				SelectPage(value);
			}
		}
		public IReadOnlyList<PanelView> Pages => pages;

		private void BeginTabDrag(PanelView page, Control label) {
			if (tabDragStarted || label == null)
				return;
			tabDragStarted = true;
            dragStartPage = page;
            tabDragTag.InsertPositionProvider = GetInsertPosition;
			var bounds = new Rectangle(0, 0, label.Width, label.Height);
			tabDragTag.Start(null, bounds, (graphics, drawBounds) => {
				using (var bitmap = new Bitmap(drawBounds.Width, drawBounds.Height)) {
					label.DrawToBitmap(bitmap, new Rectangle(Point.Empty, drawBounds.Size));
					graphics.DrawImageUnscaled(bitmap, drawBounds.Location);
				}
			});
		}

		private void EndTabDrag() {
			if (!tabDragStarted)
				return;
           tabDragTag.InsertPositionProvider = null;
			tabDragTag.End();
			tabDragStarted = false;
           dragStartPage = null;
		}

		private void TabDragTag_DragEndRequested(object sender, EventArgs e) {
           var insertIndex = GetHeaderInsertIndex(Cursor.Position);
			if (dragStartPage != null && insertIndex >= 0)
				ReorderPage(dragStartPage, insertIndex);
			EndTabDrag();
		}

		public int GetHeaderInsertIndex(Point screenPoint) {
			if (pages.Count == 0)
				return -1;
			var headerBounds = header.RectangleToScreen(header.ClientRectangle);
			if (!headerBounds.Contains(screenPoint))
				return -1;
			var isVertical = alignment == TabAlignment.Left || alignment == TabAlignment.Right;
			var labels = header.Controls.Cast<Control>().OfType<Header.Label>().ToList();
			if (labels.Count == 0)
				return -1;
			var axisPoint = isVertical ? screenPoint.Y : screenPoint.X;
			for (var i = 0; i < labels.Count; i++) {
				var bounds = labels[i].RectangleToScreen(labels[i].ClientRectangle);
				var mid = isVertical
					? bounds.Top + (bounds.Height / 2)
					: bounds.Left + (bounds.Width / 2);
				if (axisPoint < mid)
					return i;
			}
			return labels.Count;
		}

		public (bool InsertValid, Point ScreenPos, int InsertIndex) GetInsertPosition(Point screenPoint) {
			var insertIndex = GetHeaderInsertIndex(screenPoint);
			if (insertIndex < 0)
				return (false, Point.Empty, -1);
			var labels = header.Controls.Cast<Control>().OfType<Header.Label>().ToList();
			if (labels.Count == 0)
				return (false, Point.Empty, -1);
			var headerBounds = header.RectangleToScreen(header.ClientRectangle);
			var isVertical = alignment == TabAlignment.Left || alignment == TabAlignment.Right;
			int linePos;
			if (insertIndex <= 0) {
				var firstBounds = labels[0].RectangleToScreen(labels[0].ClientRectangle);
				linePos = isVertical ? firstBounds.Top : firstBounds.Left;
			} else if (insertIndex >= labels.Count) {
				var lastBounds = labels[labels.Count - 1].RectangleToScreen(labels[labels.Count - 1].ClientRectangle);
				linePos = isVertical ? lastBounds.Bottom : lastBounds.Right;
			} else {
				var targetBounds = labels[insertIndex].RectangleToScreen(labels[insertIndex].ClientRectangle);
				linePos = isVertical ? targetBounds.Top : targetBounds.Left;
			}
			var screenPos = isVertical
				? new Point(headerBounds.Left, linePos)
				: new Point(linePos, headerBounds.Top);
			return (true, screenPos, insertIndex);
		}

		private void ReorderPage(PanelView page, int insertIndex) {
			var currentIndex = pages.IndexOf(page);
			if (currentIndex < 0)
				return;
			if (insertIndex > currentIndex)
				insertIndex--;
			if (insertIndex == currentIndex)
				return;
			pages.RemoveAt(currentIndex);
			pages.Insert(insertIndex, page);
			header.Move(page, insertIndex);
		}

		protected override void OnControlAdded(ControlEventArgs e) {
			base.OnControlAdded(e);
			if (initializing)
				return;
			if (e.Control is PanelView panelView && e.Control != content && e.Control != header) {
				Controls.Remove(panelView);
				AddPage(panelView);
			}
		}

		#region Page Management
		public void AddPage(PanelView page, int insert = 0) {
			if (page == null)
				throw new ArgumentNullException(nameof(page));

			if (pages.Contains(page))
				return;

			page.Visible = false;

         if (insert < 0)
				insert = 0;
			else if (insert > pages.Count)
				insert = pages.Count;
			pages.Insert(insert, page);
			content.Controls.Add(page);
          header.Add(page, page.Text == "" ? page.Name : page.Text, insert);

			if (selectedPage == null)
				SelectPage(page);
		}

		public bool RemovePage(PanelView page) {
			if (!pages.Remove(page))
				return false;
			header.Remove(page);

			content.Controls.Remove(page);
			if (selectedPage == page) {
				selectedPage = null;
				if (pages.Count > 0)
					SelectPage(pages[0]);
			}
			return true;
		}

		private void SelectPage(PanelView page) {
			if (selectedPage == page)
				return;
			if (selectedPage != null)
				selectedPage.Visible = false;
			selectedPage = page;
			if (selectedPage != null) {
				selectedPage.Visible = true;
				selectedPage.BringToFront();
			}
			header.UpdateHighlight(selectedPage);
			header.Invalidate();
			Invalidate();
		}

		#endregion

		protected virtual void OnPageButton(PanelView page, DockableTabButton button) {
#if DEBUG
			Console.WriteLine($"{page?.Text} on button {button}");
#endif
		}

		protected override void OnPaint(PaintEventArgs e) {
			base.OnPaint(e);
			if (!HasPages)
				return;
			var rect = content.ClientRectangle;
			rect.Offset(content.Location);
		}

		#region Keyboard Navigation
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
			if (keyData == (Keys.Control | Keys.F4)) {
				if (selectedPage != null) {
					OnPageButton(selectedPage, DockableTabButton.Close);
					return true;
				}
			}
			if (keyData == (Keys.Control | Keys.Shift | Keys.Tab)) {
				SelectPreviousPage();
				return true;
			}
			if (keyData == (Keys.Control | Keys.Tab)) {
				SelectNextPage();
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		private void SelectNextPage() {
			if (pages.Count == 0)
				return;
			var index = selectedPage != null ? pages.IndexOf(selectedPage) : -1;
			var nextIndex = (index + 1) % pages.Count;
			SelectPage(pages[nextIndex]);
		}

		private void SelectPreviousPage() {
			if (pages.Count == 0)
				return;
			var index = selectedPage != null ? pages.IndexOf(selectedPage) : 0;
			var prevIndex = (index - 1 + pages.Count) % pages.Count;
			SelectPage(pages[prevIndex]);
		}
		#endregion

	}

	public class TabStyle {
		public Color TabStripBackColor {
			get; set;
		}
		public Color TabBackColor {
			get; set;
		}
		public Color TabSelectedBackColor {
			get; set;
		}
		public Color TabBorderColor {
			get; set;
		}
		public Color TabTextColor {
			get; set;
		}
		public Color TabSelectedTextColor {
			get; set;
		}
		public Color TabButtonHoverColor {
			get; set;
		}
		public Color TabButtonPressedColor {
			get; set;
		}
	}

	internal sealed class TabTag : FormView {
		public TabPageView DraggedPage {
			get; private set;
		}
		public TabView CurrentInsertTab => currentInsertTab;
     internal Func<Point, (bool InsertValid, Point ScreenPos, int InsertIndex)> InsertPositionProvider {
			get; set;
		}
		private Bitmap dragImageBitmap;
		private Point dragImageOffset;
		private readonly System.Windows.Forms.Timer fadeTimer;
		private readonly System.Windows.Forms.Timer restoreTimer;
		private const int FadeIntervalMs = 20;
		private const int FadeDurationMs = 120;
		private const int RestoreIntervalMs = 15;
		private const int RestoreDurationMs = 90;
		private const double DefaultOpacity = 0.7d;
		private bool isFading;
		private double currentFadeStep;
		private TabView currentInsertTab;
		private Point lastDragLocation;
		private bool hasDragLocation;
		private bool isOverTabStrip;
		private bool isRestoring;
		private Point restoreStart;
		private Point restoreTarget;
		private int restoreTicks;
		private int restoreCurrentTick;

		public event EventHandler DragEndRequested;

		public TabTag() {
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
			DoubleBuffered = true;
			AutoScaleMode = AutoScaleMode.None;
			FormBorderStyle = FormBorderStyle.None;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.Manual;
			TopMost = true;
			Opacity = DefaultOpacity;
			BackColor = Color.Magenta;
			TransparencyKey = Color.Magenta;
			fadeTimer = new System.Windows.Forms.Timer { Interval = FadeIntervalMs };
			fadeTimer.Tick += FadeTimer_Tick;
			restoreTimer = new System.Windows.Forms.Timer { Interval = RestoreIntervalMs };
			restoreTimer.Tick += RestoreTimer_Tick;
		}

		protected override CreateParams CreateParams {
			get {
				var createParams = base.CreateParams;
				createParams.ExStyle |= 0x02000000;
				return createParams;
			}
		}

		public void Start(TabPageView page, Rectangle bounds, Action<Graphics, Rectangle> drawCallback) {
			if (bounds.Width <= 0 || bounds.Height <= 0)
				return;
			End(false);
			DraggedPage = page;
			dragImageBitmap = new Bitmap(bounds.Width, bounds.Height);
			using (var graphics = Graphics.FromImage(dragImageBitmap))
				drawCallback?.Invoke(graphics, new Rectangle(0, 0, bounds.Width, bounds.Height));
			dragImageOffset = new Point(bounds.Width / 2, bounds.Height / 2);
			Opacity = DefaultOpacity;
			ClientSize = bounds.Size;
			BackgroundImage = dragImageBitmap;
			BackgroundImageLayout = ImageLayout.None;
			UpdateLocation();
			Show();
			Capture = true;
			UpdateLocation();
		}

		public void UpdateLocation() {
			UpdateDragLocation(Cursor.Position, true, false);
		}

		protected override void OnMouseMove(MouseEventArgs e) {
			base.OnMouseMove(e);
			if (Capture) {
				var cursor = Cursor.Position;
				var insertValid = UpdateInsertTip(cursor);
				UpdateDragLocation(cursor, !insertValid, isOverTabStrip);
			}
		}

		protected override void OnMouseUp(MouseEventArgs e) {
			base.OnMouseUp(e);
			if (e.Button == MouseButtons.Left)
				DragEndRequested?.Invoke(this, EventArgs.Empty);
		}

		public void End() {
			End(true);
		}

		public void End(bool animate) {
			if (!Visible && dragImageBitmap == null)
				return;
			if (animate && FormView.EnableAnimations && Visible) {
				StartFadeOut();
				return;
			}
			CloseAndDispose();
		}

		private void StartFadeOut() {
			if (!Visible || isFading)
				return;
			var totalTicks = Math.Max(1, FadeDurationMs / fadeTimer.Interval);
			currentFadeStep = Opacity / totalTicks;
			isFading = true;
			fadeTimer.Start();
		}

		private void FadeTimer_Tick(object sender, EventArgs e) {
			if (!Visible) {
				CloseAndDispose();
				return;
			}
			Opacity = Math.Max(0d, Opacity - currentFadeStep);
			if (Opacity <= 0d)
				CloseAndDispose();
		}

		private void CloseAndDispose() {
			if (fadeTimer.Enabled)
				fadeTimer.Stop();
			if (restoreTimer.Enabled)
				restoreTimer.Stop();
			isFading = false;
			isRestoring = false;
			if (Capture)
				Capture = false;
			if (Visible)
				Hide();
			Opacity = DefaultOpacity;
			if (dragImageBitmap != null) {
				dragImageBitmap.Dispose();
				dragImageBitmap = null;
			}
			BackgroundImage = null;
			DraggedPage = null;
			currentInsertTab = null;
			hasDragLocation = false;
		}

		private bool UpdateInsertTip(Point screenPoint) {
			(bool InsertValid, Point ScreenPos, int InsertIndex) insertPosition;
			if (InsertPositionProvider != null) {
				insertPosition = InsertPositionProvider(screenPoint);
				if (insertPosition.InsertValid) {
                    isOverTabStrip = true;
					UpdateInsertLocation(new Point(insertPosition.ScreenPos.X - dragImageOffset.X, insertPosition.ScreenPos.Y - dragImageOffset.Y));
					return true;
				}
				isOverTabStrip = false;
				return false;
			}
			var targetTab = FindDockableTabAtPoint(screenPoint);
			if (targetTab == null) {
				currentInsertTab = null;
				isOverTabStrip = false;
				return false;
			}
			currentInsertTab = targetTab;
			isOverTabStrip = true;
			insertPosition = currentInsertTab.GetInsertPosition(screenPoint);
			if (insertPosition.InsertValid) {
				UpdateInsertLocation(new Point(insertPosition.ScreenPos.X - dragImageOffset.X, insertPosition.ScreenPos.Y - dragImageOffset.Y));
				return true;
			}
			return false;
		}

		private void UpdateDragLocation(Point cursorPosition, bool applyLocation, bool animateRestore) {
			if (!Visible)
				return;
			lastDragLocation = new Point(cursorPosition.X - dragImageOffset.X, cursorPosition.Y - dragImageOffset.Y);
			hasDragLocation = true;
			if (applyLocation) {
				if (!FormView.EnableAnimations || !animateRestore) {
					StopRestoreAnimation();
					Location = lastDragLocation;
					return;
				}
				StartRestoreAnimation(lastDragLocation);
				return;
			}
			if (!animateRestore)
				StopRestoreAnimation();
		}

		private void UpdateInsertLocation(Point target) {
			if (!FormView.EnableAnimations || !isOverTabStrip) {
				StopRestoreAnimation();
				Location = target;
				return;
			}
			StartRestoreAnimation(target);
		}

		private void StartRestoreAnimation(Point target) {
			if (!FormView.EnableAnimations) {
				StopRestoreAnimation();
				Location = target;
				return;
			}
			if (!Visible) {
				StopRestoreAnimation();
				return;
			}
			if (Location == target) {
				StopRestoreAnimation();
				return;
			}
			restoreStart = Location;
			restoreTarget = target;
			restoreTicks = Math.Max(1, RestoreDurationMs / restoreTimer.Interval);
			restoreCurrentTick = 0;
			isRestoring = true;
			restoreTimer.Start();
		}

		private void StopRestoreAnimation() {
			if (restoreTimer.Enabled)
				restoreTimer.Stop();
			isRestoring = false;
		}

		private void RestoreTimer_Tick(object sender, EventArgs e) {
			if (!Visible) {
				StopRestoreAnimation();
				return;
			}
			restoreCurrentTick++;
			var t = Math.Min(1d, restoreCurrentTick / (double)restoreTicks);
			var x = (int)Math.Round(restoreStart.X + (restoreTarget.X - restoreStart.X) * t);
			var y = (int)Math.Round(restoreStart.Y + (restoreTarget.Y - restoreStart.Y) * t);
			Location = new Point(x, y);
			if (t >= 1d)
				StopRestoreAnimation();
		}

		private static TabView FindDockableTabAtPoint(Point screenPoint) {
			if (!IsPointOverApplication(screenPoint))
				return null;
			foreach (Form form in Application.OpenForms) {
				if (!form.Visible || form.IsDisposed)
					continue;
				var found = FindDockableTabInControl(form, screenPoint);
				if (found != null)
					return found;
			}
			return null;
		}

		private static bool IsPointOverApplication(Point screenPoint) {
			var handle = WindowFromPoint(screenPoint);
			if (handle == IntPtr.Zero)
				return false;
			var control = Control.FromHandle(handle);
			return control != null;
		}

		[DllImport("user32.dll")]
		private static extern IntPtr WindowFromPoint(Point point);

		private static TabView FindDockableTabInControl(Control control, Point screenPoint) {
			if (control is TabView dockableTab && dockableTab.GetHeaderInsertIndex(screenPoint) >= 0)
				return dockableTab;
			foreach (Control child in control.Controls) {
				var found = FindDockableTabInControl(child, screenPoint);
				if (found != null)
					return found;
			}
			return null;
		}
	}

	public class TabPageView : System.Windows.Forms.TabPage {

		public TabPageView() {
		}

	}

	public class FormView : Form {

		private PanelView lastHoverPanel;
		private Point lastCursorPosition = Point.Empty;

		private static double DragOpacity = 0.75d;

		public static bool EnableAnimations = true;
		private readonly System.Windows.Forms.Timer opacityTimer;
		public static double OpacityStep = 0.1d;
		private double normalOpacity = 1d;
		private int opacityFadeDurationMs = 80;
		private bool isDraggingOpacity;
		private double currentOpacityStep;
		private bool isResizing;

		public int OpacityFadeDurationMs {
			get => opacityFadeDurationMs;
			set {
				opacityFadeDurationMs = Math.Max(1, value);
				UpdateOpacityStep();
			}
		}

		public FormView() {
			MouseCaptureChanged += Dockable_MouseCaptureChanged;
			opacityTimer = new System.Windows.Forms.Timer { Interval = 20 };
			opacityTimer.Tick += OpacityTimer_Tick;
			Opacity = normalOpacity;
		}

		#region WinAPI for resizing detection
		protected override void OnResizeEnd(EventArgs e) {
			base.OnResizeEnd(e);
			isResizing = false;
			if (!Capture && Opacity != 1d)
				Opacity = normalOpacity;
		}

		protected override void WndProc(ref Message m) {
			const int WM_NCLBUTTONDOWN = 0x00A1;
			const int WM_NCLBUTTONUP = 0x00A2;
			const int WM_EXITSIZEMOVE = 0x0232;
			if (m.Msg == WM_NCLBUTTONDOWN) {
				var hitTest = (int)m.WParam;
				if (IsResizeHitTest(hitTest))
					isResizing = true;
			} else if (m.Msg == WM_NCLBUTTONUP || m.Msg == WM_EXITSIZEMOVE) {
				isResizing = false;
			}
			base.WndProc(ref m);
		}

		private static bool IsResizeHitTest(int hitTest) {
			const int
				HTLEFT = 10,
				HTRIGHT = 11,
				HTTOP = 12,
				HTTOPLEFT = 13,
				HTTOPRIGHT = 14,
				HTBOTTOM = 15,
				HTBOTTOMLEFT = 16,
				HTBOTTOMRIGHT = 17;
			switch (hitTest) {
			case HTLEFT:
			case HTRIGHT:
			case HTTOP:
			case HTTOPLEFT:
			case HTTOPRIGHT:
			case HTBOTTOM:
			case HTBOTTOMLEFT:
			case HTBOTTOMRIGHT:
				return true;
			default:
				return false;
			}
		}

		protected override void OnLocationChanged(EventArgs e) {
			base.OnLocationChanged(e);
			if (isResizing)
				return;
			if (!Capture) {
				if (Opacity == DragOpacity)
					Opacity = normalOpacity;
				return;
			}
			if (!isDraggingOpacity) {
				normalOpacity = Opacity;
				isDraggingOpacity = true;
				StartOpacityFade();
			}
			CheckDockPrelanding();
		}
		#endregion

		protected override void OnMouseMove(MouseEventArgs e) {
			base.OnMouseMove(e);
			if (!Capture || isResizing)
				return;
			var cursorPosition = Cursor.Position;
			if (cursorPosition == lastCursorPosition)
				return;
			lastCursorPosition = cursorPosition;
			CheckDockPrelanding();
		}

		private void Dockable_MouseCaptureChanged(object sender, EventArgs e) {
			if (Capture)
				return;
			opacityTimer.Stop();
			Opacity = normalOpacity;
			lastCursorPosition = Point.Empty;
			isDraggingOpacity = false;
			if (lastHoverPanel != null) {
				lastHoverPanel.OnDockEnd(this);
				lastHoverPanel = null;
			}
		}

		private void CheckDockPrelanding() {
			var panel = Helpers.Find(this, Cursor.Position);
			if (panel == null || panel == lastHoverPanel) {
				if (panel == null && lastHoverPanel != null) {
					lastHoverPanel.OnDockEnd(this);
					lastHoverPanel = null;
				}
				if (panel != null)
					panel.OnGuiding(this);
				return;
			}

			if (lastHoverPanel != null)
				lastHoverPanel.OnDockEnd(this);

			lastHoverPanel = panel;
			panel.OnDockBegin(this);
			panel.OnGuiding(this);
		}

		public virtual bool OnDock(DockDirection dir, DockPositions pos) {
			if (dir == DockDirection.None || pos == DockPositions.None)
				return false;
			return true;
		}

		#region Opacity Fade
		private void StartOpacityFade() {
			if (!EnableAnimations) {
				Opacity = DragOpacity;
				return;
			}
			UpdateOpacityStep();
			opacityTimer.Start();
		}

		private void UpdateOpacityStep() {
			var delta = Math.Max(0d, normalOpacity - DragOpacity);
			var totalTicks = Math.Max(1, opacityFadeDurationMs / opacityTimer.Interval);
			currentOpacityStep = delta > 0 ? delta / totalTicks : OpacityStep;
		}

		private void OpacityTimer_Tick(object sender, EventArgs e) {
			if (!Capture || !EnableAnimations) {
				opacityTimer.Stop();
				return;
			}
			if (Opacity <= DragOpacity) {
				Opacity = DragOpacity;
				opacityTimer.Stop();
				return;
			}
			Opacity = Math.Max(DragOpacity, Opacity - currentOpacityStep);
		}
		#endregion
	}

	public class Section : FormView {
		public TabView TabView {
			get;
		}

		public Section() {
			TabView = new TabView {
				Dock = DockStyle.Fill,
				Visible = true
			};
			Controls.Add(TabView);
		}
	}

	public partial class PanelView : Panel {

		#region WinAPI for Z-order and visibility checks
		private const uint GwHwndPrev = 3;
		[DllImport("user32.dll")]
		private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

		[DllImport("user32.dll")]
		private static extern bool IsWindowVisible(IntPtr hWnd);


		private const uint SwpNoMove = 0x0002;
		private const uint SwpNoSize = 0x0001;
		private const uint SwpNoActivate = 0x0010;
		[DllImport("user32.dll")]
		private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

		[DllImport("user32.dll")]
		private static extern bool GetWindowRect(IntPtr hWnd, out Rect rect);
		private static bool RectsOverlap(Rect a, Rect b) {
			return a.Left < b.Right
				&& a.Right > b.Left
				&& a.Top < b.Bottom
				&& a.Bottom > b.Top;
		}
		private static bool HasFormAbove(Form targetForm, Form excludeForm) {
			if (!GetWindowRect(targetForm.Handle, out var targetRect))
				return false;

			var handle = GetWindow(targetForm.Handle, GwHwndPrev);
			while (handle != IntPtr.Zero) {
				if (IsWindowVisible(handle) && GetWindowRect(handle, out var rect)) {
					if (handle != targetForm.Handle && handle != excludeForm.Handle
						&& RectsOverlap(targetRect, rect))
						return true;
				}
				handle = GetWindow(handle, GwHwndPrev);
			}
			return false;
		}

		#endregion

		private static Helpers.PortButtons dockButtons = new Helpers.PortButtons();
		private static (DockDirection Dir, DockPositions Pos) highlightedDock = (DockDirection.None, DockPositions.None);

		public PanelView() {
			Dock = DockStyle.Fill;
			Visible = true;
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
			UpdateStyles();
		}

		public virtual void OnDockBegin(FormView form) {

			var rootControl = Helpers.GetAncestor(this);
			var rootForm = rootControl as Form ?? rootControl?.FindForm();
			if (rootForm != null && form != null) {
				if (HasFormAbove(rootForm, form))
					SetWindowPos(rootForm.Handle, form.Handle, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate);
			}

			dockButtons.Parent = this;
			dockButtons.SetLayout();
			dockButtons.Visible = true;
#if DEBUG
			Console.WriteLine($"{form.Text} in  dock area {Parent.Text}");
#endif
		}
		public virtual void OnDockEnd(FormView form) {
			if (highlightedDock.Dir != DockDirection.None)
				OnDockDrop(form, highlightedDock.Dir, highlightedDock.Pos);
			highlightedDock = (DockDirection.None, DockPositions.None);
			dockButtons.Visible = false;
#if DEBUG
			Console.WriteLine($"{form.Text} out dock area {Parent.Text}");
#endif
		}
		public virtual void OnDockDrop(FormView form, DockDirection dir, DockPositions pos) {
#if DEBUG
			Console.WriteLine($"{form.Text} landed on {Parent.Text} {dir} of {pos}");
#endif
		}
		public virtual bool OnGuiding(FormView form) {
			var highlightedDock = dockButtons.Highlighted(Cursor.Position);
			if (highlightedDock == PanelView.highlightedDock)
				return highlightedDock.Dir != DockDirection.None;
			if (highlightedDock.Dir != DockDirection.None && PanelView.highlightedDock.Dir == DockDirection.None)
				OnGuideBegin(form, highlightedDock.Dir, highlightedDock.Pos);
			else if (highlightedDock.Dir == DockDirection.None && PanelView.highlightedDock.Dir != DockDirection.None)
				OnGuideEnd(form, PanelView.highlightedDock.Dir, PanelView.highlightedDock.Pos);
			PanelView.highlightedDock = highlightedDock;
			return true;
		}
		public virtual void OnGuideBegin(FormView form, DockDirection dir, DockPositions pos) {
#if DEBUG
			Console.WriteLine($"{form.Text} guide begin on {Parent.Text} {dir} of {pos}");
#endif
		}
		public virtual void OnGuideEnd(FormView form, DockDirection dir, DockPositions pos) {
			if (!form.OnDock(dir, pos))
				return;
#if DEBUG
			Console.WriteLine($"{form.Text} guide end   on {Parent.Text} {dir} of {pos}");
#endif
		}
	}

	internal partial class Helpers {
		private class Guide : Panel {
			private static Color highlightBackColor = Color.FromArgb(128, 80, 160, 255);
			private Rectangle lastBounds;
			private bool hasBounds;
			private bool isHighlighted;
			private readonly System.Windows.Forms.Timer fadeTimer;
			private int currentAlpha = highlightBackColor.A;
			private const int FadeIntervalMs = 20;
			private const int FadeDurationMs = 120;
			private readonly int fadeStep = Math.Max(1, highlightBackColor.A * FadeIntervalMs / FadeDurationMs);

			public Guide() {
				SetStyle(
					ControlStyles.SupportsTransparentBackColor |
					ControlStyles.AllPaintingInWmPaint |
					ControlStyles.OptimizedDoubleBuffer |
					ControlStyles.UserPaint, true);
				fadeTimer = new System.Windows.Forms.Timer { Interval = FadeIntervalMs };
				fadeTimer.Tick += FadeTimer_Tick;
				BackColor = Color.FromArgb(currentAlpha, highlightBackColor);
				UpdateStyles();
			}

			public void Highlight(DockDirection dir, DockPositions pos) {
				if (base.Parent == null)
					return;
				if (dir == DockDirection.None || pos == DockPositions.None) {
					StartFadeOut();
					return;
				}
				fadeTimer.Stop();
				currentAlpha = highlightBackColor.A;
				BackColor = Color.FromArgb(currentAlpha, highlightBackColor);
				Visible = true;
				var bounds = base.Parent.ClientRectangle;
				if (dir == DockDirection.Center) {
					SetBoundsIfChanged(bounds);
					return;
				}
				int div = pos == DockPositions.Centers ? 2 : 3;
				var width = bounds.Width / div;
				var height = bounds.Height / div;
				switch (dir) {
				case DockDirection.Up:
					bounds = new Rectangle(bounds.Left, bounds.Top, bounds.Width, height);
					break;
				case DockDirection.Down:
					bounds = new Rectangle(bounds.Left, bounds.Bottom - height, bounds.Width, height);
					break;
				case DockDirection.Left:
					bounds = new Rectangle(bounds.Left, bounds.Top, width, bounds.Height);
					break;
				case DockDirection.Right:
					bounds = new Rectangle(bounds.Right - width, bounds.Top, width, bounds.Height);
					break;
				}
				isHighlighted = true;
				BackColor = highlightBackColor;
				SetBoundsIfChanged(bounds);
			}

			private void SetBoundsIfChanged(Rectangle bounds) {
				if (hasBounds && bounds == lastBounds)
					return;
				lastBounds = bounds;
				hasBounds = true;
				var parent = base.Parent;
				parent?.SuspendLayout();
				Bounds = bounds;
				parent?.ResumeLayout();
			}

			private void StartFadeOut() {
				if (!base.Visible || fadeTimer.Enabled)
					return;
				if (!FormView.EnableAnimations) {
					base.Visible = false;
					currentAlpha = 0;
					return;
				}
				fadeTimer.Start();
			}

			private void FadeTimer_Tick(object sender, EventArgs e) {
				currentAlpha = Math.Max(0, currentAlpha - fadeStep);
				BackColor = Color.FromArgb(currentAlpha, highlightBackColor);
				if (currentAlpha == 0) {
					fadeTimer.Stop();
					isHighlighted = false;
					base.Visible = false;
				}
			}

			public new bool Visible {
				set {
					if (value) {
						BringToFront();
						//SendToBack();
					} else if (isHighlighted) {
						StartFadeOut();
						return;
					} else {
						fadeTimer.Stop();
						currentAlpha = 0;
					}
					base.Visible = value;
				}
			}
			public new PanelView Parent {
				set => base.Parent = value;
			}

		}

		public class PortButton : Button {
			public static int buttonSize = 35;
			private static Color normalBackColor = Color.FromArgb(160, 64, 64, 64);
			private static Color highlightBackColor = Color.FromArgb(160, 80, 160, 255);

			public PortButton() {
				SetStyle(ControlStyles.SupportsTransparentBackColor, true);
				Size = new Size(buttonSize, buttonSize);
				BackColor = normalBackColor;
				FlatStyle = FlatStyle.Flat;
				TabStop = false;
			}

			public bool Highlighted(Point screenPoint) {
				bool highlighted = RectangleToScreen(ClientRectangle).Contains(screenPoint);
				BackColor = highlighted ? highlightBackColor : normalBackColor;
				return highlighted;
			}

			public new bool Visible {
				get => base.Visible;
				set {
					base.Visible = value;
					if (value)
						BringToFront();
				}
			}
			public new PanelView Parent {
				get => base.Parent as PanelView;
				set => base.Parent = value;
			}
		}

		public class PortButtons {
			private Guide dockableGuide = new Guide();
			private PortsEdge btnsEdge = new PortsEdge();
			private PortsCenter btnsCenter = new PortsCenter();

			public (DockDirection Dir, DockPositions Pos) Highlighted(Point screenPoint) {
				DockDirection Dir;
				Dir = btnsCenter.Highlighted(screenPoint);
				if (Dir != DockDirection.None) {
					dockableGuide.Highlight(Dir, DockPositions.Centers);
					return (Dir, DockPositions.Centers);
				}
				Dir = btnsEdge.Highlighted(screenPoint);
				if (Dir != DockDirection.None) {
					dockableGuide.Highlight(Dir, DockPositions.Edges);
					return (Dir, DockPositions.Edges);
				}
				dockableGuide.Visible = false;
				return (DockDirection.None, DockPositions.None);
			}
			public void SetLayout() {
				btnsEdge.SetLayout();
				btnsCenter.SetLayout();
			}

			public bool Visible {
				set {
					dockableGuide.Visible = btnsEdge.Visible = btnsCenter.Visible = value;
				}
			}
			public PanelView Parent {
				set => dockableGuide.Parent = btnsEdge.Parent = btnsCenter.Parent = value;
			}
		}

		internal class PortsEdge {
			private static int spacing = 8;

			protected PortButton
				btnUp = new PortButton(),
				btnDown = new PortButton(),
				btnLeft = new PortButton(),
				btnRight = new PortButton();

			public DockDirection Highlighted(Point screenPoint) {
				if (btnUp.Highlighted(screenPoint))
					return DockDirection.Up;
				if (btnDown.Highlighted(screenPoint))
					return DockDirection.Down;
				if (btnLeft.Highlighted(screenPoint))
					return DockDirection.Left;
				if (btnRight.Highlighted(screenPoint))
					return DockDirection.Right;
				return DockDirection.None;
			}
			public void SetLayout() {
				var szClient = btnUp.Parent.ClientSize;
				var maxX = szClient.Width - PortButton.buttonSize;
				var maxY = szClient.Height - PortButton.buttonSize;
				var centerX = (szClient.Width - PortButton.buttonSize) / 2;
				var centerY = (szClient.Height - PortButton.buttonSize) / 2;
				btnUp.Location = new Point(centerX, spacing);
				btnDown.Location = new Point(centerX, maxY - spacing);
				btnLeft.Location = new Point(spacing, centerY);
				btnRight.Location = new Point(maxX - spacing, centerY);
			}

			public bool Visible {
				set {
					btnUp.Visible = btnDown.Visible = btnLeft.Visible = btnRight.Visible = value;
				}
			}
			public PanelView Parent {
				set => btnUp.Parent = btnDown.Parent = btnLeft.Parent = btnRight.Parent = value;
			}
		}

		private class PortsCenter : PortsEdge {
			private static int spacing = 12;

			public PortButton center = new PortButton();

			public new DockDirection Highlighted(Point screenPoint) {
				DockDirection dir = base.Highlighted(screenPoint);
				if (dir != DockDirection.None)
					return dir;
				if (center.Highlighted(screenPoint))
					return DockDirection.Center;
				return DockDirection.None;
			}
			public new void SetLayout() {
				var szClient = center.Parent.ClientSize;
				var centerX = (szClient.Width - PortButton.buttonSize) / 2;
				var centerY = (szClient.Height - PortButton.buttonSize) / 2;
				center.Location = new Point(centerX, centerY);
				btnUp.Location = new Point(centerX, centerY - PortButton.buttonSize - spacing);
				btnDown.Location = new Point(centerX, centerY + PortButton.buttonSize + spacing);
				btnLeft.Location = new Point(centerX - PortButton.buttonSize - spacing, centerY);
				btnRight.Location = new Point(centerX + PortButton.buttonSize + spacing, centerY);
			}

			public new bool Visible {
				set {
					center.Visible = base.Visible = value;
				}
			}
			public new PanelView Parent {
				set => base.Parent = center.Parent = value;
			}
		}
	}

}
