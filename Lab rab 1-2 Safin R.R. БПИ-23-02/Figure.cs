using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public abstract class Figure
    {
        public string Name { get; set; }
        protected Figure(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя фигуры не может быть пустым.");
            Name = name;
        }
        public abstract double Area();
        public abstract double Perimeter();
    }
}
