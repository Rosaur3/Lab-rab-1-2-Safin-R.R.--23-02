using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_rab_1_2_Safin_R.R.БПИ_23_02
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FigureComboBox.SelectedIndex = 0;
        }

        private void FigureComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ParamsPanel.Children.Clear();
            string figure = (FigureComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            switch (figure)
            {
                case "Прямоугольник":
                    AddParam("Ширина:");
                    AddParam("Высота:");
                    break;

                case "Ромб":
                    AddParam("Сторона:");
                    AddParam("Высота:");
                    break;

                case "Эллипс":
                    AddParam("Большая полуось (a):");
                    AddParam("Малая полуось (b):");
                    break;
            }
        }

        private void AddParam(string label)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal};
            sp.Children.Add(new TextBlock { Text = label, Width = 150, VerticalAlignment = VerticalAlignment.Center });
            sp.Children.Add(new TextBox { Width = 100 });
            ParamsPanel.Children.Add(sp);
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            string figure = (FigureComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            try
            {
                Figure fig = null;

                if (figure == "Прямоугольник")
                {
                    double width = GetParamValue(0);
                    double height = GetParamValue(1);
                    fig = new Rectangle(width, height);
                }
                else if (figure == "Ромб")
                {
                    double side = GetParamValue(0);
                    double height = GetParamValue(1);
                    fig = new Romb(side, height);
                }
                else if (figure == "Эллипс")
                {
                    double a = GetParamValue(0);
                    double b = GetParamValue(1);
                    fig = new Ellipse(a, b);
                }

                if (fig != null)
                {
                    ResultTextBlock.Text =
                        $"{fig.Name}\n" +
                        $"Площадь = {fig.GetArea():F2}\n" +
                        $"Периметр = {fig.GetPerimeter():F2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private double GetParamValue(int index)
        {
            if (index < ParamsPanel.Children.Count)
            {
                StackPanel sp = ParamsPanel.Children[index] as StackPanel;
                TextBox tb = sp.Children[1] as TextBox;
                if (double.TryParse(tb.Text, out double value) && value > 0)
                    return value;
            }
            throw new Exception("Некорректные параметры");
        }
    }
}
