using System.Windows;
using System.Windows.Controls;

namespace Ejercicios8
{
    public partial class Ejercicio2 : Window
    {
        public Ejercicio2()
        {
            InitializeComponent();

            WrapPanel panel = new WrapPanel();

            for (int i = 1; i <= 5; i++)
            {
                Button boton = new Button();
                boton.Content = "Botón " + i;
                panel.Children.Add(boton);
            }

            Content = panel;
        }
    }
}
