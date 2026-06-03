using Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
/**********************************/

namespace Game
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Finestra a tutto schermo
            this.WindowState = WindowState.Maximized;
        }

        private void BtnRegole_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "REGOLE DEL GIOCO:\n\n" +
                "- Osserva la sequenza di colori\n" +
                "- Ripetila senza sbagliare\n" +
                "- Hai 8 secondi per pensare\n" +
                "- 10 colori giusti per vincere\n",
                "Regole"
            );
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            Page1 paginaSetup = new Page1();
            this.Content = paginaSetup;
        }
    }
}
