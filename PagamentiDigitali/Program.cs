
using System.Globalization;
using System.Runtime.CompilerServices;

namespace PagamentiDigitali
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CStatistiche stats = new CStatistiche();
            List<CPagamenti> list = new List<CPagamenti>();
            bool exit = true;


            Console.WriteLine("===Benvenuto nella sezione pagamenti===\n" +//inserire sezione aggiungi metodo pagamento
                            "Aggiungi almeno un metodo di pagameto:\n");

            AggiungiMetodoPagamento(list);

            while (exit)
            {
                int input;
                do
                {
                    Console.WriteLine("\nScegliere azione:\n" +
                        "1) Aggiungi altro metodo di pagamento\n" +
                        "2) Paga\n" +
                        "3) Mostra statistiche\n" +
                        "4) Esci");

                } while (!(int.TryParse(Console.ReadLine(), out input) && input >= 1 && input <= 4));

                switch (input)
                {
                    case 1:
                        AggiungiMetodoPagamento(list);
                        break;
                    case 2:
                        Paga(list, stats);
                        break;
                    case 3:
                        MostraStatistiche(stats);
                        break;
                    default:
                        exit = false;
                        break;
                }
            }
            Console.WriteLine("Arrivederci!");
        }

        static private string RestituisciNome()
        {

            string nome;
            do
            {
                Console.WriteLine("Inserisci nome identigicativo:");
                nome = Console.ReadLine();
            } while (string.IsNullOrEmpty(nome));
            return nome;
        }
        static private void AggiungiMetodoPagamento(List<CPagamenti> list)
        {

            int inp;
            do
            {
                Console.WriteLine("\nScegliere metodo di pagamento da aggiungere:\n" +
                    "1) Carta di credito\n" +
                    "2) PayPal\n" +
                    "3) Crypto\n");
            } while (!(int.TryParse(Console.ReadLine(), out inp) && inp >= 1 && inp <= 3));

            if (inp == 1)
            {
                // Carta di credito
                int numeroCarta;
                while (true)
                {
                    Console.Write("Inserisci numero carta (solo cifre, senza spazi): ");
                    if (int.TryParse(Console.ReadLine(), out numeroCarta))
                        break;
                    Console.WriteLine("Valore non valido. Riprova.");
                }

                DateOnly scadenza;
                while (true)
                {
                    Console.Write("Inserisci scadenza (formato yyyy-MM-dd): ");
                    string s = Console.ReadLine();
                    if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out scadenza))
                        break;
                    Console.WriteLine("Data non valida. Usa il formato yyyy-MM-dd. Riprova.");
                }

                Console.Write("Inserisci password della carta: ");
                string pwd = Console.ReadLine() ?? string.Empty;

                decimal saldo;
                while (true)
                {
                    Console.Write("Inserisci saldo disponibile (es. 100.50): ");
                    if (decimal.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out saldo))
                        break;
                    Console.WriteLine("Valore numerico non valido. Riprova.");
                }
                string nome = RestituisciNome();
                list.Add(new CCartaDiCredito(nome, numeroCarta, scadenza, pwd, saldo));
                Console.WriteLine("Carta di credito aggiunta con successo.");
            }
            else if (inp == 2)
            {
                // PayPal
                Console.Write("Inserisci email PayPal: ");
                string email = Console.ReadLine() ?? string.Empty;

                Console.Write("Inserisci password PayPal: ");
                string pwd = Console.ReadLine() ?? string.Empty;

                decimal saldo;
                while (true)
                {
                    Console.Write("Inserisci saldo disponibile (es. 100.50): ");
                    if (decimal.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out saldo))
                        break;
                    Console.WriteLine("Valore numerico non valido. Riprova.");
                }
                string nome = RestituisciNome();
                list.Add(new CPayPal(nome, email, pwd, saldo));
                Console.WriteLine("Account PayPal aggiunto con successo.");
            }
            else if (inp == 3)
            {
                // Crypto
                Console.Write("Inserisci identificativo wallet: ");
                string id = Console.ReadLine() ?? string.Empty;

                decimal saldo;
                while (true)
                {
                    Console.Write("Inserisci saldo disponibile (es. 100.50): ");
                    if (decimal.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out saldo))
                        break;
                    Console.WriteLine("Valore numerico non valido. Riprova.");
                }

                string nome = RestituisciNome();
                list.Add(new CCrypto(nome, id, saldo));
                Console.WriteLine("Wallet Crypto aggiunto con successo.");
            }
        }

        static private void Paga(List<CPagamenti> list, CStatistiche stats)
        {
            Random rnd = new Random();
            decimal importo = rnd.Next(0, 1000);
            int input;
            do
            {
                Console.WriteLine("Scegliere metodo di pagamento\n");
                int i = 0;
                foreach (var metodo in list)
                {
                    i++;
                    Console.WriteLine($"{i}" + metodo.nome);
                }
            } while (!(int.TryParse(Console.ReadLine(), out input) && input >= 1 && input <= list.Count));

            CPagamenti metodoSelezionato = list[input - 1];
            if (metodoSelezionato is CCartaDiCredito carta)
            {
                Console.WriteLine("Inserisci numero carta:");
                string num = Console.ReadLine() ?? string.Empty;
                Console.WriteLine("Inserisci password:");
                string pwd = Console.ReadLine() ?? string.Empty;
                if (carta.Autentica(num, pwd))
                {
                    carta.EseguiTransazione(importo);
                    Console.WriteLine(carta.StampaScontrino(importo));
                }
                else
                {
                    Console.WriteLine("Autenticazione fallita.");

                }
                carta.Disconnetti();
            }
            else if (metodoSelezionato is CPayPal paypal)
            {
                Console.WriteLine("Inserisci email:");
                string email = Console.ReadLine() ?? string.Empty;
                Console.WriteLine("Inserisci password:");
                string pwd = Console.ReadLine() ?? string.Empty;
                if (paypal.Autentica(email, pwd))
                {
                    paypal.EseguiTransazione(importo);
                    Console.WriteLine(paypal.StampaScontrino(importo));
                }
                else
                {
                    Console.WriteLine("Autenticazione fallita.");
                }
                paypal.Disconnetti();
            }
            else if (metodoSelezionato is CCrypto crypto)
            {
                crypto.EseguiTransazione(importo);
                Console.WriteLine(crypto.StampaScontrino(importo));
            }

            stats.AggiornaStatistiche(importo, metodoSelezionato.GetType().Name);
        }
        static private void MostraStatistiche(CStatistiche stats)
        {
            Console.WriteLine(stats.StampaStatistiche());
        }
            
    }
 
}