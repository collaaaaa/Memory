using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Game
{
    public partial class Page2 : Page
    {
        DispatcherTimer timerSequenza;
        DispatcherTimer timerPensiero;
        DispatcherTimer timerEsito;

        string difficolta;

        int tempoIlluminazione = 1000;
        int tempoRimanente = 8;

        List<Button> sequenza = new List<Button>();

        int lunghezzaAttuale = 2;
        int indiceMostra = 0;
        int indiceUtente = 0;

        Random rnd = new Random();
        bool partitaTerminata = false;

        // Colore base dei pulsanti quando nessun tasto e acceso.
        readonly Brush brushSpento = new SolidColorBrush(Color.FromRgb(30, 33, 44));

        readonly string percorsoFotoVittoria =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fotoVittoria.jpeg");

        readonly string percorsoGifSconfitta =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "videoPerdente.gif");

        public Page2(string diff)
        {
            InitializeComponent();

            Application.Current.MainWindow.WindowState = WindowState.Maximized;
            Application.Current.MainWindow.WindowStyle = WindowStyle.None;
            Application.Current.MainWindow.ResizeMode = ResizeMode.NoResize;

            difficolta = diff;

            txtDifficolta.Text = difficolta;

            // Ogni bottone riceve i suoi effetti per poter essere animato senza errori.
            PreparaEffettiBottoni();
            ImpostaDifficolta();
            ImpostaBottoniNeri();
            GeneraSequenza();

            AbilitaBottoni(false);
        }

        // ---------------- DIFFICOLTA ----------------

        private void ImpostaDifficolta()
        {
            if (difficolta == "Facile")
                tempoIlluminazione = 1200;

            else if (difficolta == "Medio")
                tempoIlluminazione = 900;

            else if (difficolta == "Medio-Difficile")
                tempoIlluminazione = 600;

            else if (difficolta == "Difficile")
                tempoIlluminazione = 300;
        }

        // ---------------- GENERA SEQUENZA ----------------

        private void GeneraSequenza()
        {
            Button[] bottoni = OttieniBottoniGioco();

            sequenza.Clear();

            for (int i = 0; i < 10; i++)
            {
                sequenza.Add(bottoni[rnd.Next(bottoni.Length)]);
            }
        }

        // ---------------- BOTTONI DI GIOCO ----------------

        // Raccoglie i nove pulsanti per applicare gli stessi effetti visivi.
        private Button[] OttieniBottoniGioco()
        {
            return new[]
            {
                BTN_rosso, BTN_verde, BTN_rosa,
                BTN_azzurro, BTN_viola, BTN_giallo,
                BTN_acqua, BTN_grigio, BTN_arancione
            };
        }

        private void AbilitaBottoni(bool stato)
        {
            foreach (Button bottone in OttieniBottoniGioco())
            {
                bottone.IsHitTestVisible = stato;
                bottone.IsEnabled = stato;
            }
        }

        private void ImpostaBottoniNeri()
        {
            foreach (Button bottone in OttieniBottoniGioco())
            {
                bottone.Background = brushSpento;
                bottone.BorderBrush = new SolidColorBrush(Color.FromArgb(133, 255, 255, 255));
            }
        }

        // Crea transform ed ombra separati per ogni bottone della griglia.
        private void PreparaEffettiBottoni()
        {
            foreach (Button bottone in OttieniBottoniGioco())
            {
                bottone.RenderTransform = new ScaleTransform(1, 1);
                bottone.Effect = new DropShadowEffect
                {
                    BlurRadius = 16,
                    ShadowDepth = 0,
                    Color = Color.FromRgb(18, 23, 34),
                    Opacity = 0.75
                };
            }
        }

        // ---------------- START ----------------

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            btnStart.IsEnabled = false;

            MessageBox.Show(
                "REGOLE DEL GIOCO:\n\n" +
                "Memorizza la sequenza di colori che si accende.\n" +
                "Ripetila cliccando i bottoni nello stesso ordine.\n" +
                "Hai 8 secondi per pensare.\n\n" +
                "Buona fortuna!"
            );

            AvviaSequenza();
        }

        // ---------------- MOSTRA SEQUENZA ----------------

        private void AvviaSequenza()
        {
            indiceMostra = 0;
            indiceUtente = 0;

            AbilitaBottoni(false);

            timerSequenza = new DispatcherTimer();
            timerSequenza.Interval = TimeSpan.FromMilliseconds(tempoIlluminazione);
            timerSequenza.Tick += MostraSequenza;
            timerSequenza.Start();
        }

        private void MostraSequenza(object sender, EventArgs e)
        {
            if (indiceMostra >= lunghezzaAttuale)
            {
                timerSequenza.Stop();

                AbilitaBottoni(true);

                AvviaTimerPensiero();

                return;
            }

            IlluminaBottone(sequenza[indiceMostra]);

            indiceMostra++;
        }

        // ---------------- ILLUMINAZIONE ----------------

        private void IlluminaBottone(Button btn)
        {
            Brush coloreAttivo = ColoreOriginale(btn.Name);

            btn.Background = coloreAttivo;
            btn.BorderBrush = new SolidColorBrush(OttieniColoreDaBrush(coloreAttivo));

            // Piccola animazione di glow e zoom quando il tasto si accende.
            AnimaAccensione(btn, OttieniColoreDaBrush(coloreAttivo));

            DispatcherTimer timerSpegnimento = new DispatcherTimer();
            timerSpegnimento.Interval = TimeSpan.FromMilliseconds(tempoIlluminazione / 2);
            timerSpegnimento.Tick += SpegniBottone;
            timerSpegnimento.Tag = btn;
            timerSpegnimento.Start();
        }

        private void SpegniBottone(object sender, EventArgs e)
        {
            DispatcherTimer t = sender as DispatcherTimer;
            Button btn = t.Tag as Button;

            btn.Background = brushSpento;

            // Riporta il tasto al look neutro dopo il lampo.
            AnimaSpegnimento(btn);

            t.Stop();
        }

        // ---------------- EFFETTI VISIVI ----------------

        // Applica un leggero zoom e un bagliore del colore acceso.
        private void AnimaAccensione(Button btn, Color colore)
        {
            ScaleTransform scala = btn.RenderTransform as ScaleTransform;

            if (scala != null)
            {
                DoubleAnimation zoom = new DoubleAnimation(1.08, TimeSpan.FromMilliseconds(120));
                zoom.AutoReverse = false;
                zoom.EasingFunction = new QuadraticEase();

                scala.BeginAnimation(ScaleTransform.ScaleXProperty, zoom);
                scala.BeginAnimation(ScaleTransform.ScaleYProperty, zoom);
            }

            DropShadowEffect ombra = btn.Effect as DropShadowEffect;

            if (ombra != null)
            {
                ombra.Color = colore;
                ombra.BeginAnimation(DropShadowEffect.BlurRadiusProperty,
                    new DoubleAnimation(30, TimeSpan.FromMilliseconds(120)));
                ombra.BeginAnimation(DropShadowEffect.OpacityProperty,
                    new DoubleAnimation(0.95, TimeSpan.FromMilliseconds(120)));
            }
        }

        // Riduce glow e zoom per tornare al riposo.
        private void AnimaSpegnimento(Button btn)
        {
            btn.BorderBrush = new SolidColorBrush(Color.FromArgb(133, 255, 255, 255));

            ScaleTransform scala = btn.RenderTransform as ScaleTransform;

            if (scala != null)
            {
                DoubleAnimation ritorno = new DoubleAnimation(1, TimeSpan.FromMilliseconds(160));
                ritorno.EasingFunction = new QuadraticEase();

                scala.BeginAnimation(ScaleTransform.ScaleXProperty, ritorno);
                scala.BeginAnimation(ScaleTransform.ScaleYProperty, ritorno);
            }

            DropShadowEffect ombra = btn.Effect as DropShadowEffect;

            if (ombra != null)
            {
                ombra.Color = Color.FromRgb(18, 23, 34);
                ombra.BeginAnimation(DropShadowEffect.BlurRadiusProperty,
                    new DoubleAnimation(16, TimeSpan.FromMilliseconds(160)));
                ombra.BeginAnimation(DropShadowEffect.OpacityProperty,
                    new DoubleAnimation(0.75, TimeSpan.FromMilliseconds(160)));
            }
        }

        private Color OttieniColoreDaBrush(Brush brush)
        {
            SolidColorBrush brushColore = brush as SolidColorBrush;

            if (brushColore != null)
                return brushColore.Color;

            return Colors.White;
        }

        // ---------------- COLORI ----------------

        private Brush ColoreOriginale(string nome)
        {
            if (nome == "BTN_rosso") return new SolidColorBrush(Color.FromRgb(244, 79, 90));
            if (nome == "BTN_verde") return new SolidColorBrush(Color.FromRgb(83, 214, 142));
            if (nome == "BTN_azzurro") return new SolidColorBrush(Color.FromRgb(93, 197, 255));
            if (nome == "BTN_viola") return new SolidColorBrush(Color.FromRgb(167, 102, 255));
            if (nome == "BTN_rosa") return new SolidColorBrush(Color.FromRgb(255, 110, 190));
            if (nome == "BTN_giallo") return new SolidColorBrush(Color.FromRgb(255, 204, 74));
            if (nome == "BTN_acqua") return new SolidColorBrush(Color.FromRgb(59, 223, 208));
            if (nome == "BTN_grigio") return new SolidColorBrush(Color.FromRgb(176, 188, 201));
            if (nome == "BTN_arancione") return new SolidColorBrush(Color.FromRgb(255, 151, 72));

            return Brushes.White;
        }

        // ---------------- TIMER ----------------

        private void AvviaTimerPensiero()
        {
            tempoRimanente = 8;

            txtTimer.Text = tempoRimanente.ToString();

            timerPensiero = new DispatcherTimer();
            timerPensiero.Interval = TimeSpan.FromSeconds(1);
            timerPensiero.Tick += Timer_Tick;
            timerPensiero.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            tempoRimanente--;
            txtTimer.Text = tempoRimanente.ToString();

            if (tempoRimanente <= 0)
            {
                MostraEsitoSconfitta();
            }
        }

        // ---------------- CLICK UTENTE ----------------

        private void Colore_Click(object sender, RoutedEventArgs e)
        {
            if (partitaTerminata || !BTN_rosso.IsHitTestVisible)
                return;

            Button premuto = sender as Button;

            if (premuto == sequenza[indiceUtente])
            {
                indiceUtente++;

                if (indiceUtente == lunghezzaAttuale)
                {
                    if (timerPensiero != null)
                        timerPensiero.Stop();

                    if (lunghezzaAttuale == 10)
                    {
                        MostraEsitoVittoria();
                        return;
                    }

                    lunghezzaAttuale++;

                    MessageBox.Show(
                        "Bravo!\n" +
                        "Hai ricordato una sequenza di " +
                        (lunghezzaAttuale - 1) +
                        " colori!"
                    );

                    AvviaSequenza();
                }
            }
            else
            {
                MostraEsitoSconfitta();
            }
        }

        // ---------------- ESITO FINALE ----------------

        private void MostraEsitoVittoria()
        {
            MostraEsitoFinale(percorsoFotoVittoria, true, 5);
        }

        private void MostraEsitoSconfitta()
        {
            MostraEsitoFinale(percorsoGifSconfitta, false, 6);
        }

        private void MostraEsitoFinale(string percorsoFile, bool vittoria, int durataSecondi)
        {
            if (partitaTerminata)
                return;

            partitaTerminata = true;

            FermaTimerDiGioco();
            AbilitaBottoni(false);

            btnStart.IsEnabled = false;
            btnStop.IsEnabled = false;
            layoutGioco.IsEnabled = false;

            overlayEsito.Visibility = Visibility.Visible;

            if (!File.Exists(percorsoFile))
            {
                MessageBox.Show(vittoria ? "Hai vinto!" : "Hai perso!");
                TornaAllaPage1();
                return;
            }

            if (vittoria)
                MostraImmagineFinale(percorsoFile);
            else
                MostraGifFinale(percorsoFile);

            AvviaTimerEsito(durataSecondi);
        }

        private void MostraImmagineFinale(string percorsoFile)
        {
            FermaAnimazioneEsito();
            imgEsito.Source = CaricaBitmap(percorsoFile);
        }

        private void MostraGifFinale(string percorsoFile)
        {
            FermaAnimazioneEsito();

            GifBitmapDecoder decoder = new GifBitmapDecoder(
                new Uri(percorsoFile, UriKind.Absolute),
                BitmapCreateOptions.PreservePixelFormat,
                BitmapCacheOption.OnLoad
            );

            if (decoder.Frames.Count == 0)
                return;

            ObjectAnimationUsingKeyFrames animazione = new ObjectAnimationUsingKeyFrames();
            TimeSpan tempoTotale = TimeSpan.Zero;

            foreach (BitmapFrame frame in decoder.Frames)
            {
                if (frame.CanFreeze)
                    frame.Freeze();

                animazione.KeyFrames.Add(
                    new DiscreteObjectKeyFrame(frame, KeyTime.FromTimeSpan(tempoTotale))
                );

                tempoTotale += OttieniDurataFrame(frame);
            }

            if (tempoTotale == TimeSpan.Zero)
                tempoTotale = TimeSpan.FromMilliseconds(100);

            animazione.Duration = new Duration(tempoTotale);
            animazione.RepeatBehavior = RepeatBehavior.Forever;

            imgEsito.Source = decoder.Frames[0];
            imgEsito.BeginAnimation(Image.SourceProperty, animazione);
        }

        private TimeSpan OttieniDurataFrame(BitmapFrame frame)
        {
            BitmapMetadata metadata = frame.Metadata as BitmapMetadata;

            if (metadata != null && metadata.ContainsQuery("/grctlext/Delay"))
            {
                object valoreDelay = metadata.GetQuery("/grctlext/Delay");

                if (valoreDelay is ushort delay)
                    return TimeSpan.FromMilliseconds(Math.Max((int)delay, 1) * 10);
            }

            return TimeSpan.FromMilliseconds(100);
        }

        private BitmapImage CaricaBitmap(string percorsoFile)
        {
            BitmapImage immagine = new BitmapImage();
            immagine.BeginInit();
            immagine.CacheOption = BitmapCacheOption.OnLoad;
            immagine.UriSource = new Uri(percorsoFile, UriKind.Absolute);
            immagine.EndInit();

            if (immagine.CanFreeze)
                immagine.Freeze();

            return immagine;
        }

        private void AvviaTimerEsito(int durataSecondi)
        {
            if (timerEsito != null)
            {
                timerEsito.Stop();
                timerEsito.Tick -= TimerEsito_Tick;
            }

            timerEsito = new DispatcherTimer();
            timerEsito.Interval = TimeSpan.FromSeconds(durataSecondi);
            timerEsito.Tick += TimerEsito_Tick;
            timerEsito.Start();
        }

        private void TimerEsito_Tick(object sender, EventArgs e)
        {
            if (timerEsito != null)
            {
                timerEsito.Stop();
                timerEsito.Tick -= TimerEsito_Tick;
            }

            FermaAnimazioneEsito();
            TornaAllaPage1();
        }

        private void FermaTimerDiGioco()
        {
            if (timerSequenza != null)
                timerSequenza.Stop();

            if (timerPensiero != null)
                timerPensiero.Stop();
        }

        private void FermaAnimazioneEsito()
        {
            imgEsito.BeginAnimation(Image.SourceProperty, null);
            imgEsito.Source = null;
        }

        // ---------------- TORNA ALLA PAGE1 ----------------

        private void TornaAllaPage1()
        {
            Application.Current.MainWindow.Content = new Page1();
        }

        // ---------------- STOP ----------------

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "FINE PARTITA\n\nDifficolta: " + difficolta
            );

            Application.Current.Shutdown();
        }
    }
}
