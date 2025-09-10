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
}
///////////////
  
