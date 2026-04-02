using System.Windows;
using TkTests;

namespace Gusakov_TK
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Цена за один километр, объявлена как константа
        private const double PricePerKm = 8.0;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Обработчик события клика по кнопке "Рассчитать"
        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем и парсим введенные значения: расстояние и количество человек
            if (double.TryParse(txtDistance.Text, out double distance) && int.TryParse(txtCount.Text, out int count))
            {
                // Определяем комфорт-класс на основе выбранной радио-кнопки
                string comfort = rbCoupe.IsChecked == true ? "купе" :
                                 rbSemiLux.IsChecked == true ? "полулюкс" :
                                 rbLux.IsChecked == true ? "люкс" : "плацкарт";

                // Вызываем расчет стоимости и выводим результат
                txtResult.Text = Calculator.Calculate(distance, count, comfort);
            }
            else
            {
                // Если ввод некорректный, показываем сообщение об ошибке
                MessageBox.Show("Пожалуйста, введите числа в поля 'Расстояние' и 'Количество'.", "Ошибка ввода");
            }
        }
    }
}