namespace PAwinForms
{
    partial class AddProductForm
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
            this.label25 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.addProductSearchButton = new System.Windows.Forms.Button();
            this.addProductAddButton = new System.Windows.Forms.Button();
            this.addProductDeleteButton = new System.Windows.Forms.Button();
            this.addProductCancelButton = new System.Windows.Forms.Button();
            this.addProductSaveButton = new System.Windows.Forms.Button();
            this.dataGridCanidateParts = new System.Windows.Forms.DataGridView();
            this.dataGridAssociatedParts = new System.Windows.Forms.DataGridView();
            this.addProductSearchBox = new System.Windows.Forms.TextBox();
            this.addProductIdBox = new System.Windows.Forms.TextBox();
            this.addProductNameBox = new System.Windows.Forms.TextBox();
            this.addProductInventoryBox = new System.Windows.Forms.TextBox();
            this.addProductMaxBox = new System.Windows.Forms.TextBox();
            this.addProductMinBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.addProductPriceBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCanidateParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(69, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Name";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(69, 206);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(51, 13);
            this.label25.TabIndex = 2;
            this.label25.Text = "Inventory";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(53, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Add Product";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(69, 274);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Max";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(251, 274);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(24, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Min";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(530, 84);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "All canidate Parts";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(530, 274);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(167, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Parts Associated with this Product";
            // 
            // addProductSearchButton
            // 
            this.addProductSearchButton.Location = new System.Drawing.Point(866, 39);
            this.addProductSearchButton.Name = "addProductSearchButton";
            this.addProductSearchButton.Size = new System.Drawing.Size(75, 23);
            this.addProductSearchButton.TabIndex = 8;
            this.addProductSearchButton.Text = "Search";
            this.addProductSearchButton.UseVisualStyleBackColor = true;
            this.addProductSearchButton.Click += new System.EventHandler(this.addProductSearchButton_Click);
            // 
            // addProductAddButton
            // 
            this.addProductAddButton.Location = new System.Drawing.Point(1097, 256);
            this.addProductAddButton.Name = "addProductAddButton";
            this.addProductAddButton.Size = new System.Drawing.Size(75, 23);
            this.addProductAddButton.TabIndex = 9;
            this.addProductAddButton.Text = "Add";
            this.addProductAddButton.UseVisualStyleBackColor = true;
            this.addProductAddButton.Click += new System.EventHandler(this.addProductAddButton_Click);
            // 
            // addProductDeleteButton
            // 
            this.addProductDeleteButton.Location = new System.Drawing.Point(935, 446);
            this.addProductDeleteButton.Name = "addProductDeleteButton";
            this.addProductDeleteButton.Size = new System.Drawing.Size(75, 23);
            this.addProductDeleteButton.TabIndex = 10;
            this.addProductDeleteButton.Text = "Delete";
            this.addProductDeleteButton.UseVisualStyleBackColor = true;
            this.addProductDeleteButton.Click += new System.EventHandler(this.addProductDeleteButton_Click);
            // 
            // addProductCancelButton
            // 
            this.addProductCancelButton.Location = new System.Drawing.Point(1097, 448);
            this.addProductCancelButton.Name = "addProductCancelButton";
            this.addProductCancelButton.Size = new System.Drawing.Size(75, 23);
            this.addProductCancelButton.TabIndex = 11;
            this.addProductCancelButton.Text = "Cancel";
            this.addProductCancelButton.UseVisualStyleBackColor = true;
            this.addProductCancelButton.Click += new System.EventHandler(this.addProductCancelButton_Click);
            // 
            // addProductSaveButton
            // 
            this.addProductSaveButton.Location = new System.Drawing.Point(1016, 446);
            this.addProductSaveButton.Name = "addProductSaveButton";
            this.addProductSaveButton.Size = new System.Drawing.Size(75, 23);
            this.addProductSaveButton.TabIndex = 12;
            this.addProductSaveButton.Text = "Save";
            this.addProductSaveButton.UseVisualStyleBackColor = true;
            this.addProductSaveButton.Click += new System.EventHandler(this.addProductSaveButton_Click);
            // 
            // dataGridCanidateParts
            // 
            this.dataGridCanidateParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridCanidateParts.Location = new System.Drawing.Point(533, 100);
            this.dataGridCanidateParts.Name = "dataGridCanidateParts";
            this.dataGridCanidateParts.Size = new System.Drawing.Size(712, 150);
            this.dataGridCanidateParts.TabIndex = 13;
            this.dataGridCanidateParts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridCanidateParts_CellContentClick);
            // 
            // dataGridAssociatedParts
            // 
            this.dataGridAssociatedParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAssociatedParts.Location = new System.Drawing.Point(533, 290);
            this.dataGridAssociatedParts.Name = "dataGridAssociatedParts";
            this.dataGridAssociatedParts.Size = new System.Drawing.Size(712, 150);
            this.dataGridAssociatedParts.TabIndex = 14;
            // 
            // addProductSearchBox
            // 
            this.addProductSearchBox.Location = new System.Drawing.Point(972, 41);
            this.addProductSearchBox.Name = "addProductSearchBox";
            this.addProductSearchBox.Size = new System.Drawing.Size(255, 20);
            this.addProductSearchBox.TabIndex = 15;
            // 
            // addProductIdBox
            // 
            this.addProductIdBox.Location = new System.Drawing.Point(136, 118);
            this.addProductIdBox.Name = "addProductIdBox";
            this.addProductIdBox.ReadOnly = true;
            this.addProductIdBox.Size = new System.Drawing.Size(255, 20);
            this.addProductIdBox.TabIndex = 16;
            this.addProductIdBox.Text = "Will Auto Increment";
            // 
            // addProductNameBox
            // 
            this.addProductNameBox.Location = new System.Drawing.Point(136, 159);
            this.addProductNameBox.Name = "addProductNameBox";
            this.addProductNameBox.Size = new System.Drawing.Size(255, 20);
            this.addProductNameBox.TabIndex = 17;
            // 
            // addProductInventoryBox
            // 
            this.addProductInventoryBox.Location = new System.Drawing.Point(136, 203);
            this.addProductInventoryBox.Name = "addProductInventoryBox";
            this.addProductInventoryBox.Size = new System.Drawing.Size(255, 20);
            this.addProductInventoryBox.TabIndex = 18;
            // 
            // addProductMaxBox
            // 
            this.addProductMaxBox.Location = new System.Drawing.Point(110, 274);
            this.addProductMaxBox.Name = "addProductMaxBox";
            this.addProductMaxBox.Size = new System.Drawing.Size(122, 20);
            this.addProductMaxBox.TabIndex = 19;
            // 
            // addProductMinBox
            // 
            this.addProductMinBox.Location = new System.Drawing.Point(292, 274);
            this.addProductMinBox.Name = "addProductMinBox";
            this.addProductMinBox.Size = new System.Drawing.Size(138, 20);
            this.addProductMinBox.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(68, 237);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 21;
            this.label3.Text = "Price";
            // 
            // addProductPriceBox
            // 
            this.addProductPriceBox.Location = new System.Drawing.Point(136, 237);
            this.addProductPriceBox.Name = "addProductPriceBox";
            this.addProductPriceBox.Size = new System.Drawing.Size(255, 20);
            this.addProductPriceBox.TabIndex = 22;
            // 
            // AddProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 483);
            this.Controls.Add(this.addProductPriceBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.addProductMinBox);
            this.Controls.Add(this.addProductMaxBox);
            this.Controls.Add(this.addProductInventoryBox);
            this.Controls.Add(this.addProductNameBox);
            this.Controls.Add(this.addProductIdBox);
            this.Controls.Add(this.addProductSearchBox);
            this.Controls.Add(this.dataGridAssociatedParts);
            this.Controls.Add(this.dataGridCanidateParts);
            this.Controls.Add(this.addProductSaveButton);
            this.Controls.Add(this.addProductCancelButton);
            this.Controls.Add(this.addProductDeleteButton);
            this.Controls.Add(this.addProductAddButton);
            this.Controls.Add(this.addProductSearchButton);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AddProductForm";
            this.Text = "Product";
            this.Load += new System.EventHandler(this.AddProductForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridCanidateParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button addProductSearchButton;
        private System.Windows.Forms.Button addProductAddButton;
        private System.Windows.Forms.Button addProductDeleteButton;
        private System.Windows.Forms.Button addProductCancelButton;
        private System.Windows.Forms.Button addProductSaveButton;
        private System.Windows.Forms.DataGridView dataGridCanidateParts;
        private System.Windows.Forms.DataGridView dataGridAssociatedParts;
        private System.Windows.Forms.TextBox addProductSearchBox;
        private System.Windows.Forms.TextBox addProductIdBox;
        private System.Windows.Forms.TextBox addProductNameBox;
        private System.Windows.Forms.TextBox addProductInventoryBox;
        private System.Windows.Forms.TextBox addProductMaxBox;
        private System.Windows.Forms.TextBox addProductMinBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox addProductPriceBox;
    }
}