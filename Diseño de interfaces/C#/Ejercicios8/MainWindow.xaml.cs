using System.Windows;

namespace Ejercicios8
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
    }
}
