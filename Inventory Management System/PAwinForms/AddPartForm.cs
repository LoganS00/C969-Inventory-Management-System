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
    public partial class AddPartForm : Form
    {
        Inventory inventory = new Inventory();
        public AddPartForm()
        {
            InitializeComponent();
        }

        private void addPartCancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }// close on cancel button

        private void outsourcedButton_CheckedChanged(object sender, EventArgs e)
        {
            addPartChangeLabel.Text = "Company Name";
        }// change text to outsourced txt

        private void inHouseButton_CheckedChanged(object sender, EventArgs e)
        {
            addPartChangeLabel.Text = "Machine ID";
        }// change text to inhouse txt

        private void addPartSaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                //collects data
                int partID = Inventory.GetNextPartID();
                string name = addPartNameText.Text;
                decimal price = decimal.Parse(addPartPriceText.Text);
                int inStock = int.Parse(addPartInventoryText.Text);
                int min = int.Parse(addPartMinText.Text);
                int max = int.Parse(addPartMaxText.Text);



                //simple validation of data
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Name cannot be empty!");
                    return;
                }

                if (min > max)
                {
                    MessageBox.Show("Max can not be lower than Min");
                    return;
                }

                if (inStock < min || inStock > max)
                {
                    MessageBox.Show("Amount in inventory must be more than Min and less than Max");
                    return;
                }

                if (inHouseButton.Checked)// IF inhouse add
                {
                    int machineId = int.Parse(addPartChangeBox.Text);
                    Inhouse newPart = new Inhouse(partID, name, price, inStock, min, max, machineId);
                    inventory.addPart(newPart);
                }
                else if (outsourcedButton.Checked)// IF outsourced add
                {
                    string companyName = addPartChangeBox.Text;
                    Outsourced newPart = new Outsourced(partID, name, price, inStock, min, max, companyName);
                    inventory.addPart(newPart);
                }
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter valid numberic values");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }// save a part

        private void addPartIdText_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
    
           
