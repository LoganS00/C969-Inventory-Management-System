namespace PAwinForms
{
    partial class ModifyPartForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.modifyPartChangeLabel = new System.Windows.Forms.Label();
            this.modifyPartInHouseButton = new System.Windows.Forms.RadioButton();
            this.modifyPartOutsourcedButton = new System.Windows.Forms.RadioButton();
            this.modifyPartSaveButton = new System.Windows.Forms.Button();
            this.modifyPartCancelButton = new System.Windows.Forms.Button();
            this.modifyPartIdBox = new System.Windows.Forms.TextBox();
            this.modifyPartNameBox = new System.Windows.Forms.TextBox();
            this.modifyPartInventoryBox = new System.Windows.Forms.TextBox();
            this.modifyPartPriceBox = new System.Windows.Forms.TextBox();
            this.modifyPartMaxBox = new System.Windows.Forms.TextBox();
            this.modifyPartMinBox = new System.Windows.Forms.TextBox();
            this.modifyPartChangeBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(63, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Modify Part";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(430, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(430, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(430, 213);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Inventory";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(430, 264);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Price / Cost";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(430, 323);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Max";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(613, 323);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(24, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Min";
            // 
            // modifyPartChangeLabel
            // 
            this.modifyPartChangeLabel.AutoSize = true;
            this.modifyPartChangeLabel.Location = new System.Drawing.Point(430, 394);
            this.modifyPartChangeLabel.Name = "modifyPartChangeLabel";
            this.modifyPartChangeLabel.Size = new System.Drawing.Size(62, 13);
            this.modifyPartChangeLabel.TabIndex = 7;
            this.modifyPartChangeLabel.Text = "Machine ID";
            // 
            // modifyPartInHouseButton
            // 
            this.modifyPartInHouseButton.AutoSize = true;
            this.modifyPartInHouseButton.Location = new System.Drawing.Point(433, 50);
            this.modifyPartInHouseButton.Name = "modifyPartInHouseButton";
            this.modifyPartInHouseButton.Size = new System.Drawing.Size(68, 17);
            this.modifyPartInHouseButton.TabIndex = 8;
            this.modifyPartInHouseButton.TabStop = true;
            this.modifyPartInHouseButton.Text = "In-House";
            this.modifyPartInHouseButton.UseVisualStyleBackColor = true;
            this.modifyPartInHouseButton.CheckedChanged += new System.EventHandler(this.modifyPartInHouseButton_CheckedChanged);
            // 
            // modifyPartOutsourcedButton
            // 
            this.modifyPartOutsourcedButton.AutoSize = true;
            this.modifyPartOutsourcedButton.Location = new System.Drawing.Point(563, 50);
            this.modifyPartOutsourcedButton.Name = "modifyPartOutsourcedButton";
            this.modifyPartOutsourcedButton.Size = new System.Drawing.Size(80, 17);
            this.modifyPartOutsourcedButton.TabIndex = 9;
            this.modifyPartOutsourcedButton.TabStop = true;
            this.modifyPartOutsourcedButton.Text = "Outsourced";
            this.modifyPartOutsourcedButton.UseVisualStyleBackColor = true;
            this.modifyPartOutsourcedButton.CheckedChanged += new System.EventHandler(this.modifyPartOutsourcedButton_CheckedChanged);
            // 
            // modifyPartSaveButton
            // 
            this.modifyPartSaveButton.Location = new System.Drawing.Point(774, 432);
            this.modifyPartSaveButton.Name = "modifyPartSaveButton";
            this.modifyPartSaveButton.Size = new System.Drawing.Size(75, 23);
            this.modifyPartSaveButton.TabIndex = 10;
            this.modifyPartSaveButton.Text = "Save";
            this.modifyPartSaveButton.UseVisualStyleBackColor = true;
            this.modifyPartSaveButton.Click += new System.EventHandler(this.modifyPartSaveButton_Click);
            // 
            // modifyPartCancelButton
            // 
            this.modifyPartCancelButton.Location = new System.Drawing.Point(855, 432);
            this.modifyPartCancelButton.Name = "modifyPartCancelButton";
            this.modifyPartCancelButton.Size = new System.Drawing.Size(75, 23);
            this.modifyPartCancelButton.TabIndex = 11;
            this.modifyPartCancelButton.Text = "Cancel";
            this.modifyPartCancelButton.UseVisualStyleBackColor = true;
            this.modifyPartCancelButton.Click += new System.EventHandler(this.modifyPartCancelButton_Click);
            // 
            // modifyPartIdBox
            // 
            this.modifyPartIdBox.Location = new System.Drawing.Point(531, 107);
            this.modifyPartIdBox.Name = "modifyPartIdBox";
            this.modifyPartIdBox.Size = new System.Drawing.Size(139, 20);
            this.modifyPartIdBox.TabIndex = 12;
            // 
            // modifyPartNameBox
            // 
            this.modifyPartNameBox.Location = new System.Drawing.Point(531, 155);
            this.modifyPartNameBox.Name = "modifyPartNameBox";
            this.modifyPartNameBox.Size = new System.Drawing.Size(139, 20);
            this.modifyPartNameBox.TabIndex = 13;
            // 
            // modifyPartInventoryBox
            // 
            this.modifyPartInventoryBox.Location = new System.Drawing.Point(531, 213);
            this.modifyPartInventoryBox.Name = "modifyPartInventoryBox";
            this.modifyPartInventoryBox.Size = new System.Drawing.Size(139, 20);
            this.modifyPartInventoryBox.TabIndex = 14;
            // 
            // modifyPartPriceBox
            // 
            this.modifyPartPriceBox.Location = new System.Drawing.Point(531, 261);
            this.modifyPartPriceBox.Name = "modifyPartPriceBox";
            this.modifyPartPriceBox.Size = new System.Drawing.Size(139, 20);
            this.modifyPartPriceBox.TabIndex = 15;
            // 
            // modifyPartMaxBox
            // 
            this.modifyPartMaxBox.Location = new System.Drawing.Point(463, 316);
            this.modifyPartMaxBox.Name = "modifyPartMaxBox";
            this.modifyPartMaxBox.Size = new System.Drawing.Size(139, 20);
            this.modifyPartMaxBox.TabIndex = 16;
            // 
            // modifyPartMinBox
            // 
            this.modifyPartMinBox.Location = new System.Drawing.Point(643, 316);
            this.modifyPartMinBox.Name = "modifyPartMinBox";
            this.modifyPartMinBox.Size = new System.Drawing.Size(139, 20);
            this.modifyPartMinBox.TabIndex = 17;
            // 
            // modifyPartChangeBox
            // 
            this.modifyPartChangeBox.Location = new System.Drawing.Point(522, 391);
            this.modifyPartChangeBox.Name = "modifyPartChangeBox";
            this.modifyPartChangeBox.Size = new System.Drawing.Size(139, 20);
            this.modifyPartChangeBox.TabIndex = 18;
            // 
            // ModifyPartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 483);
            this.Controls.Add(this.modifyPartChangeBox);
            this.Controls.Add(this.modifyPartMinBox);
            this.Controls.Add(this.modifyPartMaxBox);
            this.Controls.Add(this.modifyPartPriceBox);
            this.Controls.Add(this.modifyPartInventoryBox);
            this.Controls.Add(this.modifyPartNameBox);
            this.Controls.Add(this.modifyPartIdBox);
            this.Controls.Add(this.modifyPartCancelButton);
            this.Controls.Add(this.modifyPartSaveButton);
            this.Controls.Add(this.modifyPartOutsourcedButton);
            this.Controls.Add(this.modifyPartInHouseButton);
            this.Controls.Add(this.modifyPartChangeLabel);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ModifyPartForm";
            this.Text = "Part";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label modifyPartChangeLabel;
        private System.Windows.Forms.RadioButton modifyPartInHouseButton;
        private System.Windows.Forms.RadioButton modifyPartOutsourcedButton;
        private System.Windows.Forms.Button modifyPartSaveButton;
        private System.Windows.Forms.Button modifyPartCancelButton;
        private System.Windows.Forms.TextBox modifyPartIdBox;
        private System.Windows.Forms.TextBox modifyPartNameBox;
        private System.Windows.Forms.TextBox modifyPartInventoryBox;
        private System.Windows.Forms.TextBox modifyPartPriceBox;
        private System.Windows.Forms.TextBox modifyPartMaxBox;
        private System.Windows.Forms.TextBox modifyPartMinBox;
        private System.Windows.Forms.TextBox modifyPartChangeBox;
    }
}