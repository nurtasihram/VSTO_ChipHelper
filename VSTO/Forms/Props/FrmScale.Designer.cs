namespace ChipHelper {
	partial class FrmScale {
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
			System.Windows.Forms.Label label3;
			System.Windows.Forms.Label label4;
			System.Windows.Forms.Label label5;
			System.Windows.Forms.Label label6;
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.tbDots = new System.Windows.Forms.TextBox();
			this.tbInch = new System.Windows.Forms.TextBox();
			this.tbDPI = new System.Windows.Forms.TextBox();
			this.tbMM = new System.Windows.Forms.TextBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			label3 = new System.Windows.Forms.Label();
			label4 = new System.Windows.Forms.Label();
			label5 = new System.Windows.Forms.Label();
			label6 = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new System.Drawing.Point(365, 41);
			label3.Name = "label3";
			label3.Size = new System.Drawing.Size(115, 33);
			label3.TabIndex = 5;
			label3.Text = "dots per";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new System.Drawing.Point(592, 41);
			label4.Name = "label4";
			label4.Size = new System.Drawing.Size(66, 33);
			label4.TabIndex = 5;
			label4.Text = "inch";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new System.Drawing.Point(166, 41);
			label5.Name = "label5";
			label5.Size = new System.Drawing.Size(87, 33);
			label5.TabIndex = 5;
			label5.Text = "DPI = ";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new System.Drawing.Point(592, 87);
			label6.Name = "label6";
			label6.Size = new System.Drawing.Size(61, 33);
			label6.TabIndex = 5;
			label6.Text = "mm";
			// 
			// radioButton1
			// 
			this.radioButton1.AutoSize = true;
			this.radioButton1.Location = new System.Drawing.Point(60, 39);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(86, 37);
			this.radioButton1.TabIndex = 2;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "mm";
			this.radioButton1.UseVisualStyleBackColor = true;
			// 
			// radioButton2
			// 
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new System.Drawing.Point(152, 39);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(79, 37);
			this.radioButton2.TabIndex = 3;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "mil";
			this.radioButton2.UseVisualStyleBackColor = true;
			// 
			// openFileDialog1
			// 
			this.openFileDialog1.FileName = "openFileDialog1";
			// 
			// tbDots
			// 
			this.tbDots.ImeMode = System.Windows.Forms.ImeMode.Off;
			this.tbDots.Location = new System.Drawing.Point(259, 38);
			this.tbDots.MaxLength = 256;
			this.tbDots.Name = "tbDots";
			this.tbDots.Size = new System.Drawing.Size(100, 40);
			this.tbDots.TabIndex = 4;
			// 
			// tbInch
			// 
			this.tbInch.ImeMode = System.Windows.Forms.ImeMode.Off;
			this.tbInch.Location = new System.Drawing.Point(486, 38);
			this.tbInch.MaxLength = 256;
			this.tbInch.Name = "tbInch";
			this.tbInch.Size = new System.Drawing.Size(100, 40);
			this.tbInch.TabIndex = 4;
			this.tbInch.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
			// 
			// tbDPI
			// 
			this.tbDPI.ImeMode = System.Windows.Forms.ImeMode.Off;
			this.tbDPI.Location = new System.Drawing.Point(60, 38);
			this.tbDPI.MaxLength = 256;
			this.tbDPI.Name = "tbDPI";
			this.tbDPI.Size = new System.Drawing.Size(100, 40);
			this.tbDPI.TabIndex = 4;
			this.tbDPI.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
			// 
			// tbMM
			// 
			this.tbMM.ImeMode = System.Windows.Forms.ImeMode.Off;
			this.tbMM.Location = new System.Drawing.Point(486, 84);
			this.tbMM.MaxLength = 256;
			this.tbMM.Name = "tbMM";
			this.tbMM.Size = new System.Drawing.Size(100, 40);
			this.tbMM.TabIndex = 4;
			this.tbMM.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.tbMM);
			this.groupBox1.Controls.Add(label5);
			this.groupBox1.Controls.Add(this.tbDots);
			this.groupBox1.Controls.Add(label6);
			this.groupBox1.Controls.Add(this.tbInch);
			this.groupBox1.Controls.Add(label4);
			this.groupBox1.Controls.Add(this.tbDPI);
			this.groupBox1.Controls.Add(label3);
			this.groupBox1.Location = new System.Drawing.Point(296, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(719, 148);
			this.groupBox1.TabIndex = 6;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "&Scale:";
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.radioButton4);
			this.groupBox2.Controls.Add(this.radioButton3);
			this.groupBox2.Controls.Add(this.radioButton2);
			this.groupBox2.Controls.Add(this.radioButton1);
			this.groupBox2.Location = new System.Drawing.Point(12, 12);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(278, 148);
			this.groupBox2.TabIndex = 7;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "&Unit:";
			// 
			// radioButton4
			// 
			this.radioButton4.AutoSize = true;
			this.radioButton4.Location = new System.Drawing.Point(152, 85);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(91, 37);
			this.radioButton4.TabIndex = 3;
			this.radioButton4.TabStop = true;
			this.radioButton4.Text = "inch";
			this.radioButton4.UseVisualStyleBackColor = true;
			// 
			// radioButton3
			// 
			this.radioButton3.AutoSize = true;
			this.radioButton3.Location = new System.Drawing.Point(60, 85);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(75, 37);
			this.radioButton3.TabIndex = 2;
			this.radioButton3.TabStop = true;
			this.radioButton3.Text = "cm";
			this.radioButton3.UseVisualStyleBackColor = true;
			// 
			// FrmScale
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 33F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1028, 238);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Font = new System.Drawing.Font("Cambria", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
			this.MaximizeBox = false;
			this.Name = "FrmScale";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.Text = "Set Unit";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.ChipViewUnit_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.RadioButton radioButton1;
		private System.Windows.Forms.RadioButton radioButton2;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private System.Windows.Forms.TextBox tbDots;
		private System.Windows.Forms.TextBox tbInch;
		private System.Windows.Forms.TextBox tbDPI;
		private System.Windows.Forms.TextBox tbMM;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.RadioButton radioButton4;
		private System.Windows.Forms.RadioButton radioButton3;
	}
}