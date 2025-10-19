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
        private bool isDarkTheme = false; // текущее состояние темы
        public Rectangle Rectangle { get; set; }
        public Romb Rhombus { get; set; }
        public Ellipse Ellipse { get; set; }

        private TextBox widthTextBox, heightTextBox;
        private TextBox diagonal1TextBox, diagonal2TextBox;
        private TextBox semiMajorTextBox, semiMinorTextBox;

        public MainWindow()
        {
            InitializeComponent();
            FigureComboBox.SelectedIndex = 0;
        }

        private void FigureComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ParamsPanel.Children.Clear();

            string selectedFigure = ((ComboBoxItem)FigureComboBox.SelectedItem)?.Content.ToString();
            switch (selectedFigure)
            {
                case "Прямоугольник":
                    AddParameterField("Ширина:", ref widthTextBox);
                    AddParameterField("Высота:", ref heightTextBox);
                    break;
                case "Ромб":
                    AddParameterField("Диагональ 1:", ref diagonal1TextBox);
                    AddParameterField("Диагональ 2:", ref diagonal2TextBox);
                    break;
                case "Эллипс":
                    AddParameterField("Большая полуось:", ref semiMajorTextBox);
                    AddParameterField("Малая полуось:", ref semiMinorTextBox);
                    break;
            }
        }

        private void AddParameterField(string label, ref TextBox textBox)
        {
            var stackPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 5) };
            stackPanel.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Width = 120 });
            textBox = new TextBox { Width = 100 };
            stackPanel.Children.Add(textBox);
            ParamsPanel.Children.Add(stackPanel);
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selectedFigure = ((ComboBoxItem)FigureComboBox.SelectedItem)?.Content.ToString();
                Figure figure = null;

                switch (selectedFigure)
                {
                    case "Прямоугольник":
                        double width = ParseDouble(widthTextBox?.Text, "Ширина");
                        double height = ParseDouble(heightTextBox?.Text, "Высота");
                        Rectangle = new Rectangle("Прямоугольник", width, height); // Установка свойства
                        figure = Rectangle;
                        break;
                    case "Ромб":
                        double d1 = ParseDouble(diagonal1TextBox?.Text, "Диагональ 1");
                        double d2 = ParseDouble(diagonal2TextBox?.Text, "Диагональ 2");
                        Rhombus = new Romb("Ромб", d1, d2); // Установка свойства
                        figure = Rhombus;
                        break;
                    case "Эллипс":
                        double a = ParseDouble(semiMajorTextBox?.Text, "Большая полуось");
                        double b = ParseDouble(semiMinorTextBox?.Text, "Малая полуось");
                        Ellipse = new Ellipse("Эллипс", a, b); // Установка свойства
                        figure = Ellipse;
                        break;
                    default:
                        ResultTextBlock.Text = "Выберите фигуру.";
                        return;
                }

                ResultTextBlock.Text = $"{figure.Name}:\n" +
                                       $"Площадь: {figure.Area():F2}\n" +
                                       $"Периметр: {figure.Perimeter():F2}";
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private double ParseDouble(string text, string paramName)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException($"{paramName} не может быть пустой.");
            if (!double.TryParse(text, out double value))
                throw new ArgumentException($"{paramName} должна быть числом.");
            if (value <= 0)
                throw new ArgumentException($"{paramName} должна быть положительным числом.");
            return value;
        }

        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            if (!isDarkTheme)
            {
                // Тёмная тема
                this.Background = new SolidColorBrush(Color.FromRgb(45, 45, 48));
                SetControlsTheme(this, Colors.LimeGreen, Color.FromRgb(30, 30, 30)); // белый текст, серый фон контролов
            }
            else
            {
                // Светлая тема
                this.Background = new SolidColorBrush(Colors.WhiteSmoke);
                SetControlsTheme(this, Colors.Black, Colors.White);
            }

            isDarkTheme = !isDarkTheme; // переключаем флаг
        }

        private void SetControlsTheme(DependencyObject parent, Color foreground, Color background)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(parent))
            {
                if (child is Control control)
                {
                    control.Foreground = new SolidColorBrush(foreground);
                    control.Background = new SolidColorBrush(background);
                    control.BorderBrush = new SolidColorBrush(foreground);
                }

                if (child is Panel panel)
                {
                    panel.Background = new SolidColorBrush(background);
                }

                if (child is TextBlock textBlock)
                {
                    textBlock.Foreground = new SolidColorBrush(foreground);
                }

                if (child is Border border)
                {
                    border.Background = new SolidColorBrush(background);
                    border.BorderBrush = new SolidColorBrush(foreground);
                }

                if (child is ComboBox combo)
                {
                    combo.Foreground = new SolidColorBrush(foreground);
                    combo.Background = new SolidColorBrush(background);
                }

                if (child is Window window)
                {
                    window.Background = new SolidColorBrush(background);
                }

                // Рекурсивный обход
                if (child is DependencyObject dep)
                    SetControlsTheme(dep, foreground, background);
            }
        }
    }
}