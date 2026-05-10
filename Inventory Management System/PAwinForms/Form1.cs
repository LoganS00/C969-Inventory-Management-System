using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PAwinForms
{
    public partial class Form1 : Form
    {
        private Inventory inventory = new Inventory();
        private Product selectedProduct;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            //////////////////////////////////////////////////////////////////////////////// PRODUCTS
            Inventory.Products.Add(new Product(4, "Computor", 169.99m, 3, 1, 30));
            Inventory.Products.Add(new Product()
            {
                ProductID = 1,
                Name = "Keyboard",
                Price = 49.99m,
                InStock = 15,
                Min = 1,
                Max = 30,
            });

            Inventory.Products.Add(new Product()
            {
                ProductID = 2,
                Name = "Mouse",
                Price = 5.99m,
                InStock = 23,
                Min = 1,
                Max = 30,
            });

            Inventory.Products.Add(new Product()
            {
                ProductID = 3,
                Name = "Monitor",
                Price = 69.99m,
                InStock = 3,
                Min = 1,
                Max = 30,
            });
            /////////////////////////////////////////////////////////////////////////////////////////////////////// All PARTS
            Inventory.AllParts.Add(new Outsourced(1, "frog", 1.79m, 50, 1, 30, "Frog Comp"));
            Inventory.AllParts.Add(new Outsourced(2, "Tiger Keyboard button", 1.79m, 50, 1, 30, "Tiger Sports"));
            
            Inventory.AllParts.Add(new Inhouse(3, "Mouse Wheel", 0.99m, 51, 1, 30, 4));

            Inventory.AllParts.Add(new Outsourced(4, "Monitor Chord", 4.79m, 50, 1, 30, "Apple"));



            //sends binding list to data grids
            dataGridProduct.DataSource = Inventory.Products;
            dataGridParts.DataSource = Inventory.AllParts;
            
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
           this.Close();
        }// exit button

        private void searchButtonPart_Click(object sender, EventArgs e)
        {
            string searchTxt = searchBoxPart.Text.ToLower();

            // If search is empty just show all parts
            if (string.IsNullOrEmpty(searchTxt))
            {
                dataGridParts.DataSource = Inventory.AllParts;
                return;
            }

            List<Part> results = new List<Part>();

            // Try parsing as ID
            if (int.TryParse(searchTxt, out int partId))
            {
                var partById = inventory.lookupPart(partId);
                if (partById != null)
                {
                    results.Add(partById);
                }
            }

            // Search by name 
            results.AddRange(Inventory.AllParts
                .Where(p => p.Name.ToLower().Contains(searchTxt) && !results.Contains(p))
                .ToList());

            // Display results or fallback to all parts
            if (results.Any())
            {
                dataGridParts.DataSource = new BindingList<Part>(results);
            }
            else
            {
                MessageBox.Show("No Parts Found matching your search");
                dataGridParts.DataSource = Inventory.AllParts;
            }
        }

        private void searchButtonProduct_Click(object sender, EventArgs e)
        {
            string searchTxt = searchBoxProduct.Text.ToLower();

            int searchId;
            bool isId = int.TryParse(searchTxt, out searchId);

            List<Product> results = new List<Product>();

            if (isId)
            {
                var productById = inventory.lookupProduct(searchId);
                if (productById != null)
                    results.Add(productById);
            }

            results.AddRange(Inventory.Products
                .Where(p => p.Name.ToLower().Contains(searchTxt) &&
                (isId == false || p.ProductID != searchId))
                .ToList());

            // IF result in list display
            if (results.Any())
            {
                
                dataGridProduct.DataSource = new BindingList<Product>(results);
            }
            else
            {
                MessageBox.Show("No Products Found matching your search");
                dataGridProduct.DataSource= Inventory.Products;
            }
        }// search button PRODUCT

        private void addButtonParts_Click(object sender, EventArgs e)
        {
            // Switches forms to Add Part
            AddPartForm addPartForm = new AddPartForm();
            addPartForm.ShowDialog();// Makes it so the main form can not be used while ADD PART FORM OPEN
        }// send to Add PART form

        private void modifyButtonParts_Click(object sender, EventArgs e)
        {
            if (dataGridParts.CurrentRow?.DataBoundItem is Part selectedPart)
            {
                ModifyPartForm modifyPartForm = new ModifyPartForm(selectedPart);
                modifyPartForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a part to modify");
            }
        }// send to Modify PART form

        private void addButtonProducts_Click(object sender, EventArgs e)
        {
            AddProductForm addProductForm = new AddProductForm();
            addProductForm.ShowDialog();
        }// send to Add PRODUCT form

        private void modifyButtonProducts_Click(object sender, EventArgs e)
        {
            if (dataGridProduct.CurrentRow?.DataBoundItem is Product selectedProduct)
            {
                ModifyProductForm modifyProductForm = new ModifyProductForm(selectedProduct);
                modifyProductForm.ShowDialog();

                // resfreshing the grid
                dataGridProduct.DataSource = null;
                dataGridProduct.DataSource = Inventory.Products;
            }
            else
            {
                MessageBox.Show("Please select a product to modify");
            }
        }// send to Modify PRODUCT form

        private void deleteButtonParts_Click(object sender, EventArgs e)
        {
            if (dataGridParts.SelectedRows ==  null)
            {
                MessageBox.Show("No Row Selected");
                return;
            }

            // check to see if selected row in is associasted with a product
            if (dataGridParts.CurrentRow?.DataBoundItem is Part selectedPart)
            {
                foreach (Product product in Inventory.Products)
                {
                    if (product.AssociatedParts.Contains(selectedPart))
                    {
                        MessageBox.Show(
                            $"Cannot delete part '{selectedPart.Name}' because it is associated with a product",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                }
                var confirm = MessageBox.Show($"Are you Sure you want to delete '{selectedPart.Name}'?","", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    inventory.deletePart(selectedPart);
                }
            }

            else
            {
                MessageBox.Show("Please select a part to delete");
            }
        }// delete PART

        private void deleteButtonProducts_Click(object sender, EventArgs e)
        {
            if (dataGridProduct.SelectedRows == null)
            {
                MessageBox.Show("No Row Selected");
                return;
            }

            Product selectedProduct = (Product)dataGridProduct.CurrentRow.DataBoundItem;

            DialogResult confirm = MessageBox.Show($"Are you sure you want to DELETE '{selectedProduct.Name}'?",
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                bool success = inventory.removeProduct(selectedProduct.ProductID);
            }
        }// delete PRODUCT
    }
}
