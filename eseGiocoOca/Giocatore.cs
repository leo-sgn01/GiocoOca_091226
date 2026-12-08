using System;
using System.Collections.Generic;
using System.Text;

namespace eseGiocoOca
{
    public class Giocatore
    {
        public int numGiocatore {  get; set; }
        public int posizCasella { get; set; }
        public int turniFermo { get; set; }
        public bool isFermo { get; set; }
        public bool haVinto { get; set; }
        public int contaTurni { get; set; }

        private Random rand;
        public event EventHandler FinePartita;

        public Giocatore(int nG)
        {
            this.numGiocatore = nG;
            this.posizCasella = 0;
            this.turniFermo = 0;
            this.isFermo = false;
            this.haVinto = false;
            this.contaTurni = 0;
            this.rand = new Random();
        }

        //Metodo per tirare i dadi a far avanzare il giocatore
        public int Tira(Giocatore altroG)
        {
            //Aumentato di 1 il contatore di turni
            this.contaTurni++;

            //Controlla se uno dei due giocatori ha vinto: nel caso, invoca l'evento FinePartita
            if(this.haVinto || (altroG != null && altroG.haVinto))
            {
                this.FinePartita?.Invoke(this, new EventArgs());
                return 0;
            }

            //Se il giocatore è fermo, non può tirare (quindi ritorna 0)
            if(this.isFermo)
            {
                return 0;
            }

            //Se il giocatore ha altri turni in cui stare fermo, non può tirare (quindi ritorna 0)
            if(this.turniFermo > 0)
            {
                return 0;
            }

            //Tirati i dadi: ritornato un numero da 2 a 12 compresi
            return rand.Next(2, 13);
        }
    }
}