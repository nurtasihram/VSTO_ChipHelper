namespace ChipHelper {
	internal static class Program {
		[STAThread]
		static void Main() {
			ApplicationConfiguration.Initialize();
			var a0 = new ChipViewer();
			//var a1 = new ChipViewer();
			a0.Text = "Chip Helper";
			//a1.Text = "Chip Helper";
			a0.Visible = true;
			//a1.Visible = true;
			Application.Run(a0);
		}
	}
}	