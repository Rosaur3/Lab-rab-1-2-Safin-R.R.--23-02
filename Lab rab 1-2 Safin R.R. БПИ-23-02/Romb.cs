using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public class Romb : Figure
    {
        public double Side { get; set; }
        public double Height { get; set; }

        public Romb(double side, double height)
            : base("Ромб")
        {
            Side = side;
            Height = height;
        }

        public override double GetArea() => Side * Height;

        public override double GetPerimeter() => 4 * Side;
    }
}
