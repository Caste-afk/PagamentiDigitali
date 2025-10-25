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

        public CCrypto(string id, float saldoDisponibile):base(saldoDisponibile) {
            this.id = id;
        }
        public override string StampaScontrino(float p)
        {
            string tot = $"Scontrino:\n" +
                $"Identificativo wallet: {id}\n" +
                $"Prezzo pagato: {p}\n" +
                $"Saldo disponibile attuale: {saldoDisponibile}";
            return tot;
        }
    }
}
