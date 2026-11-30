using System.Windows;

namespace Ejercicios9
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Ejercicio1_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio1().ShowDialog();
        }

        private void Ejercicio2_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio2().ShowDialog();
        }

        private void Ejercicio3_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio3().ShowDialog();
        }

        private void Ejercicio4_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio4().ShowDialog();
        }

        private void Ejercicio5_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio5().ShowDialog();
        }

        private void Ejercicio6_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio6().ShowDialog();
        }

        private void Ejercicio7SinCapturar_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio7SinCapturar().ShowDialog();
        }

        private void Ejercicio7Capturada_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio7Capturada().ShowDialog();
        }

        private void Ejercicio8_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio8().ShowDialog();
        }

        private void Ejercicio9_Click(object sender, RoutedEventArgs e)
        {
            new Ejercicio9().ShowDialog();
        }
    }
}
