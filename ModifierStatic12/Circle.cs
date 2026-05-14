using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModifierStatic12
{
    static class Circle
    {
        public static double GetCircumference(double r)
        {
            return 2 * Math.PI * r;
        }
        public static double GetArea(double r)
        {
            return Math.PI * Math.Pow(r, 2);
        }
        public static string IsPointInCircle(double x, double y, double x0, double y0, double r)
        {
            double d = Math.Pow((x - x0), 2) + Math.Pow((y - y0), 2);
            if (d <= Math.Pow(r, 2)) 
            {
                return "Координаты точки принадлежат кругу";
            }
            return "Координаты точки НЕ принадлежат кругу";
        }
    }
}
