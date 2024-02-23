namespace CircustreinGUI
{
    partial class CarriageDistributionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flowLayoutPanelCarriages = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowLayoutPanelCarriages
            // 
            flowLayoutPanelCarriages.Location = new Point(12, 12);
            flowLayoutPanelCarriages.Name = "flowLayoutPanelCarriages";
            flowLayoutPanelCarriages.Size = new Size(776, 426);
            flowLayoutPanelCarriages.TabIndex = 0;
            // 
            // CarriageDistributionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowLayoutPanelCarriages);
            Name = "CarriageDistributionForm";
            Text = "Carriage Distribution";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelCarriages;
    }
}