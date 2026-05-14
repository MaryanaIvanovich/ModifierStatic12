using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModifierStatic12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*   Разработать статический класс для работы с окружностью. Класс должен содержать 3 метода:

                    метод, определяющий длину окружности по заданному радиусу;
                    метод, определяющий площадь круга по заданному радиусу;
                    метод, проверяющий принадлежность точки с координатами (x,y) кругу с радиусом r и координатами центра x0, y0.*/
            double r = 0, x = 0, y = 0, x0 = 0, y0 = 0;
            Console.WriteLine("Здравствуйте! \nПрограмма определяет длину окружности, \nплощадь круга и принадлежность точки к кругу.");
            Console.Write("Введите радиус: ");
            try
            {
                r = Convert.ToDouble(Console.ReadLine());
                if (r < 0)
                {
                    Console.WriteLine("Радиус не может быть отрицательным.");
                    Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
                    Console.ReadKey();
                    return;
                }
                Console.WriteLine("Отлично! Теперь введите координаты точки.");
                Console.Write("x = ");
                x = Convert.ToDouble(Console.ReadLine());
                Console.Write("y = ");
                y = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Отлично! Теперь введите координаты центра круга.");
                Console.Write("x0 = ");
                x0 = Convert.ToDouble(Console.ReadLine());
                Console.Write("y0 = ");
                y0 = Convert.ToDouble(Console.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
                Console.ReadKey();
                return;
            }
            double length = Circle.GetCircumference(r);
            double area = Circle.GetArea(r);
            string test = Circle.IsPointInCircle(x,y,x0,y0,r);
            Console.WriteLine("Замечательно!\nДлина окружности = {0:f2}\nПлощадь круга = {1:f2}", length, area);
            Console.WriteLine(test);
            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();
        }
    }
}
