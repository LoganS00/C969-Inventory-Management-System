namespace PAwinForms
{
    partial class Form1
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
            this.dataGridParts = new System.Windows.Forms.DataGridView();
            this.dataGridProduct = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.searchBoxPart = new System.Windows.Forms.TextBox();
            this.searchBoxProduct = new System.Windows.Forms.TextBox();
            this.searchButtonPart = new System.Windows.Forms.Button();
            this.searchButtonProduct = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.deleteButtonParts = new System.Windows.Forms.Button();
            this.modifyButtonParts = new System.Windows.Forms.Button();
            this.addButtonParts = new System.Windows.Forms.Button();
            this.deleteButtonProducts = new System.Windows.Forms.Button();
            this.modifyButtonProducts = new System.Windows.Forms.Button();
            this.addButtonProducts = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridParts
            // 
            this.dataGridParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridParts.Location = new System.Drawing.Point(12, 66);
            this.dataGridParts.Name = "dataGridParts";
            this.dataGridParts.Size = new System.Drawing.Size(567, 339);
            this.dataGridParts.TabIndex = 0;
            // 
            // dataGridProduct
            // 
            this.dataGridProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridProduct.Location = new System.Drawing.Point(708, 66);
            this.dataGridProduct.Name = "dataGridProduct";
            this.dataGridProduct.Size = new System.Drawing.Size(567, 339);
            this.dataGridProduct.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Inventory Management System";
            // 
            // searchBoxPart
            // 
            this.searchBoxPart.Location = new System.Drawing.Point(399, 40);
            this.searchBoxPart.Name = "searchBoxPart";
            this.searchBoxPart.Size = new System.Drawing.Size(180, 20);
            this.searchBoxPart.TabIndex = 3;
            // 
            // searchBoxProduct
            // 
            this.searchBoxProduct.Location = new System.Drawing.Point(1095, 40);
            this.searchBoxProduct.Name = "searchBoxProduct";
            this.searchBoxProduct.Size = new System.Drawing.Size(180, 20);
            this.searchBoxProduct.TabIndex = 4;
            // 
            // searchButtonPart
            // 
            this.searchButtonPart.Location = new System.Drawing.Point(318, 38);
            this.searchButtonPart.Name = "searchButtonPart";
            this.searchButtonPart.Size = new System.Drawing.Size(75, 23);
            this.searchButtonPart.TabIndex = 5;
            this.searchButtonPart.Text = "Search";
            this.searchButtonPart.UseVisualStyleBackColor = true;
            this.searchButtonPart.Click += new System.EventHandler(this.searchButtonPart_Click);
            // 
            // searchButtonProduct
            // 
            this.searchButtonProduct.Location = new System.Drawing.Point(1014, 38);
            this.searchButtonProduct.Name = "searchButtonProduct";
            this.searchButtonProduct.Size = new System.Drawing.Size(75, 23);
            this.searchButtonProduct.TabIndex = 6;
            this.searchButtonProduct.Text = "Search";
            this.searchButtonProduct.UseVisualStyleBackColor = true;
            this.searchButtonProduct.Click += new System.EventHandler(this.searchButtonProduct_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Parts";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(716, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Products";
            // 
            // deleteButtonParts
            // 
            this.deleteButtonParts.Location = new System.Drawing.Point(503, 412);
            this.deleteButtonParts.Name = "deleteButtonParts";
            this.deleteButtonParts.Size = new System.Drawing.Size(75, 23);
            this.deleteButtonParts.TabIndex = 9;
            this.deleteButtonParts.Text = "Delete";
            this.deleteButtonParts.UseVisualStyleBackColor = true;
            this.deleteButtonParts.Click += new System.EventHandler(this.deleteButtonParts_Click);
            // 
            // modifyButtonParts
            // 
            this.modifyButtonParts.Location = new System.Drawing.Point(422, 411);
            this.modifyButtonParts.Name = "modifyButtonParts";
            this.modifyButtonParts.Size = new System.Drawing.Size(75, 23);
            this.modifyButtonParts.TabIndex = 10;
            this.modifyButtonParts.Text = "Modify";
            this.modifyButtonParts.UseVisualStyleBackColor = true;
            this.modifyButtonParts.Click += new System.EventHandler(this.modifyButtonParts_Click);
            // 
            // addButtonParts
            // 
            this.addButtonParts.Location = new System.Drawing.Point(341, 411);
            this.addButtonParts.Name = "addButtonParts";
            this.addButtonParts.Size = new System.Drawing.Size(75, 23);
            this.addButtonParts.TabIndex = 11;
            this.addButtonParts.Text = "Add";
            this.addButtonParts.UseVisualStyleBackColor = true;
            this.addButtonParts.Click += new System.EventHandler(this.addButtonParts_Click);
            // 
            // deleteButtonProducts
            // 
            this.deleteButtonProducts.Location = new System.Drawing.Point(1200, 411);
            this.deleteButtonProducts.Name = "deleteButtonProducts";
            this.deleteButtonProducts.Size = new System.Drawing.Size(75, 23);
            this.deleteButtonProducts.TabIndex = 12;
            this.deleteButtonProducts.Text = "Delete";
            this.deleteButtonProducts.UseVisualStyleBackColor = true;
            this.deleteButtonProducts.Click += new System.EventHandler(this.deleteButtonProducts_Click);
            // 
            // modifyButtonProducts
            // 
            this.modifyButtonProducts.Location = new System.Drawing.Point(1119, 411);
            this.modifyButtonProducts.Name = "modifyButtonProducts";
            this.modifyButtonProducts.Size = new System.Drawing.Size(75, 23);
            this.modifyButtonProducts.TabIndex = 13;
            this.modifyButtonProducts.Text = "Modify";
            this.modifyButtonProducts.UseVisualStyleBackColor = true;
            this.modifyButtonProducts.Click += new System.EventHandler(this.modifyButtonProducts_Click);
            // 
            // addButtonProducts
            // 
            this.addButtonProducts.Location = new System.Drawing.Point(1038, 411);
            this.addButtonProducts.Name = "addButtonProducts";
            this.addButtonProducts.Size = new System.Drawing.Size(75, 23);
            this.addButtonProducts.TabIndex = 14;
            this.addButtonProducts.Text = "Add";
            this.addButtonProducts.UseVisualStyleBackColor = true;
            this.addButtonProducts.Click += new System.EventHandler(this.addButtonProducts_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(1200, 448);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(75, 23);
            this.exitButton.TabIndex = 15;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 483);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.addButtonProducts);
            this.Controls.Add(this.modifyButtonProducts);
            this.Controls.Add(this.deleteButtonProducts);
            this.Controls.Add(this.addButtonParts);
            this.Controls.Add(this.modifyButtonParts);
            this.Controls.Add(this.deleteButtonParts);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.searchButtonProduct);
            this.Controls.Add(this.searchButtonPart);
            this.Controls.Add(this.searchBoxProduct);
            this.Controls.Add(this.searchBoxPart);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridProduct);
            this.Controls.Add(this.dataGridParts);
            this.Name = "Form1";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProduct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridParts;
        private System.Windows.Forms.DataGridView dataGridProduct;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox searchBoxPart;
        private System.Windows.Forms.TextBox searchBoxProduct;
        private System.Windows.Forms.Button searchButtonPart;
        private System.Windows.Forms.Button searchButtonProduct;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button deleteButtonParts;
        private System.Windows.Forms.Button modifyButtonParts;
        private System.Windows.Forms.Button addButtonParts;
        private System.Windows.Forms.Button deleteButtonProducts;
        private System.Windows.Forms.Button modifyButtonProducts;
        private System.Windows.Forms.Button addButtonProducts;
        private System.Windows.Forms.Button exitButton;
    }
}

