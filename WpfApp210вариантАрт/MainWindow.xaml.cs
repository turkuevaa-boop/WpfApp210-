using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace WpfApp210вариантАрт
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            double A, B, C, S;
            if (!ReadNumber(txtA.Text, out A) ||
                !ReadNumber(txtB.Text, out B) ||
                !ReadNumber(txtC.Text, out C) ||
                !ReadNumber(txtS.Text, out S))

                {
                    MessageBox.Show("Введите корректные числа больше нуля.");
                return;
            }
            double SA = A * S;
            double SB = B * S;
            double SC = C * S;
            txtResult.Text =
                "Стоимость поездки:\n" +
                "Фирма A: " + SA + "\n " +
                 "Фирма B: " + SB + "\n " +
                 "Фирма C: " + SC + "\n\n";

            if (A < B && A < C)
            {
                txtResult.Text += "Выбор A";
            }
            else
            {

                double K = (B + C) / A;
                txtResult.Text += "Коэффициент K =" + K;
            }
        }
        private bool ReadNumber(string value, out double number)
        {
            return double.TryParse(value.Replace(",", "."),
                NumberStyles.Float,
                CultureInfo.InvariantCulture, out number);
        }
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtS.Clear();
            txtResult.Text = "";
        }
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    }

