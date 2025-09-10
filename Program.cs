using Dz156;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace At_day__at_night
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Yellow;
            //1
            //Money m = new Money(10, 50);
            // m.addmoney(5, 75);
            //m.removeMoney(3, 20);
            //m.Show();

            //5
            //Course c = new Course("Math", 6);
            //Console.WriteLine(c.ToString());
            //OnlineCourse oc = new OnlineCourse("Informatics", 5, "Zoom", "Teams");
            //Console.WriteLine(oc.ToString());

            //6
            List<Product> products = new List<Product>();

            Electronics e = new Electronics { name = "Phone", Price = 10000 };
            Furniture f = new Furniture { name = "Table", Price = 5000 };

            products.Add(e);
            products.Add(f);

            foreach (var product in products)
            {
                Console.WriteLine($"Prodact: {product.name}, Скидка: {product.CalculateDiscount()}");
            }
        }
    }
}