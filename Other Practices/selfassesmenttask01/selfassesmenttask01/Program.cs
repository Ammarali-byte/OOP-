using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace selfassesmenttask01
{
    class Product
    {
        public string name;
        public double price;
        public string category;
        public void taxcalculation ()
        {
            price += price * 0.01;
        }

    }
    class Customer
    {
        public string name;
        public string address;
        public string contact;
        List<Product> products = new List<Product>();
        public List<Product> getallproducts ()
        {
            return products;
        }
        public void addproducts(Product p)
        {
            products.Add(p);
        }
            
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
    }
}
