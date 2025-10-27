using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PagamentiDigitali
{
    internal class CCartaDiCredito: CPagamenti, IAutentica
    {
        private int numeroCarta;
        private DateOnly scadenza;
        private string password;

        public CCartaDiCredito(string nome, int numeroCarta, DateOnly scadenza, string password, decimal saldoDisponibile) : base(saldoDisponibile, nome)
        {
            this.numeroCarta = numeroCarta;
            this.scadenza = scadenza;
            this.password = password;
        }

        public override string StampaScontrino(decimal p)
        {
            string tot = $"Scontrino:\n" +
                $"Numero carta: {numeroCarta}\n" +
                $"Prezzo pagato: {p}\n" +
                $"Saldo disponibile attuale: {saldoDisponibile}";
            return tot;
        }

        public bool Autentica(string pub, string priv)
        {
            if (pub == numeroCarta.ToString() && priv == password)
            {
                return true;
            }
            return false;
        }

        public string Disconnetti()
        {
            return "Disconnessione in corso...";
        }

        
    }
}
