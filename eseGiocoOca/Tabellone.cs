using System;
using System.Collections.Generic;
using System.Text;

namespace eseGiocoOca
{
    public class Tabellone
    {
        public const int CasellaFine = 63;

        public Casella[] tabellone;
        public Giocatore[] giocatori;
        public int turnoG;
        public bool staGiocando;
        public string Messaggio { get; private set; }

        private int tiroPrecedente;

        public event EventHandler EffettoEvento;
        public event EventHandler FinePartita;

        public Tabellone()
        {
            this.tabellone = new Casella[CasellaFine + 1];
            for(int i = 0; i <= CasellaFine; i++)
            {
                this.tabellone[i] = new Casella(i);
            }

            AggiungiEffetto(5, Effetto.Oca);
            AggiungiEffetto(9, Effetto.Oca);
            AggiungiEffetto(18, Effetto.Oca);
            AggiungiEffetto(27, Effetto.Oca);
            AggiungiEffetto(36, Effetto.Oca);
            AggiungiEffetto(45, Effetto.Oca);
            AggiungiEffetto(54, Effetto.Oca);
            AggiungiEffetto(6, Effetto.Ponte);
            AggiungiEffetto(19, Effetto.Casa);
            AggiungiEffetto(31, Effetto.Prigione);
            AggiungiEffetto(42, Effetto.Labirinto);
            AggiungiEffetto(58, Effetto.Scheletro);

            this.giocatori = new Giocatore[2] { new Giocatore(1), new Giocatore(2) };
            this.turnoG = 0;
            this.staGiocando = true;
            this.Messaggio = "";
        }

        public void AggiungiEffetto(int indiceCas, Effetto effetto)
        {
            this.tabellone[indiceCas].effetto = effetto;
            this.tabellone[indiceCas].EventoCasella += OnEffettoCasella;
        }

        public void Muovi()
        {
            if (!this.staGiocando) return;

            Giocatore g = this.giocatori[this.turnoG];
            Giocatore altro = this.giocatori[(this.turnoG + 1) % 2];
            int casPartenza = g.posizCasella;

            int dadi = g.Tira(altro);

            if(dadi == 0)
            {
                if(g.isFermo)
                {
                    this.Messaggio = $"G{g.numGiocatore} è in prigione: salta il turno";
                }
                else if (g.turniFermo > 0)
                {
                    this.Messaggio = $"G{g.numGiocatore} è in Casa: salta il turno, mancano {g.turniFermo} turni per muoversi";
                }

                this.EffettoEvento?.Invoke(this, EventArgs.Empty);
                this.turnoG = (this.turnoG + 1) % 2;
                return;

            }

            this.tiroPrecedente = dadi;
            g.posizCasella += dadi;

            if(g.posizCasella > CasellaFine)
            {
                int oltre = g.posizCasella - CasellaFine;
                g.posizCasella = CasellaFine - oltre;
                this.Messaggio = $"'Rimbalzo': G{g.numGiocatore} arriva oltre alla 63, finisce sulla casella {g.posizCasella}";
            }
            else
            {
                this.Messaggio = $"G{g.numGiocatore}: dalla casella {casPartenza} alla {g.posizCasella}";
            }

            bool haEffetto = this.tabellone[g.posizCasella].effetto != Effetto.Nessuno;
            this.tabellone[g.posizCasella].ScatenaEffetto();

            if(!haEffetto)
            {
                this.EffettoEvento?.Invoke(this, EventArgs.Empty);
            }

            if (this.tabellone[g.posizCasella].Fine(this, g.posizCasella))
            {
                g.haVinto = true;
                this.staGiocando = false;
                this.Messaggio = $"Ha vinto il giocatore {g.numGiocatore}!!";
                this.FinePartita?.Invoke(this, EventArgs.Empty);
                return;
            }

            if(!g.isFermo && !altro.isFermo && g.posizCasella != 0 && altro.posizCasella == g.posizCasella)
            {
                altro.posizCasella = casPartenza;
                altro.turniFermo = 0;
                this.Messaggio = $"Collisione giocatori! G{altro.numGiocatore} torna alla casella {casPartenza}";
            }

            this.turnoG = (this.turnoG + 1) % 2;
        }

        private void OnEffettoCasella(object sender, EventArgs e)
        {
            Casella c = sender as Casella;
            Giocatore g = this.giocatori[this.turnoG];

            switch(c.effetto)
            {
                case Effetto.Oca:
                    g.posizCasella = c.Oca(g.posizCasella, this.tiroPrecedente);
                    this.Messaggio = $"OCA (casella {c.numeroCasella}): G{g.numGiocatore} avanza di {tiroPrecedente} passi";

                    if (this.tabellone[g.posizCasella].effetto == Effetto.Oca)
                    {
                        g.posizCasella = this.tabellone[g.posizCasella].Oca(g.posizCasella, this.tiroPrecedente);
                        this.Messaggio += " -> Catena caselle OCA!!";
                    }
                    break;

                case Effetto.Ponte:
                    g.posizCasella = c.Oca(g.posizCasella, this.tiroPrecedente);
                    this.Messaggio = $"PONTE (casella {c.numeroCasella}): G{g.numGiocatore} ripete {tiroPrecedente} passi";
                    break;

                case Effetto.Casa:
                    if (c.Casa())
                        g.turniFermo = 3;
                    this.Messaggio = $"CASA (casella {c.numeroCasella}): G{g.numGiocatore} si ferma per 3 turni";
                    break;

                case Effetto.Prigione:
                    Giocatore altro = this.giocatori[(this.turnoG + 1) % 2];
                    if(altro.posizCasella == c.numeroCasella && altro.isFermo)
                    {
                        altro.isFermo = false;
                        this.Messaggio = $"G{altro.numGiocatore} viene liberato dalla prigione!!";
                    }
                    if (c.Prigione())
                        g.isFermo = true;
                    this.Messaggio = $"PRIGIONE (casella {c.numeroCasella}): G{g.numGiocatore} è bloccato!!";
                    break;

                case Effetto.Labirinto:
                    g.posizCasella = c.Labirinto();
                    this.Messaggio = $"LABIRINTO (casella {c.numeroCasella}): G{g.numGiocatore} torna alla casella {g.posizCasella}";
                    break;

                case Effetto.Scheletro:
                    g.posizCasella = c.Scheletro();
                    this.Messaggio = $"SCHELETRO (casella {c.numeroCasella}): G{g.numGiocatore} torna alla partenza (casella 1)!!";
                    break;
            }

            this.EffettoEvento?.Invoke(this, EventArgs.Empty);
        }
    }
}