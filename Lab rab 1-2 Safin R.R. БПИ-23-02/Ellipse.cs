using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public class Ellipse : Figure
    {
        private double _semiMajor;
        private double _semiMinor;
        public double SemiMajor
        {
            get => _semiMajor;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Большая полуось должна быть положительным числом.");
                _semiMajor = value;
            }
        }
        public double SemiMinor
        {
            get => _semiMinor;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Малая полуось должна быть положительным числом.");
                _semiMinor = value;
            }
        }
        public Ellipse(string name, double semiMajor, double semiMinor) : base(name)
        {
            SemiMajor = semiMajor;
            SemiMinor = semiMinor;
        }
        public override double Area() => Math.PI * SemiMajor * SemiMinor;
        public override double Perimeter()
        {
            double a = SemiMajor, b = SemiMinor;
            return Math.PI * (3 * (a + b) - Math.Sqrt((3 * a + b) * (a + 3 * b)));
        }
    }
}