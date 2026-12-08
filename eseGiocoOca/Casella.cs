using System;
using System.Collections.Generic;
using System.Text;

namespace eseGiocoOca
{
    public enum Effetto
    {
        Nessuno,
        Oca,
        Ponte,
        Casa,
        Prigione,
        Labirinto,
        Scheletro
    }

    public class Casella
    {
        public int numeroCasella { get; set; }
        public Effetto effetto {  get; set; }

        public event EventHandler EventoCasella;

        public Casella(int n)
        {
            this.numeroCasella = n;
            this.effetto = Effetto.Nessuno;
        }

        public int Oca(int posiz, int passi)
        {
            return posiz + passi;
        }
        public bool Casa()
        {
            return true;
        }
        public bool Prigione()
        {
            return true;
        }
        public int Labirinto()
        {
            return 39;
        }
        public int Scheletro()
        {
            return 1;
        }
        public bool Fine(Tabellone tab, int posiz)
        {
            return posiz == Tabellone.CasellaFine;
        }

        public void ScatenaEffetto()
        {
            if(this.effetto != Effetto.Nessuno && this.EventoCasella != null)
            {
                this.EventoCasella(this, EventArgs.Empty);
            }
        }
    }
}