using System.Windows;
using System.Windows.Input;

namespace Ejercicios8
{
    public partial class Ejercicio5 : Window
    {
        public Ejercicio5()
        {
            InitializeComponent();
        }

        private void Click_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Evento Button.Click - Un evento de acción directa");
        }

        private void MouseEnter_MouseEnter(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Evento MouseEnter - Detecta cuando el ratón entra en el botón");
        }

        private void Boton_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Evento Button_MouseRightButtonDow - Un evento de clic específico con el botón derecho");
        }
    }
}
