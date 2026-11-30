using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ejercicios9
{
    public partial class Ejercicio2 : Window
    {
        public Ejercicio2()
        {
            InitializeComponent();

            Grid grid = new Grid();
            Button boton = new Button();
            WrapPanel panel = new WrapPanel();

            boton.FontWeight = FontWeights.Bold;
            boton.Padding = new Thickness(12);

            TextBlock textoVerde = new TextBlock();
            textoVerde.Text = "Texto verde ";
            textoVerde.Foreground = Brushes.Green;

            TextBlock textoAzul = new TextBlock();
            textoAzul.Text = "texto azul ";
            textoAzul.Foreground = Brushes.Blue;

            TextBlock textoNormal = new TextBlock();
            textoNormal.Text = "texto normal";

            panel.Children.Add(textoVerde);
            panel.Children.Add(textoAzul);
            panel.Children.Add(textoNormal);
            boton.Content = panel;
            grid.Children.Add(boton);
            Content = grid;
        }
    }
}
