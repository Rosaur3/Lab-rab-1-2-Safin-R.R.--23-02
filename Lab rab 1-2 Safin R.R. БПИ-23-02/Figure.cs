using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public abstract class Figure : InterShape
    {
        public string Name { get; set; }

        protected Figure(string name)
        {
            Name = name;
            Console.WriteLine($"Создана фигура: {Name}");
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Фигура: {Name}");
        }

        public abstract double GetArea();
        public abstract double GetPerimeter();
    }
}
