using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz156
{
    abstract class Product2
    {
        public string name {get; set;}
        public int Price { get; set; }
        public abstract int CalculateDiscount();
    }
    class Electronics : Product2
    {
        public override int CalculateDiscount()
        {
            return Price - (Price * 20 / 100);
        }
    }
    class Furniture : Product2
    {
        public override int CalculateDiscount() 
        {
            return Price - (Price * 5 / 100);
        }
    }
}
