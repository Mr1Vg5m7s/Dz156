using Dz156;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz156
{
    class Money
    {
        int money;
        int kopecks;
        public Money(int money, int kopecks)
        {
            this.money = money;
            this.kopecks = kopecks;
        }

        public void addmoney(int money, int kopecks)
        {
            this.money += money;
            this.kopecks += kopecks;
        }
        public void removeMoney(int money, int kopecks)
        {
            this.money -= money;
            this.kopecks -= kopecks;
        }
        public void Show()
        {
            Console.WriteLine($"{money}.{kopecks}");
        }
    }

    ///////////////
    class Product : Money
    {
        public string Name { get; set; }
        public Money Price { get; set; }

        public Product(int money, int kopecks, string name, Money price): base(money, kopecks)
        {
            Name = name;
            Price = price;
        }

        public void RedukePrice(int money, int kopecks)
        {
            Price.removeMoney(money, kopecks);
        }


        public new void Show()
        {
            Console.Write($"{Name}: ");
            Price.Show();
        }
    }
}