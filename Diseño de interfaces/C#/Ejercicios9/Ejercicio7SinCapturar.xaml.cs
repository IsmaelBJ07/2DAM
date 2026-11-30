using System.Windows;

namespace Ejercicios9
{
    public partial class Ejercicio7SinCapturar : Window
    {
        public Ejercicio7SinCapturar()
        {
            InitializeComponent();
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            int[] numeros = new int[1];
            numeros[2] = 10;
        }
    }
}
