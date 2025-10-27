using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PagamentiDigitali
{
    internal class CPayPal: CPagamenti, IAutentica
    {
        private string email;
        private string password;

        public CPayPal(string nome, string email, string password, decimal saldoDisponibile) : base(saldoDisponibile, nome)
        {
            this.email = email;
            this.password = password;
        }

        public bool Autentica(string pub, string priv)
        {
            if(pub == email && priv == password)
            {
                return true;
            }
            return false;
        }

        public string Disconnetti()
        {
            return "Disconnessione in corso";
        }

        public override string StampaScontrino(decimal p)
        {
            string tot = $"Scontrino:\n" +
                $"Email: {email}\n" +
                $"Prezzo pagato: {p}\n" +
                $"Saldo disponibile attuale: {saldoDisponibile}";
            return tot;
        }
    }
}
