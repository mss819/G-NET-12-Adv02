using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_Adv02
{
    internal class Processes
    {
        // Example of a search function using a Func delegate as a filter
        public List<Product_Model> SearchProduct(List<Product_Model> Products, Func<Product_Model, bool> filter)
        {
            List<Product_Model> catalogs = new();
            foreach (var item in Products)
            {
                if (filter(item))
                {
                    catalogs.Add(item);
                }
            }
            return catalogs;
        }

        public static bool IsElctronic(Product_Model product)
        {
            return product.Category == "Electronics";
        }
        public static bool Cheaper50(Product_Model product)
        {
            return product.Price < 50;
        }
        public static bool InStock(Product_Model product)
        {
            return product.stock > 0;
        }
        public static bool Under100(Product_Model product)
        {
            return product.Category == "Clothes" && product.Price < 100;
        }
        //-----------------------------------------------------------------------
        // Example of an action to print product details
        public void PrintReport(List<Product_Model> products, Action<Product_Model> action)
        {
            foreach (var item in products)
            {
                action(item);
            }
        }
        //-----------------------------------------------------------------------
        // Example of a function to transform product data
        public List<T> TransformProducts<T>(List<Product_Model> products, Func<Product_Model, T> transformer)
        {
            List<T> transformedProducts = new();
            foreach (var item in products)
            {
                transformedProducts.Add(transformer(item));
            }
            return transformedProducts;
        }

    }
}
