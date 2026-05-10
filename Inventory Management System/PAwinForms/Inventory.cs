using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAwinForms
{
    internal class Inventory
    {
        public static BindingList<Product> Products { get; set; } = new BindingList<Product>();
        public static BindingList<Part> AllParts { get; set; } = new BindingList<Part>();

        private static int nextPartID = 1;
        private static int nextProductID = 1;

        public static int GetNextPartID() // auot increment
        {
            if (AllParts.Count == 0)
                return 1;
            return AllParts.Max(p => p.PartID) + 1;
        }

        public static int GetNextProductID() // auto increment
        {
           if (Products.Count == 0)
                return 1;
            return Products.Max(p => p.ProductID) + 1;
        }

        public void addProduct(Product product)
        {
            //checking if the product addition is empty
            if (product != null)
            {
                Products.Add(product);
            }
            
        }
        public bool removeProduct(int productId)
        {
            foreach (Product product in Products)
            {
                if (product.ProductID == productId)
                {
                    Products.Remove(product);
                    return true;
                }
            }
            return false;
        }// For the main Form
        public Product lookupProduct(int productId)
        {
            return Products.FirstOrDefault(p => p.ProductID == productId);
        }

        public void updateProduct(int productId, Product newProduct)
        {
            for (int i = 0; i < Products.Count; i++)
            {
                if (Products[i].ProductID == productId)
                {
                    Products[i] = newProduct;
                    return;
                }
            }
        }

        public void addPart(Part part)
        {
            if (part != null) 
            { 
                AllParts.Add(part);
            }
        }

        public bool deletePart(Part part)
        {
            foreach (Part parts in AllParts)
            {
                if (parts.PartID == part.PartID)
                {
                    AllParts.Remove(parts);
                    return true;
                }
            }
            return false;
        }// For the main FOrm

        public Part lookupPart(int partId)
        {
            return AllParts.FirstOrDefault(p => p.PartID == partId);
        }

        public void updatePart(int partId, Part newpart)
        {
           for (int i = 0;i < AllParts.Count;i++)
            {
                if (AllParts[i].PartID == partId)
                {
                    AllParts[i] =newpart;
                    return;
                }
            } 
        }

            
    }
}
