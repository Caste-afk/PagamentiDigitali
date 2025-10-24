using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PagamentiDigitali
{
    internal abstract class CPagamenti
    {
        protected float saldoDisponibile;

        protected CPagamenti(float saldoDisponibile)
        {
            this.saldoDisponibile = saldoDisponibile;
        }

        private bool VerificaDisponibilita(float p)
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

        protected void EseguiTransazione(float p)
        {
            if (VerificaDisponibilita(p))
            {
                saldoDisponibile -= p;
            }
        }

        public abstract string StampaScontrino(float p);

    }
}
