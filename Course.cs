using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dz156
{
    class Course
    {
        protected string name;
        protected int duration;
        public Course(string n, int d)
        {
            name = n;
            duration = d;
        }
        public override string ToString()
        {
            return $"Course: {name}, {duration}";
        }
    }

    class OnlineCourse : Course
    {
        string platform;
        string aplication;
        public OnlineCourse(string n, int d, string p, string a) : base(n, d)
        {
            platform = p;
            aplication = a;
        }
        public override string ToString()
        {
            return $"Onl Course: {name}, {duration}, {platform}, {aplication}";
        }
    }

}
