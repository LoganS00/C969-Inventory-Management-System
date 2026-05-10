using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PAwinForms
{
    public partial class ModifyProductForm : Form
    {
        Product product = new Product();
        Inventory inventory = new Inventory();
        private BindingList<Part> tempAssociatedParts;
        private Product selectedProduct;
        public ModifyProductForm(Product product)
        {
            InitializeComponent();
            selectedProduct = product;
            tempAssociatedParts = new BindingList<Part>(selectedProduct.AssociatedParts.ToList());
            dataGridAssociatedParts.DataSource = tempAssociatedParts;
            
            LoadSelectedProduct();
        }

        private void LoadSelectedProduct()
        {
            modifyProductIdBox.Text = selectedProduct.ProductID.ToString();
            modifyProductNameBox.Text = selectedProduct.Name.ToString();
            modifyProductPriceBox.Text = selectedProduct.Price.ToString();
            modifyProductInventoryBox.Text = selectedProduct.InStock.ToString();
            modifyProductMaxBox.Text = selectedProduct.Max.ToString();
            modifyProductMinBox.Text = selectedProduct.Min.ToString();
        }
        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void modifyProductCancelButton_Click(object sender, EventArgs e)
        {
             this.Close();
        }// close on cancel button

        private void modifyProductSaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                string name = modifyProductNameBox.Text;
                decimal price = decimal.Parse(modifyProductPriceBox.Text);
                int instock = int.Parse(modifyProductInventoryBox.Text);
                int min = int.Parse(modifyProductMinBox.Text);
                int max = int.Parse(modifyProductMaxBox.Text);

                if (min > max)
                {
                    MessageBox.Show("Min cannot be greater than Max");
                    return;
                }

                if (instock < min || instock > max)
                {
                    MessageBox.Show("Inventory amount must be between min and max");
                    return;
                }

                // Update product fields
                selectedProduct.Name = name;
                selectedProduct.Price = price;
                selectedProduct.InStock = instock;
                selectedProduct.Min = min;
                selectedProduct.Max = max;

                // Sync associated parts
                var partsToRemove = selectedProduct.AssociatedParts
                    .Where(p => !tempAssociatedParts.Contains(p))
                    .ToList();
                foreach (var p in partsToRemove)
                    selectedProduct.AssociatedParts.Remove(p);

                foreach (var p in tempAssociatedParts)
                {
                    if (!selectedProduct.AssociatedParts.Contains(p))
                        selectedProduct.addAssociatedPart(p);
                }

                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid number values");
            }
        }

        private void ModifyProductForm_Load(object sender, EventArgs e)
        {
            dataGridCanidateParts.DataSource = Inventory.AllParts;
            dataGridAssociatedParts.DataSource = tempAssociatedParts; 
        }// load data grid data

        private void modifyProductAddButton_Click(object sender, EventArgs e)
        {
            if (dataGridCanidateParts.CurrentRow?.DataBoundItem is Part selectedPart)
            {
                tempAssociatedParts.Add(selectedPart);
            }
            else
            {
                MessageBox.Show("Please select a part.");
            }
        }// add button for associated parts

        private void modifyProductDeleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridAssociatedParts.CurrentRow?.DataBoundItem is Part selectedPart)
            {
                DialogResult result = MessageBox.Show(
                    $"Remove '{selectedPart.Name}'?",
                    "Confirm",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    tempAssociatedParts.Remove(selectedPart);
                }
            }
        }// remove associated parts

        private void modifyProductSearchButton_Click(object sender, EventArgs e)
        {
            string searchTxt = modifyProductSearchBox.Text.ToLower();
            // If search is empty go back to regular data grid
            if (string.IsNullOrEmpty(searchTxt))
            {
                dataGridCanidateParts.DataSource = Inventory.Products;
                return;
            }

            // Giving result the value of the search whether it is name or ID
            var results = Inventory.AllParts.Where(p => p.Name.ToLower().Contains(searchTxt) ||
            p.PartID.ToString().Contains(searchTxt)).ToList();

            // IF result in list display
            if (results.Any())
            {
                dataGridCanidateParts.DataSource = new BindingList<Part>(results);
            }
            else
            {
                MessageBox.Show("No Products Found matching your search");
                dataGridCanidateParts.DataSource = Inventory.AllParts;
            }
        }// search
    }
}
