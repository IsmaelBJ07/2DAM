using System.Windows;

namespace Ejercicios9
{
    public partial class Ejercicio3 : Window
    {
        public Ejercicio3()
        {
            InitializeComponent();
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Evento Button.Click del botón.");
        }

        private void Panel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Evento Button.Click recibido por el StackPanel mediante bubbling.");
        }
    }
}
