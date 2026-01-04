using System.Collections.Generic;
using Xamarin.Forms;

namespace numerospares
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Crear lista de números pares del 1 al 100 usando while
            List<string> pares = new List<string>();
            int i = 2;
            while (i <= 100)
            {
                pares.Add($"Número par: {i}");
                i += 2;
            }

            // Asignar la lista al ListView
            ParesList.ItemsSource = pares;
        }
    }
}

