using System.Windows;
using System.Windows.Controls;

namespace Game
{
    public partial class Page1 : Page
    {
        // Costruttore della pagina
        public Page1()
        {
            InitializeComponent();

            // Quando si apre la pagina i bottoni delle difficoltà sono già attivi
            AbilitaDifficolta();
        }

        // Metodo che abilita i bottoni delle difficoltà
        private void AbilitaDifficolta()
        {
            btnFacile.IsEnabled = true;
            btnMedio.IsEnabled = true;
            btnMedioDifficile.IsEnabled = true;
            btnDifficile.IsEnabled = true;
        }

        // Metodo che apre la Page2 passando la difficoltà scelta
        private void AvviaGioco(string difficolta)
        {
            // Crea la nuova pagina del gioco
            Page2 paginaGioco = new Page2(difficolta);

            // Cambia pagina nella finestra principale
            Application.Current.MainWindow.Content = paginaGioco;
        }

        // ---------------- BOTTONI DIFFICOLTÀ ----------------

        private void btnFacile_Click(object sender, RoutedEventArgs e)
        {
            AvviaGioco("Facile");
        }

        private void btnMedio_Click(object sender, RoutedEventArgs e)
        {
            AvviaGioco("Medio");
        }

        private void btnMedioDifficile_Click(object sender, RoutedEventArgs e)
        {
            AvviaGioco("Medio-Difficile");
        }

        private void btnDifficile_Click(object sender, RoutedEventArgs e)
        {
            AvviaGioco("Difficile");
        }

        // Pulsante opzionale che ricorda di scegliere la difficoltà
        private void BtnAvvia_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Scegli una difficoltà premendo uno dei pulsanti.");
        }
    }
}