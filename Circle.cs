using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Assignment3._2._3
{
    internal class Circle
    {
        public double Radius { get; set; }

        public static double Area (double radius)
        {
            return Math.PI * Math.Pow(radius, 2);
        }

        public static double operator + (Circle circle1, Circle circle2)
        {
            return Area (circle1.Radius) + Area (circle2.Radius);
        }

        public static double operator - (Circle circle1, Circle circle2)
        {
            return Math.Abs(Area(circle1.Radius) - Area(circle2.Radius));
        }
    }
}
