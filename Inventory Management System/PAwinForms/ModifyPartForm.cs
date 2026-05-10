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
    public partial class ModifyPartForm : Form
    {
        private Part selectedPart; // variable to hold the selected PART
        Inventory inventory = new Inventory();


        
        public ModifyPartForm(Part part)
        {
            InitializeComponent();
            selectedPart = part;
            LoadSelectedPart();
        }
        private void LoadSelectedPart()
        {
            modifyPartIdBox.Text = selectedPart.PartID.ToString();
            modifyPartNameBox.Text = selectedPart.Name.ToString();
            modifyPartPriceBox.Text = selectedPart.Price.ToString();
            modifyPartInventoryBox.Text = selectedPart.InStock.ToString();
            modifyPartMaxBox.Text = selectedPart.Max.ToString();
            modifyPartMinBox.Text = selectedPart.Min.ToString();

            if (selectedPart is Inhouse inhousePart)
            {
                modifyPartInHouseButton.Checked = true;
                modifyPartChangeBox.Text = inhousePart.MachineID.ToString();
            }
            else if (selectedPart is Outsourced outsourcedPart)
            {
                modifyPartOutsourcedButton.Checked = true;
                modifyPartChangeBox.Text = outsourcedPart.CompanyName;
            }
        }

        private void modifyPartCancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void modifyPartInHouseButton_CheckedChanged(object sender, EventArgs e)
        {
            modifyPartChangeLabel.Text = "Machine ID";
        }// Switch radio button to in-house

        private void modifyPartOutsourcedButton_CheckedChanged(object sender, EventArgs e)
        {
            modifyPartChangeLabel.Text = "Company Name";
        }// Switch radio button to outsourced

        private void modifyPartSaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                int partID = int.Parse(modifyPartIdBox.Text);
                string name = modifyPartNameBox.Text;
                decimal price = decimal.Parse(modifyPartPriceBox.Text);
                int instock = int.Parse(modifyPartInventoryBox.Text);
                int min = int.Parse(modifyPartMinBox.Text);
                int max = int.Parse(modifyPartMaxBox.Text);

                if (min > max)
                {
                    MessageBox.Show("Min needs to be greater than Max");
                    return;
                }

                if (instock < min || instock > max)
                {
                    MessageBox.Show("Inventory amount must be between min and max");
                    return;
                }
                Part newPart;

                if (modifyPartInHouseButton.Checked)
                {
                    int machineId = int.Parse(modifyPartChangeBox.Text);
                    newPart = new Inhouse(partID, name, price, instock, min, max, machineId);
                }

                else
                {
                    string companyName = modifyPartChangeBox.Text;
                    newPart = new Outsourced(partID, companyName, price, instock, min, max, companyName);
                }

                inventory.updatePart(partID, newPart);
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid number values");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
            }// save cahnges
        

    }
}
