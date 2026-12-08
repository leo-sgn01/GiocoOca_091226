using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace eseGiocoOca;

public partial class MainWindow : Window
{
    private Tabellone tabellone;
    private Border[] caselleUI;

    public MainWindow()
    {
        InitializeComponent();
        NuovaPartita();
    }

    private void NuovaPartita()
    {
        if (this.tabellone != null)
        {
            this.tabellone.EffettoEvento -= OnEventoEffetto;
            this.tabellone.FinePartita -= OnFinePartita;
        }

        this.tabellone = new Tabellone();
        this.tabellone.EffettoEvento += OnEventoEffetto;
        this.tabellone.FinePartita += OnFinePartita;

        this.caselleUI = new Border[Tabellone.CasellaFine + 1];

        CostruisciTabellone();

        this.txtLog.Text = "";
        this.txtDadi.Text = "Dadi: -";
        this.btnTira.IsEnabled = true;

        ScriviLog("=== NUOVA PARTITA (0 = casella di partenza) ===");
        AggiornaUI();
    }

    private void CostruisciTabellone()
    {
        this.grdTabellone.Children.Clear();
        this.grdTabellone.RowDefinitions.Clear();
        this.grdTabellone.ColumnDefinitions.Clear();

        for (int i = 0; i < 8; i++)
        {
            this.grdTabellone.RowDefinitions.Add(new RowDefinition(new GridLength(60, GridUnitType.Pixel)));
            this.grdTabellone.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(60, GridUnitType.Pixel)));
        }

        for (int n = 0; n <= Tabellone.CasellaFine; n++)
        {
            int riga = n / 8;
            int colonna = (riga % 2 == 0) ? (n % 8) : (7 - n % 8);

            Effetto eff = this.tabellone.tabellone[n].effetto;
            IBrush coloreTesto = (eff == Effetto.Scheletro || eff == Effetto.Prigione)
                                 ? Brushes.White : Brushes.Black;

            // Numero casella - in alto
            TextBlock numero = new TextBlock
            {
                Text = (n == 0) ? "VIA" : n.ToString(),
                FontSize = 11,
                FontWeight = FontWeight.Bold,
                Foreground = coloreTesto,
                Margin = new Thickness(3, 2, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };

            // Pedina - in basso, inizialmente vuota
            TextBlock pedina = new TextBlock
            {
                Text = "",
                FontSize = 18,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 3)
            };

            Grid contenuto = new Grid();
            contenuto.Children.Add(numero);
            contenuto.Children.Add(pedina);

            Border bordo = new Border
            {
                Width = 56,
                Height = 56,
                Margin = new Thickness(2),
                Background = ColoreEffetto(eff),
                BorderBrush = Brushes.DimGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Child = contenuto
            };

            Grid.SetRow(bordo, riga);
            Grid.SetColumn(bordo, colonna);
            this.grdTabellone.Children.Add(bordo);

            this.caselleUI[n] = bordo;
        }
    }

    private IBrush ColoreEffetto(Effetto eff)
    {
        if (eff == Effetto.Oca) return Brushes.LightGreen;
        if (eff == Effetto.Ponte) return Brushes.SkyBlue;
        if (eff == Effetto.Casa) return Brushes.Orange;
        if (eff == Effetto.Prigione) return Brushes.DimGray;
        if (eff == Effetto.Labirinto) return Brushes.Gold;
        if (eff == Effetto.Scheletro) return Brushes.Black;
        return Brushes.White;
    }

    private void BtnTira_Click(object sender, RoutedEventArgs e)
    {
        if (!this.tabellone.staGiocando) return;

        this.tabellone.Muovi();

        Giocatore gPrec = this.tabellone.giocatori[(this.tabellone.turnoG + 1) % 2];
        this.txtDadi.Text = "G" + gPrec.numGiocatore + " ha tirato i dadi";

        AggiornaUI();
    }

    private void BtnReset_Click(object sender, RoutedEventArgs e)
    {
        NuovaPartita();
    }

    private void OnEventoEffetto(object sender, EventArgs e)
    {
        ScriviLog(">> " + this.tabellone.Messaggio);
        AggiornaUI();
    }

    private void OnFinePartita(object sender, EventArgs e)
    {
        ScriviLog("=== PARTITA TERMINATA ===");
        this.btnTira.IsEnabled = false;
    }

    private void AggiornaUI()
    {
        // Pulisci tutte le pedine
        for (int i = 0; i <= Tabellone.CasellaFine; i++)
        {
            AggiornaPedinaCasella(i, "");
            this.caselleUI[i].BorderBrush = Brushes.DimGray;
            this.caselleUI[i].BorderThickness = new Thickness(1);
        }

        // Mostra pedine dei giocatori
        int pos1 = this.tabellone.giocatori[0].posizCasella;
        int pos2 = this.tabellone.giocatori[1].posizCasella;

        string pedina1 = "🔴";
        string pedina2 = "🔵";

        // Se entrambi sulla stessa casella, mostra tutti e due
        if (pos1 == pos2)
            AggiornaPedinaCasella(pos1, pedina1 + pedina2);
        else
        {
            AggiornaPedinaCasella(pos1, pedina1);
            AggiornaPedinaCasella(pos2, pedina2);
        }

        // Evidenzia casella del giocatore corrente
        if (this.tabellone.staGiocando)
        {
            int posCorrente = this.tabellone.giocatori[this.tabellone.turnoG].posizCasella;
            IBrush coloreTurno = (this.tabellone.turnoG == 0) ? Brushes.Red : Brushes.Blue;
            this.caselleUI[posCorrente].BorderBrush = coloreTurno;
            this.caselleUI[posCorrente].BorderThickness = new Thickness(3);
        }

        // Informazioni caselle giocatori
        this.txtInfoG1.Text = "G1: casella " + pos1;
        this.txtInfoG2.Text = "G2: casella " + pos2;

        // Mostra turno corrente
        if (this.tabellone.staGiocando)
        {
            Giocatore gCorrente = this.tabellone.giocatori[this.tabellone.turnoG];
            this.txtTurno.Text = "Tocca al giocatore " + gCorrente.numGiocatore;
            this.txtTurno.Foreground = (this.tabellone.turnoG == 0) ? Brushes.Red : Brushes.Blue;
        }
        else
        {
            this.txtTurno.Text = "Partita terminata";
            this.txtTurno.Foreground = Brushes.Black;
        }
    }

    //Aggiorna pedina di una casella specifica
    private void AggiornaPedinaCasella(int numeroCasella, string testoPedina)
    {
        if (numeroCasella < 0 || numeroCasella > Tabellone.CasellaFine) return;

        Border bordo = this.caselleUI[numeroCasella];
        Grid contenuto = bordo.Child as Grid;

        if (contenuto != null && contenuto.Children.Count >= 2)
        {
            TextBlock pedina = contenuto.Children[1] as TextBlock;
            if (pedina != null)
            {
                pedina.Text = testoPedina;
            }
        }
    }

    private void ScriviLog(string messaggio)
    {
        this.txtLog.Text += messaggio + "\n";
        this.scrlLog.ScrollToEnd();
    }
}