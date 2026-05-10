namespace PAwinForms
{
    partial class AddPartForm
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
            this.inHouseButton = new System.Windows.Forms.RadioButton();
            this.outsourcedButton = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.addPartChangeLabel = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.addPartIdText = new System.Windows.Forms.TextBox();
            this.addPartNameText = new System.Windows.Forms.TextBox();
            this.addPartPriceText = new System.Windows.Forms.TextBox();
            this.addPartMaxText = new System.Windows.Forms.TextBox();
            this.addPartChangeBox = new System.Windows.Forms.TextBox();
            this.addPartMinText = new System.Windows.Forms.TextBox();
            this.addPartSaveButton = new System.Windows.Forms.Button();
            this.addPartCancelButton = new System.Windows.Forms.Button();
            this.addPartInventoryText = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // inHouseButton
            // 
            this.inHouseButton.AutoSize = true;
            this.inHouseButton.Location = new System.Drawing.Point(531, 59);
            this.inHouseButton.Name = "inHouseButton";
            this.inHouseButton.Size = new System.Drawing.Size(68, 17);
            this.inHouseButton.TabIndex = 0;
            this.inHouseButton.TabStop = true;
            this.inHouseButton.Text = "In-House";
            this.inHouseButton.UseVisualStyleBackColor = true;
            this.inHouseButton.CheckedChanged += new System.EventHandler(this.inHouseButton_CheckedChanged);
            // 
            // outsourcedButton
            // 
            this.outsourcedButton.AutoSize = true;
            this.outsourcedButton.Location = new System.Drawing.Point(668, 59);
            this.outsourcedButton.Name = "outsourcedButton";
            this.outsourcedButton.Size = new System.Drawing.Size(80, 17);
            this.outsourcedButton.TabIndex = 1;
            this.outsourcedButton.TabStop = true;
            this.outsourcedButton.Text = "Outsourced";
            this.outsourcedButton.UseVisualStyleBackColor = true;
            this.outsourcedButton.CheckedChanged += new System.EventHandler(this.outsourcedButton_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(155, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Add Part";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(528, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(528, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(520, 255);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Price / Cost";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(528, 357);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Max";
            // 
            // addPartChangeLabel
            // 
            this.addPartChangeLabel.AutoSize = true;
            this.addPartChangeLabel.Location = new System.Drawing.Point(528, 415);
            this.addPartChangeLabel.Name = "addPartChangeLabel";
            this.addPartChangeLabel.Size = new System.Drawing.Size(62, 13);
            this.addPartChangeLabel.TabIndex = 7;
            this.addPartChangeLabel.Text = "Machine ID";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(718, 357);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(24, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = "Min";
            // 
            // addPartIdText
            // 
            this.addPartIdText.Location = new System.Drawing.Point(589, 140);
            this.addPartIdText.Name = "addPartIdText";
            this.addPartIdText.ReadOnly = true;
            this.addPartIdText.Size = new System.Drawing.Size(100, 20);
            this.addPartIdText.TabIndex = 9;
            this.addPartIdText.Text = "Will Auto Increment";
            this.addPartIdText.TextChanged += new System.EventHandler(this.addPartIdText_TextChanged);
            // 
            // addPartNameText
            // 
            this.addPartNameText.Location = new System.Drawing.Point(589, 193);
            this.addPartNameText.Name = "addPartNameText";
            this.addPartNameText.Size = new System.Drawing.Size(100, 20);
            this.addPartNameText.TabIndex = 10;
            // 
            // addPartPriceText
            // 
            this.addPartPriceText.Location = new System.Drawing.Point(589, 248);
            this.addPartPriceText.Name = "addPartPriceText";
            this.addPartPriceText.Size = new System.Drawing.Size(100, 20);
            this.addPartPriceText.TabIndex = 11;
            // 
            // addPartMaxText
            // 
            this.addPartMaxText.Location = new System.Drawing.Point(589, 350);
            this.addPartMaxText.Name = "addPartMaxText";
            this.addPartMaxText.Size = new System.Drawing.Size(100, 20);
            this.addPartMaxText.TabIndex = 12;
            // 
            // addPartChangeBox
            // 
            this.addPartChangeBox.Location = new System.Drawing.Point(625, 412);
            this.addPartChangeBox.Name = "addPartChangeBox";
            this.addPartChangeBox.Size = new System.Drawing.Size(100, 20);
            this.addPartChangeBox.TabIndex = 13;
            // 
            // addPartMinText
            // 
            this.addPartMinText.Location = new System.Drawing.Point(759, 354);
            this.addPartMinText.Name = "addPartMinText";
            this.addPartMinText.Size = new System.Drawing.Size(100, 20);
            this.addPartMinText.TabIndex = 14;
            // 
            // addPartSaveButton
            // 
            this.addPartSaveButton.Location = new System.Drawing.Point(1064, 415);
            this.addPartSaveButton.Name = "addPartSaveButton";
            this.addPartSaveButton.Size = new System.Drawing.Size(75, 23);
            this.addPartSaveButton.TabIndex = 15;
            this.addPartSaveButton.Text = "Save";
            this.addPartSaveButton.UseVisualStyleBackColor = true;
            this.addPartSaveButton.Click += new System.EventHandler(this.addPartSaveButton_Click);
            // 
            // addPartCancelButton
            // 
            this.addPartCancelButton.Location = new System.Drawing.Point(1145, 415);
            this.addPartCancelButton.Name = "addPartCancelButton";
            this.addPartCancelButton.Size = new System.Drawing.Size(75, 23);
            this.addPartCancelButton.TabIndex = 16;
            this.addPartCancelButton.Text = "Cancel";
            this.addPartCancelButton.UseVisualStyleBackColor = true;
            this.addPartCancelButton.Click += new System.EventHandler(this.addPartCancelButton_Click);
            // 
            // addPartInventoryText
            // 
            this.addPartInventoryText.Location = new System.Drawing.Point(589, 288);
            this.addPartInventoryText.Name = "addPartInventoryText";
            this.addPartInventoryText.Size = new System.Drawing.Size(100, 20);
            this.addPartInventoryText.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(520, 295);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "Inventory";
            // 
            // AddPartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 483);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.addPartInventoryText);
            this.Controls.Add(this.addPartCancelButton);
            this.Controls.Add(this.addPartSaveButton);
            this.Controls.Add(this.addPartMinText);
            this.Controls.Add(this.addPartChangeBox);
            this.Controls.Add(this.addPartMaxText);
            this.Controls.Add(this.addPartPriceText);
            this.Controls.Add(this.addPartNameText);
            this.Controls.Add(this.addPartIdText);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.addPartChangeLabel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.outsourcedButton);
            this.Controls.Add(this.inHouseButton);
            this.Name = "AddPartForm";
            this.Text = "Part";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton inHouseButton;
        private System.Windows.Forms.RadioButton outsourcedButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label addPartChangeLabel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox addPartIdText;
        private System.Windows.Forms.TextBox addPartNameText;
        private System.Windows.Forms.TextBox addPartPriceText;
        private System.Windows.Forms.TextBox addPartMaxText;
        private System.Windows.Forms.TextBox addPartChangeBox;
        private System.Windows.Forms.TextBox addPartMinText;
        private System.Windows.Forms.Button addPartSaveButton;
        private System.Windows.Forms.Button addPartCancelButton;
        private System.Windows.Forms.TextBox addPartInventoryText;
        private System.Windows.Forms.Label label6;
    }
}