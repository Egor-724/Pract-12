using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Практическая_12
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Устанавливаем дату
            StatusDate.Text = DateTime.Now.ToShortDateString();
        }

        // КОНТЕКСТНОЕ МЕНЮ 
        private void ContextMenu_Opening(object sender, ContextMenuEventArgs e)
        {
            ContextMenu menu = new ContextMenu();
            MenuItem clear = new MenuItem { Header = "Очистить" };
            clear.Click += (s, ev) =>
            {
                if (sender is GroupBox box)
                {
                    foreach (var c in ((StackPanel)box.Content).Children)
                    {
                        if (c is TextBox tb && !tb.IsReadOnly)
                            tb.Clear();
                    }
                }
            };
            menu.Items.Add(clear);
            ((GroupBox)sender).ContextMenu = menu;
        }

        // МЕНЮ ФАЙЛ – ВЫХОД 
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        //МЕНЮ О ПРОГРАММЕ 
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая 12 Анисимов Егор\nДаны катеты прямоугольного треугольника a и b. Найти его гипотенузу c и\r\nпериметр P.\r\n• Дано целое число, большее 999. Используя одну операцию деления нацело и одну\r\nоперацию взятия остатка от деления, найти цифру, соответствующую разряду\r\nсотен в записи этого числа.");
        }

        //  ВКЛАДКИ – ОБНОВЛЕНИЕ СТАТУСА 
        private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StatusTask.Text = Tabs.SelectedIndex == 0 ? "Задача 1" : "Задача 2";
        }
        //  ЗАДАЧА 1 — ТРЕУГОЛЬНИК 
        private void CalcTriangle_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_A.Text) ||string.IsNullOrWhiteSpace(tb_B.Text))
            {
                MessageBox.Show("Введите исходные данные!", "Ошибка");
                return;
            }

            if (!double.TryParse(tb_A.Text, out double a) ||
                !double.TryParse(tb_B.Text, out double b))
            {
                MessageBox.Show("Введите корректные числовые значения A и B!", "Ошибка");
                return;
            }

            double c = Math.Sqrt(a * a + b * b);
            double p = a + b + c;

            tb_C.Text = c.ToString("F3");
            tb_P.Text = p.ToString("F3");
            tb_A.Focus();
        }

        private void ClearTriangle(object sender, TextChangedEventArgs e)
        {
            tb_C.Clear();
            tb_P.Clear();
        }
        // ЗАДАЧА 2 — СОТНИ 
        private void CalcHundreds_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_Num.Text))
            {
                MessageBox.Show("Введите число!", "Ошибка");
                return;
            }

            if (!int.TryParse(tb_Num.Text, out int n))
            {
                MessageBox.Show("Введите корректное целое число!", "Ошибка");
                return;
            }

            if (n <= 999)
            {
                MessageBox.Show("Число должно быть больше 999!", "Ошибка");
                return;
            }

            int hundreds = (n / 100) % 10;
            tb_Hundreds.Text = hundreds.ToString();

            tb_Num.Focus();
        }

        private void ClearHundreds(object sender, TextChangedEventArgs e)
        {
            tb_Hundreds.Clear();
        }
    }
}
        
    
