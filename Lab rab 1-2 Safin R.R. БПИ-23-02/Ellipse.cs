using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public class Ellipse : Figure
    {
        public double RadiusA { get; set; }
        public double RadiusB { get; set; }

        public Ellipse(double a, double b)
            : base("Эллипс")
        {
            RadiusA = a;
            RadiusB = b;
        }

        public override double GetArea() => Math.PI * RadiusA * RadiusB;

        public override double GetPerimeter()
        {
            double h = Math.Pow((RadiusA - RadiusB), 2) / Math.Pow((RadiusA + RadiusB), 2);
            return Math.PI * (RadiusA + RadiusB) * (1 + (3 * h) / (10 + Math.Sqrt(4 - 3 * h)));
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"{Name}: большая полуось = {RadiusA}, малая полуось = {RadiusB}");
        }
    }
}
