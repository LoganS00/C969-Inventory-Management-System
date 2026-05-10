namespace PAwinForms
{
    partial class ModifyProductForm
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
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.modifyProductAddButton = new System.Windows.Forms.Button();
            this.modifyProductDeleteButton = new System.Windows.Forms.Button();
            this.modifyProductSaveButton = new System.Windows.Forms.Button();
            this.modifyProductCancelButton = new System.Windows.Forms.Button();
            this.modifyProductSearchButton = new System.Windows.Forms.Button();
            this.dataGridCanidateParts = new System.Windows.Forms.DataGridView();
            this.dataGridAssociatedParts = new System.Windows.Forms.DataGridView();
            this.modifyProductIdBox = new System.Windows.Forms.TextBox();
            this.modifyProductNameBox = new System.Windows.Forms.TextBox();
            this.modifyProductInventoryBox = new System.Windows.Forms.TextBox();
            this.modifyProductPriceBox = new System.Windows.Forms.TextBox();
            this.modifyProductMaxBox = new System.Windows.Forms.TextBox();
            this.modifyProductMinBox = new System.Windows.Forms.TextBox();
            this.modifyProductSearchBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCanidateParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Modify Product";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(127, 176);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(127, 219);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(127, 265);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Inventory";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(127, 325);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Price";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(127, 390);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Max";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(294, 390);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(24, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Min";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(556, 74);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "All candidate Parts";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(556, 282);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(167, 13);
            this.label9.TabIndex = 8;
            this.label9.Text = "Parts Associated with this Product";
            // 
            // modifyProductAddButton
            // 
            this.modifyProductAddButton.Location = new System.Drawing.Point(1141, 246);
            this.modifyProductAddButton.Name = "modifyProductAddButton";
            this.modifyProductAddButton.Size = new System.Drawing.Size(75, 23);
            this.modifyProductAddButton.TabIndex = 9;
            this.modifyProductAddButton.Text = "Add";
            this.modifyProductAddButton.UseVisualStyleBackColor = true;
            this.modifyProductAddButton.Click += new System.EventHandler(this.modifyProductAddButton_Click);
            // 
            // modifyProductDeleteButton
            // 
            this.modifyProductDeleteButton.Location = new System.Drawing.Point(979, 454);
            this.modifyProductDeleteButton.Name = "modifyProductDeleteButton";
            this.modifyProductDeleteButton.Size = new System.Drawing.Size(75, 23);
            this.modifyProductDeleteButton.TabIndex = 10;
            this.modifyProductDeleteButton.Text = "Delete";
            this.modifyProductDeleteButton.UseVisualStyleBackColor = true;
            this.modifyProductDeleteButton.Click += new System.EventHandler(this.modifyProductDeleteButton_Click);
            // 
            // modifyProductSaveButton
            // 
            this.modifyProductSaveButton.Location = new System.Drawing.Point(1060, 454);
            this.modifyProductSaveButton.Name = "modifyProductSaveButton";
            this.modifyProductSaveButton.Size = new System.Drawing.Size(75, 23);
            this.modifyProductSaveButton.TabIndex = 11;
            this.modifyProductSaveButton.Text = "Save";
            this.modifyProductSaveButton.UseVisualStyleBackColor = true;
            this.modifyProductSaveButton.Click += new System.EventHandler(this.modifyProductSaveButton_Click);
            // 
            // modifyProductCancelButton
            // 
            this.modifyProductCancelButton.Location = new System.Drawing.Point(1141, 454);
            this.modifyProductCancelButton.Name = "modifyProductCancelButton";
            this.modifyProductCancelButton.Size = new System.Drawing.Size(75, 23);
            this.modifyProductCancelButton.TabIndex = 12;
            this.modifyProductCancelButton.Text = "Cancel";
            this.modifyProductCancelButton.UseVisualStyleBackColor = true;
            this.modifyProductCancelButton.Click += new System.EventHandler(this.modifyProductCancelButton_Click);
            // 
            // modifyProductSearchButton
            // 
            this.modifyProductSearchButton.Location = new System.Drawing.Point(912, 36);
            this.modifyProductSearchButton.Name = "modifyProductSearchButton";
            this.modifyProductSearchButton.Size = new System.Drawing.Size(75, 23);
            this.modifyProductSearchButton.TabIndex = 13;
            this.modifyProductSearchButton.Text = "Search";
            this.modifyProductSearchButton.UseVisualStyleBackColor = true;
            this.modifyProductSearchButton.Click += new System.EventHandler(this.modifyProductSearchButton_Click);
            // 
            // dataGridCanidateParts
            // 
            this.dataGridCanidateParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridCanidateParts.Location = new System.Drawing.Point(559, 90);
            this.dataGridCanidateParts.Name = "dataGridCanidateParts";
            this.dataGridCanidateParts.Size = new System.Drawing.Size(657, 150);
            this.dataGridCanidateParts.TabIndex = 14;
            // 
            // dataGridAssociatedParts
            // 
            this.dataGridAssociatedParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAssociatedParts.Location = new System.Drawing.Point(559, 298);
            this.dataGridAssociatedParts.Name = "dataGridAssociatedParts";
            this.dataGridAssociatedParts.Size = new System.Drawing.Size(657, 150);
            this.dataGridAssociatedParts.TabIndex = 15;
            // 
            // modifyProductIdBox
            // 
            this.modifyProductIdBox.Location = new System.Drawing.Point(216, 168);
            this.modifyProductIdBox.Name = "modifyProductIdBox";
            this.modifyProductIdBox.Size = new System.Drawing.Size(157, 20);
            this.modifyProductIdBox.TabIndex = 16;
            // 
            // modifyProductNameBox
            // 
            this.modifyProductNameBox.Location = new System.Drawing.Point(216, 220);
            this.modifyProductNameBox.Name = "modifyProductNameBox";
            this.modifyProductNameBox.Size = new System.Drawing.Size(157, 20);
            this.modifyProductNameBox.TabIndex = 17;
            // 
            // modifyProductInventoryBox
            // 
            this.modifyProductInventoryBox.Location = new System.Drawing.Point(216, 265);
            this.modifyProductInventoryBox.Name = "modifyProductInventoryBox";
            this.modifyProductInventoryBox.Size = new System.Drawing.Size(157, 20);
            this.modifyProductInventoryBox.TabIndex = 18;
            // 
            // modifyProductPriceBox
            // 
            this.modifyProductPriceBox.Location = new System.Drawing.Point(216, 325);
            this.modifyProductPriceBox.Name = "modifyProductPriceBox";
            this.modifyProductPriceBox.Size = new System.Drawing.Size(157, 20);
            this.modifyProductPriceBox.TabIndex = 19;
            // 
            // modifyProductMaxBox
            // 
            this.modifyProductMaxBox.Location = new System.Drawing.Point(160, 387);
            this.modifyProductMaxBox.Name = "modifyProductMaxBox";
            this.modifyProductMaxBox.Size = new System.Drawing.Size(128, 20);
            this.modifyProductMaxBox.TabIndex = 20;
            // 
            // modifyProductMinBox
            // 
            this.modifyProductMinBox.Location = new System.Drawing.Point(324, 387);
            this.modifyProductMinBox.Name = "modifyProductMinBox";
            this.modifyProductMinBox.Size = new System.Drawing.Size(137, 20);
            this.modifyProductMinBox.TabIndex = 21;
            // 
            // modifyProductSearchBox
            // 
            this.modifyProductSearchBox.Location = new System.Drawing.Point(993, 39);
            this.modifyProductSearchBox.Name = "modifyProductSearchBox";
            this.modifyProductSearchBox.Size = new System.Drawing.Size(157, 20);
            this.modifyProductSearchBox.TabIndex = 22;
            // 
            // ModifyProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 483);
            this.Controls.Add(this.modifyProductSearchBox);
            this.Controls.Add(this.modifyProductMinBox);
            this.Controls.Add(this.modifyProductMaxBox);
            this.Controls.Add(this.modifyProductPriceBox);
            this.Controls.Add(this.modifyProductInventoryBox);
            this.Controls.Add(this.modifyProductNameBox);
            this.Controls.Add(this.modifyProductIdBox);
            this.Controls.Add(this.dataGridAssociatedParts);
            this.Controls.Add(this.dataGridCanidateParts);
            this.Controls.Add(this.modifyProductSearchButton);
            this.Controls.Add(this.modifyProductCancelButton);
            this.Controls.Add(this.modifyProductSaveButton);
            this.Controls.Add(this.modifyProductDeleteButton);
            this.Controls.Add(this.modifyProductAddButton);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ModifyProductForm";
            this.Text = "Product";
            this.Load += new System.EventHandler(this.ModifyProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCanidateParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).EndInit();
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
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button modifyProductAddButton;
        private System.Windows.Forms.Button modifyProductDeleteButton;
        private System.Windows.Forms.Button modifyProductSaveButton;
        private System.Windows.Forms.Button modifyProductCancelButton;
        private System.Windows.Forms.Button modifyProductSearchButton;
        private System.Windows.Forms.DataGridView dataGridCanidateParts;
        private System.Windows.Forms.DataGridView dataGridAssociatedParts;
        private System.Windows.Forms.TextBox modifyProductIdBox;
        private System.Windows.Forms.TextBox modifyProductNameBox;
        private System.Windows.Forms.TextBox modifyProductInventoryBox;
        private System.Windows.Forms.TextBox modifyProductPriceBox;
        private System.Windows.Forms.TextBox modifyProductMaxBox;
        private System.Windows.Forms.TextBox modifyProductMinBox;
        private System.Windows.Forms.TextBox modifyProductSearchBox;
    }
}