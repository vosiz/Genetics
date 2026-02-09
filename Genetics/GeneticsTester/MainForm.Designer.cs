
namespace GeneticsTester {
    partial class MainForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.CboxReproMethod = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.FlowLayoutInput = new System.Windows.Forms.FlowLayoutPanel();
            this.TboxInfo = new System.Windows.Forms.TextBox();
            this.FlowLayoutOutput = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.BtnClear = new System.Windows.Forms.Button();
            this.BtnGen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // CboxReproMethod
            // 
            this.CboxReproMethod.FormattingEnabled = true;
            this.CboxReproMethod.Location = new System.Drawing.Point(27, 58);
            this.CboxReproMethod.Name = "CboxReproMethod";
            this.CboxReproMethod.Size = new System.Drawing.Size(121, 21);
            this.CboxReproMethod.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(13, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Reproduction config";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Method";
            // 
            // FlowLayoutInput
            // 
            this.FlowLayoutInput.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.FlowLayoutInput.Location = new System.Drawing.Point(17, 223);
            this.FlowLayoutInput.Name = "FlowLayoutInput";
            this.FlowLayoutInput.Size = new System.Drawing.Size(572, 352);
            this.FlowLayoutInput.TabIndex = 0;
            // 
            // TboxInfo
            // 
            this.TboxInfo.Location = new System.Drawing.Point(706, 24);
            this.TboxInfo.Multiline = true;
            this.TboxInfo.Name = "TboxInfo";
            this.TboxInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TboxInfo.Size = new System.Drawing.Size(266, 113);
            this.TboxInfo.TabIndex = 3;
            // 
            // FlowLayoutOutput
            // 
            this.FlowLayoutOutput.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.FlowLayoutOutput.Location = new System.Drawing.Point(706, 223);
            this.FlowLayoutOutput.Name = "FlowLayoutOutput";
            this.FlowLayoutOutput.Size = new System.Drawing.Size(280, 177);
            this.FlowLayoutOutput.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBox1.Image = global::GeneticsTester.Properties.Resources.right_arrow;
            this.pictureBox1.Location = new System.Drawing.Point(625, 292);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(41, 44);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label3.Location = new System.Drawing.Point(8, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 24);
            this.label3.TabIndex = 5;
            this.label3.Text = "Input(s)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label4.Location = new System.Drawing.Point(702, 185);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 24);
            this.label4.TabIndex = 6;
            this.label4.Text = "Offspring";
            // 
            // BtnClear
            // 
            this.BtnClear.Location = new System.Drawing.Point(706, 143);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new System.Drawing.Size(75, 23);
            this.BtnClear.TabIndex = 0;
            this.BtnClear.Text = "Clean log";
            this.BtnClear.UseVisualStyleBackColor = true;
            this.BtnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // BtnGen
            // 
            this.BtnGen.Location = new System.Drawing.Point(17, 143);
            this.BtnGen.Name = "BtnGen";
            this.BtnGen.Size = new System.Drawing.Size(131, 23);
            this.BtnGen.TabIndex = 7;
            this.BtnGen.Text = "Generate offspring";
            this.BtnGen.UseVisualStyleBackColor = true;
            this.BtnGen.Click += new System.EventHandler(this.BtnGen_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 594);
            this.Controls.Add(this.FlowLayoutOutput);
            this.Controls.Add(this.FlowLayoutInput);
            this.Controls.Add(this.BtnGen);
            this.Controls.Add(this.BtnClear);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.TboxInfo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CboxReproMethod);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Tester";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CboxReproMethod;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TboxInfo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.Button BtnGen;
        private System.Windows.Forms.FlowLayoutPanel FlowLayoutInput;
        private System.Windows.Forms.FlowLayoutPanel FlowLayoutOutput;
    }
}

