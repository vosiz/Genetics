
namespace GeneticsTester.View.Ui {
    partial class PropertyRow {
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.LblName = new System.Windows.Forms.Label();
            this.LblValue = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LblName
            // 
            this.LblName.AutoSize = true;
            this.LblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.LblName.Location = new System.Drawing.Point(3, 9);
            this.LblName.Name = "LblName";
            this.LblName.Size = new System.Drawing.Size(41, 13);
            this.LblName.TabIndex = 0;
            this.LblName.Text = "label1";
            // 
            // LblValue
            // 
            this.LblValue.AutoSize = true;
            this.LblValue.Location = new System.Drawing.Point(102, 9);
            this.LblValue.Name = "LblValue";
            this.LblValue.Size = new System.Drawing.Size(35, 13);
            this.LblValue.TabIndex = 1;
            this.LblValue.Text = "label2";
            // 
            // PropertyRow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.LblValue);
            this.Controls.Add(this.LblName);
            this.Name = "PropertyRow";
            this.Size = new System.Drawing.Size(204, 32);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblName;
        private System.Windows.Forms.Label LblValue;
    }
}
