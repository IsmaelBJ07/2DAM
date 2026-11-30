using System;
using System.Windows;

namespace Ejercicios9
{
    public partial class Ejercicio7Capturada : Window
    {
        public Ejercicio7Capturada()
        {
            InitializeComponent();
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] numeros = new int[1];
                numeros[2] = 10;
            }
            catch (IndexOutOfRangeException)
            {
                MessageBox.Show("Se ha capturado la excepción: índice fuera del array.");
            }
        }
    }
}
