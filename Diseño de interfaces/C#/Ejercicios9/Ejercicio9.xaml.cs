using System.Windows;

namespace Ejercicios9
{
    public partial class Ejercicio9 : Window
    {
        public Ejercicio9()
        {
            InitializeComponent();
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Puedes contactar con nosotros en contacto@ejemplo.com");
        }
    }
}
