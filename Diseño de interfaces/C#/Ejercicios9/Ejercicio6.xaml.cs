using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace Ejercicios9
{
    public partial class Ejercicio6 : Window
    {
        public Ejercicio6()
        {
            InitializeComponent();
        }

        private void Hiperenlace_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        }
    }
}
