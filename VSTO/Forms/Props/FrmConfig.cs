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
	public partial class FrmConfig : Form {

		private readonly string
			cfgPins = "CHIP_PINS",
			cfgLocX = "CHIP_XLOC",
			cfgLocY = "CHIP_YLOC";

		public enum ConfigType {
			ByBook,
			BySheet,
		}
		public enum PackType {
			QF,
			GA,
			SO,
			X
		}

		private enum CfgTypes {
			Formula = 0,
			Number = 1,
			Text = 2,
			Logic = 4,
			Range = 8,
			Error = 16,
			Array = 64,
		}
		#region Localization Attributes and Model
		private static readonly string ResourcesBaseName =
#if VSTO40
			 "ChipHelper.ChipViewProps";
#else
			 "ChipHelper.VSTO.ChipViewProps";
#endif
		private sealed class LocalizedCategoryAttribute : CategoryAttribute {
			private static readonly ResourceManager ResourceManager =
				new ResourceManager(ResourcesBaseName, typeof(FrmConfig).Assembly);

			public LocalizedCategoryAttribute(string resourceKey) : base(resourceKey) { }

			protected override string GetLocalizedString(string value) {
				var text = ResourceManager.GetString(value, CultureInfo.CurrentUICulture);
				return string.IsNullOrEmpty(text) ? base.GetLocalizedString(value) : text;
			}
		}

		private sealed class LocalizedDisplayNameAttribute : DisplayNameAttribute {
			private static readonly ResourceManager ResourceManager =
				new ResourceManager(ResourcesBaseName, typeof(FrmConfig).Assembly);

			private readonly string resourceKey;

			public LocalizedDisplayNameAttribute(string resourceKey) {
				this.resourceKey = resourceKey;
			}

			public override string DisplayName {
				get {
					var text = ResourceManager.GetString(resourceKey, CultureInfo.CurrentUICulture);
					return string.IsNullOrEmpty(text) ? base.DisplayName : text;
				}
			}
		}
		private sealed class LocalizedDescriptionAttribute : DescriptionAttribute {
			private static readonly ResourceManager ResourceManager =
				new ResourceManager(ResourcesBaseName, typeof(FrmConfig).Assembly);

			private readonly string resourceKey;

			public LocalizedDescriptionAttribute(string resourceKey) : base(resourceKey) {
				this.resourceKey = resourceKey;
			}

			public override string Description {
				get {
					var value = ResourceManager.GetString(resourceKey, CultureInfo.CurrentUICulture);
					return string.IsNullOrEmpty(value) ? base.Description : value;
				}
			}
		}
#endregion

		private sealed class PinsConverter : Int32Converter {
			private static readonly int[] PinsOptions = { 4, 6, 8, 10, 12, 16, 20, 24, 28, 32, 40, 48 };

			public override bool GetStandardValuesSupported(ITypeDescriptorContext context) {
				return true;
			}

			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) {
				return true;
			}

			public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) {
				return new StandardValuesCollection(PinsOptions);
			}
		}

		private sealed class RangeAddressEditor : UITypeEditor {
			public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) {
				return UITypeEditorEditStyle.Modal;
			}

			public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value) {
				return value;
			}
		}

		private sealed class ChipConfigProps {
			[LocalizedCategory("Prop_Category_Basic")]
			[LocalizedDisplayName("Prop_DisplayName_Pins")]
			[LocalizedDescription("Prop_Description_Pins")]
			[TypeConverter(typeof(PinsConverter))]
			public int Pins {
				get; set;
			}

			[LocalizedCategory("Prop_Category_Basic")]
			[LocalizedDisplayName("Prop_DisplayName_PadX")]
			[LocalizedDescription("Prop_Description_PadX")]
			public double PadX {
				get; set;
			}

			[LocalizedCategory("Prop_Category_Basic")]
			[LocalizedDisplayName("Prop_DisplayName_PadY")]
			[LocalizedDescription("Prop_Description_PadY")]
			public double PadY {
				get; set;
			}

			[LocalizedCategory("Prop_Category_Basic")]
			[LocalizedDisplayName("Prop_DisplayName_ChipX")]
			[LocalizedDescription("Prop_Description_ChipX")]
			public double ChipX {
				get; set;
			}
			[LocalizedCategory("Prop_Category_Basic")]
			[LocalizedDisplayName("Prop_DisplayName_ChipY")]
			[LocalizedDescription("Prop_Description_ChipY")]
			public double ChipY {
				get; set;
			}

			[LocalizedCategory("Prop_Category_Cells")]
			[LocalizedDisplayName("Prop_DisplayName_LocX")]
			[LocalizedDescription("Prop_Description_LocX")]
			[Editor(typeof(RangeAddressEditor), typeof(UITypeEditor))]
			public string LocX {
				get; set;
			}
			[LocalizedCategory("Prop_Category_Cells")]
			[LocalizedDisplayName("Prop_DisplayName_LocY")]
			[LocalizedDescription("Prop_Description_LocY")]
			[Editor(typeof(RangeAddressEditor), typeof(UITypeEditor))]
			public string LocY {
				get; set;
			}
		}

		private void LoadProps() {
			var model = new ChipConfigProps {
				Pins = 0,
				LocX = string.Empty,
				LocY = string.Empty,
				ChipX = 0,
				ChipY = 0
			};
			propsView.SelectedObject = model;
		}

		private void cbxBook_SelectedIndexChanged(object sender, EventArgs e) {

		}
		private void cbxBook_DropDown(object sender, EventArgs e) {
		}

		private void ChipViewConfig_Load(object sender, EventArgs e) {
			SafeSizeAdj();
			LoadProps();
		}
		private void btnRefresh_Click(object sender, EventArgs e) {

		}

		private ChipViewer parent;
		public FrmConfig(ChipViewer parent) {
			InitializeComponent();
			this.parent = parent;
		}

		private void SafeSizeAdj() {
			splitMain.Panel2MinSize = btnRefresh.Height = cbxBook.Height;
		}

	}
}
