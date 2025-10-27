using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PagamentiDigitali
{
    internal class CCrypto: CPagamenti 
    {
        private string id;

        
        public CCrypto(string nome, string id, decimal saldoDisponibile):base(saldoDisponibile, nome ) {
            this.id = id;
        }
        public override string StampaScontrino(decimal p)
        {
            string tot = $"Scontrino:\n" +
                $"Identificativo wallet: {id}\n" +
                $"Prezzo pagato: {p}\n" +
                $"Saldo disponibile attuale: {saldoDisponibile}";
            return tot;
        }
    }
}
