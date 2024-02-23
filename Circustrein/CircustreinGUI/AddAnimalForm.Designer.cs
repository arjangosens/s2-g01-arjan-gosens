namespace CircustreinGUI
{
    partial class AddAnimalForm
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
            textBoxName = new TextBox();
            labelTextBoxName = new Label();
            groupBoxSize = new GroupBox();
            rbSizeLarge = new RadioButton();
            rbSizeMedium = new RadioButton();
            rbSizeSmall = new RadioButton();
            groupBoxDiet = new GroupBox();
            rbDietCarnivore = new RadioButton();
            rbDietHerbivore = new RadioButton();
            buttonSubmit = new Button();
            buttonCancel = new Button();
            groupBoxSize.SuspendLayout();
            groupBoxDiet.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(12, 38);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(265, 27);
            textBoxName.TabIndex = 0;
            textBoxName.TextChanged += Name_TextChanged;
            // 
            // labelTextBoxName
            // 
            labelTextBoxName.AutoSize = true;
            labelTextBoxName.Location = new Point(12, 15);
            labelTextBoxName.Name = "labelTextBoxName";
            labelTextBoxName.Size = new Size(49, 20);
            labelTextBoxName.TabIndex = 1;
            labelTextBoxName.Text = "Name";
            // 
            // groupBoxSize
            // 
            groupBoxSize.Controls.Add(rbSizeLarge);
            groupBoxSize.Controls.Add(rbSizeMedium);
            groupBoxSize.Controls.Add(rbSizeSmall);
            groupBoxSize.Location = new Point(12, 71);
            groupBoxSize.Name = "groupBoxSize";
            groupBoxSize.Size = new Size(265, 113);
            groupBoxSize.TabIndex = 2;
            groupBoxSize.TabStop = false;
            groupBoxSize.Text = "Size";
            // 
            // rbSizeLarge
            // 
            rbSizeLarge.AutoSize = true;
            rbSizeLarge.Location = new Point(3, 83);
            rbSizeLarge.Name = "rbSizeLarge";
            rbSizeLarge.Size = new Size(67, 24);
            rbSizeLarge.TabIndex = 2;
            rbSizeLarge.TabStop = true;
            rbSizeLarge.Text = "Large";
            rbSizeLarge.UseVisualStyleBackColor = true;
            rbSizeLarge.CheckedChanged += RBSize_CheckedChanged;
            // 
            // rbSizeMedium
            // 
            rbSizeMedium.AutoSize = true;
            rbSizeMedium.Location = new Point(3, 53);
            rbSizeMedium.Name = "rbSizeMedium";
            rbSizeMedium.Size = new Size(85, 24);
            rbSizeMedium.TabIndex = 1;
            rbSizeMedium.TabStop = true;
            rbSizeMedium.Text = "Medium";
            rbSizeMedium.UseVisualStyleBackColor = true;
            rbSizeMedium.CheckedChanged += RBSize_CheckedChanged;
            // 
            // rbSizeSmall
            // 
            rbSizeSmall.AutoSize = true;
            rbSizeSmall.Checked = true;
            rbSizeSmall.Location = new Point(3, 23);
            rbSizeSmall.Name = "rbSizeSmall";
            rbSizeSmall.Size = new Size(67, 24);
            rbSizeSmall.TabIndex = 0;
            rbSizeSmall.TabStop = true;
            rbSizeSmall.Text = "Small";
            rbSizeSmall.UseVisualStyleBackColor = true;
            rbSizeSmall.CheckedChanged += RBSize_CheckedChanged;
            // 
            // groupBoxDiet
            // 
            groupBoxDiet.Controls.Add(rbDietCarnivore);
            groupBoxDiet.Controls.Add(rbDietHerbivore);
            groupBoxDiet.Location = new Point(12, 190);
            groupBoxDiet.Name = "groupBoxDiet";
            groupBoxDiet.Size = new Size(265, 88);
            groupBoxDiet.TabIndex = 3;
            groupBoxDiet.TabStop = false;
            groupBoxDiet.Text = "Diet";
            // 
            // rbDietCarnivore
            // 
            rbDietCarnivore.AutoSize = true;
            rbDietCarnivore.Location = new Point(3, 53);
            rbDietCarnivore.Name = "rbDietCarnivore";
            rbDietCarnivore.Size = new Size(93, 24);
            rbDietCarnivore.TabIndex = 1;
            rbDietCarnivore.TabStop = true;
            rbDietCarnivore.Text = "Carnivore";
            rbDietCarnivore.UseVisualStyleBackColor = true;
            rbDietCarnivore.CheckedChanged += RBDiet_CheckedChanged;
            // 
            // rbDietHerbivore
            // 
            rbDietHerbivore.AutoSize = true;
            rbDietHerbivore.Checked = true;
            rbDietHerbivore.Location = new Point(3, 23);
            rbDietHerbivore.Name = "rbDietHerbivore";
            rbDietHerbivore.Size = new Size(96, 24);
            rbDietHerbivore.TabIndex = 0;
            rbDietHerbivore.TabStop = true;
            rbDietHerbivore.Text = "Herbivore";
            rbDietHerbivore.UseVisualStyleBackColor = true;
            rbDietHerbivore.CheckedChanged += RBDiet_CheckedChanged;
            // 
            // buttonSubmit
            // 
            buttonSubmit.Enabled = false;
            buttonSubmit.Location = new Point(12, 309);
            buttonSubmit.Name = "buttonSubmit";
            buttonSubmit.Size = new Size(130, 29);
            buttonSubmit.TabIndex = 4;
            buttonSubmit.Text = "Submit";
            buttonSubmit.UseVisualStyleBackColor = true;
            buttonSubmit.Click += Submit_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(148, 309);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(130, 29);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += Cancel_Click;
            // 
            // AddAnimalForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(289, 350);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSubmit);
            Controls.Add(groupBoxDiet);
            Controls.Add(groupBoxSize);
            Controls.Add(labelTextBoxName);
            Controls.Add(textBoxName);
            Name = "AddAnimalForm";
            Text = "Add animal";
            groupBoxSize.ResumeLayout(false);
            groupBoxSize.PerformLayout();
            groupBoxDiet.ResumeLayout(false);
            groupBoxDiet.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private Label labelTextBoxName;
        private GroupBox groupBoxSize;
        private GroupBox groupBoxDiet;
        private Button buttonSubmit;
        private Button buttonCancel;
        private RadioButton rbSizeLarge;
        private RadioButton rbSizeMedium;
        private RadioButton rbSizeSmall;
        private RadioButton rbDietCarnivore;
        private RadioButton rbDietHerbivore;
    }
}