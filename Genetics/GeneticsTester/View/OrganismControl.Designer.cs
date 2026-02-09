
namespace GeneticsTester.View {
    partial class OrganismControl {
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
            this.FlowPanelPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // LblName
            // 
            this.LblName.AutoSize = true;
            this.LblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.LblName.Location = new System.Drawing.Point(13, 10);
            this.LblName.Name = "LblName";
            this.LblName.Size = new System.Drawing.Size(51, 20);
            this.LblName.TabIndex = 0;
            this.LblName.Text = "label1";
            // 
            // FlowPanelPanel
            // 
            this.FlowPanelPanel.Location = new System.Drawing.Point(27, 33);
            this.FlowPanelPanel.Name = "FlowPanelPanel";
            this.FlowPanelPanel.Size = new System.Drawing.Size(237, 131);
            this.FlowPanelPanel.TabIndex = 1;
            // 
            // OrganismControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.Controls.Add(this.FlowPanelPanel);
            this.Controls.Add(this.LblName);
            this.Name = "OrganismControl";
            this.Size = new System.Drawing.Size(267, 167);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblName;
        private System.Windows.Forms.FlowLayoutPanel FlowPanelPanel;
    }
}
