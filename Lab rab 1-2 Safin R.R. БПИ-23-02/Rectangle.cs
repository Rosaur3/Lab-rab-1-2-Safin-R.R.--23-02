using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public class Rectangle : Figure
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
            : base("Прямоугольник")
        {
            Width = width;
            Height = height;
        }

        public override double GetArea() => Width * Height;

        public override double GetPerimeter() => 2 * (Width + Height);

        public override void PrintInfo()
        {
            Console.WriteLine($"{Name}: ширина = {Width}, высота = {Height}");
        }
    }
}
