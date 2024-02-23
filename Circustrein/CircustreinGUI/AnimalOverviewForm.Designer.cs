namespace CircustreinGUI
{
    partial class AnimalOverviewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnimalOverviewForm));
            toolStrip1 = new ToolStrip();
            btnCreateAnimal = new ToolStripButton();
            btnGenerateCarriageDistribution = new ToolStripButton();
            listBoxAnimals = new ListBox();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnCreateAnimal, btnGenerateCarriageDistribution });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(373, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnCreateAnimal
            // 
            btnCreateAnimal.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateAnimal.Image = (Image)resources.GetObject("btnCreateAnimal.Image");
            btnCreateAnimal.ImageTransparentColor = Color.Magenta;
            btnCreateAnimal.Name = "btnCreateAnimal";
            btnCreateAnimal.Size = new Size(121, 24);
            btnCreateAnimal.Text = "Add new animal";
            btnCreateAnimal.Click += AddAnimal;
            // 
            // btnGenerateCarriageDistribution
            // 
            btnGenerateCarriageDistribution.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnGenerateCarriageDistribution.Image = (Image)resources.GetObject("btnGenerateCarriageDistribution.Image");
            btnGenerateCarriageDistribution.ImageTransparentColor = Color.Magenta;
            btnGenerateCarriageDistribution.Name = "btnGenerateCarriageDistribution";
            btnGenerateCarriageDistribution.Size = new Size(211, 24);
            btnGenerateCarriageDistribution.Text = "Generate carriage distribution";
            btnGenerateCarriageDistribution.Click += DistributeAnimals;
            // 
            // listBoxAnimals
            // 
            listBoxAnimals.FormattingEnabled = true;
            listBoxAnimals.Location = new Point(12, 30);
            listBoxAnimals.Name = "listBoxAnimals";
            listBoxAnimals.Size = new Size(349, 404);
            listBoxAnimals.TabIndex = 1;
            // 
            // AnimalOverviewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 450);
            Controls.Add(listBoxAnimals);
            Controls.Add(toolStrip1);
            Name = "AnimalOverviewForm";
            Text = "Animal overview";
            Load += AnimalOverviewForm_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnCreateAnimal;
        private ToolStripButton btnGenerateCarriageDistribution;
        private ListBox listBoxAnimals;
    }
}