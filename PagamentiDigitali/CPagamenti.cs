using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PagamentiDigitali
{
    internal abstract class CPagamenti
    {
        protected decimal saldoDisponibile;
        public string nome { get; private set; }
        protected CPagamenti(decimal saldoDisponibile, string nome)
        {
            this.saldoDisponibile = saldoDisponibile;
            this.nome = nome;
        }

        private bool VerificaDisponibilita(decimal p)
        {
            if(p<= saldoDisponibile)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void EseguiTransazione(decimal p)
        {
            if (VerificaDisponibilita(p))
            {
                saldoDisponibile -= p;
            }
        }

        public abstract string StampaScontrino(decimal p);

    }
}
