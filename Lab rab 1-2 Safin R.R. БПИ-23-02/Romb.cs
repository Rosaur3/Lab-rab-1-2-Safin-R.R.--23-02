using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public class Romb : Figure
    {
        private double _diagonal1;
        private double _diagonal2;
        public double Diagonal1
        {
            get => _diagonal1;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Диагональ 1 должна быть положительным числом.");
                _diagonal1 = value;
            }
        }
        public double Diagonal2
        {
            get => _diagonal2;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Диагональ 2 должна быть положительным числом.");
                _diagonal2 = value;
            }
        }
        public Romb(string name, double diagonal1, double diagonal2) : base(name)
        {
            Diagonal1 = diagonal1;
            Diagonal2 = diagonal2;
        }
        public override double Area() => (Diagonal1 * Diagonal2) / 2;
        public override double Perimeter()
        {
            double side = Math.Sqrt(Math.Pow(Diagonal1 / 2, 2) + Math.Pow(Diagonal2 / 2, 2));
            return 4 * side;
        }
    }
}
