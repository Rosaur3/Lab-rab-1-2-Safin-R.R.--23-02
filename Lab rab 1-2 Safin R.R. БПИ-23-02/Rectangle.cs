using System;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public class Rectangle : Figure
    {
        private double _width;
        private double _height;

        public double Width
        {
            get => _width;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ширина должна быть положительным числом.");
                _width = value;
            }
        }

        public double Height
        {
            get => _height;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота должна быть положительным числом.");
                _height = value;
            }
        }

        public Rectangle(string name, double width, double height) : base(name)
        {
            Width = width;
            Height = height;
        }

        public override double Area() => Width * Height;
        public override double Perimeter() => 2 * (Width + Height);
    }
}
