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
    public partial class AddProductForm : Form
    {
        private BindingList<Part> tempAssociatedParts = new BindingList<Part>();
        private Inventory inventory = new Inventory();
        private Product product = new Product();
        private Product selectedProduct;

        public AddProductForm()
        {
            InitializeComponent();
            dataGridAssociatedParts.DataSource = tempAssociatedParts;
        }

        private void AddProductForm_Load(object sender, EventArgs e)
        {
            dataGridCanidateParts.DataSource = Inventory.AllParts;
            dataGridAssociatedParts.DataSource = tempAssociatedParts;

        }// data grid data collection

        private void addProductCancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }// close on cancel button

        private void addProductDeleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridAssociatedParts.CurrentRow?.DataBoundItem is Part selectedPart)
            {
                selectedProduct.removeAssociatedPart(selectedPart.PartID);
                dataGridAssociatedParts.DataSource = selectedProduct.AssociatedParts;
            }
            else
            {
                MessageBox.Show("No associated part selected.");
            }
        }// removes PART from Associated part LIST

        private void dataGridCanidateParts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void addProductAddButton_Click(object sender, EventArgs e)
        {
            Part selectedPart = (Part)dataGridCanidateParts.CurrentRow.DataBoundItem;

            if (selectedPart != null)
            {
                tempAssociatedParts.Add(selectedPart);
            }
            else
            {
                MessageBox.Show("Please select a part.");
            }
        }// Adds Associated Parts to Products

        private void addProductSaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                int productID = Inventory.GetNextProductID();
                string name = addProductNameBox.Text;
                decimal price = decimal.Parse(addProductPriceBox.Text);
                int instock = int.Parse(addProductInventoryBox.Text);
                int max = int.Parse(addProductMaxBox.Text);
                int min = int.Parse(addProductMinBox.Text);

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Name cannot be empty!");
                    return;
                }

                if (min > max)
                {
                    MessageBox.Show("Min cannot be greater than Max");
                    return;
                }

                if (instock < min || instock > max)
                {
                    MessageBox.Show("Inventory must be between Min and Max");
                    return;
                }

                Product newProduct = new Product(productID, name, price, instock, min, max);

                // Copy parts into the new product
                foreach (Part part in tempAssociatedParts)
                {
                    newProduct.addAssociatedPart(part);
                }

                inventory.addProduct(newProduct);

                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter valid numeric values");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void addProductSearchButton_Click(object sender, EventArgs e)
        {
            string searchTxt = addProductSearchBox.Text.ToLower();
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
        }// search for a certain product
    }
}
