using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PagamentiDigitali
{
    internal class CStatistiche
    {
        private decimal incassi;
        private int numeroTransazioni;
        private int nCarta;
        private int nPaypal;
        private int nCrypto;


        public CStatistiche()
        {
            incassi = 0;
            numeroTransazioni = 0;
            nCarta = 0;
            nPaypal = 0;
            nCrypto = 0;
        }

        public void AggiornaStatistiche(decimal importo, string metodo)
        {
            incassi += importo;
            numeroTransazioni++;
            switch (metodo)
            {
                case "CCartaDiCredito":
                    nCarta++;
                    break;
                case "CPayPal":
                    nPaypal++;
                    break;
                case "CCrypto":
                    nCrypto++;
                    break;
            }
        }

        private string CartaPiuUsata()
        {
            string tot;
            if (nCarta > nPaypal && nCarta > nCrypto)
            {
                tot = "Carta di Credito";
            }
            else if (nPaypal > nCarta && nPaypal > nCrypto)
            {
                tot = "PayPal";
            }
            else if (nCrypto > nCarta && nCrypto > nPaypal)
            {
                tot = "Crypto";
            }
            else
            {
                tot = "nessuno";
            }
            return tot;
        }
        public string StampaStatistiche()
        {
            string stats = $"Statistiche Pagamenti Digitali:\n" +
                $"Incassi totali: {incassi}\n" +
                $"Numero totale transazioni: {numeroTransazioni}\n" +
                $"Transazioni con Carta di Credito: {CartaPiuUsata}\n";
            return stats;
        }
    }
}
