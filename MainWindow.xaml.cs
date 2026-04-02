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

namespace Gusakov_TK
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const double PricePerKm = 8.0;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtDistance.Text, out double distance) && int.TryParse(txtCount.Text, out int count))
            {
                double multiplier = 1.0;
                if (rbCoupe.IsChecked == true) multiplier = 1.1;
                else if (rbSemiLux.IsChecked == true) multiplier = 1.2;
                else if (rbLux.IsChecked == true) multiplier = 1.3;
                double total = distance * count * PricePerKm * multiplier;
                txtResult.Text = $"{total:F2} руб.";
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите числа в поля 'Расстояние' и 'Количество'.", "Ошибка ввода");
            }
        }
    }
}
