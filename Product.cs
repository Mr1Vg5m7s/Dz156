using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz156
{
    abstract class Product
    {
        public string name {get; set;}
        public int Price { get; set; }
        public abstract int CalculateDiscount();
    }
    class Electronics : Product
    {
        public override int CalculateDiscount()
        {
            return Price - (Price * 20 / 100);
        }
    }
    class Furniture : Product
    {
        public override int CalculateDiscount() 
        {
            return Price - (Price * 5 / 100);
        }
    }
}
