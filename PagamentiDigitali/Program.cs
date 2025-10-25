
using System.Runtime.CompilerServices;

namespace PagamentiDigitali
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<CPagamenti> list = new List<CPagamenti>();

            float p;

            do
            {
                Console.WriteLine("===Benvenuto nella sezione pagamenti===\n" +//inserire sezione aggiungi metodo pagamento
                    "Scegliere opzione:\n" +
                    "1)Aggiungi metodo di pagamento\n" +
                    "2) Pagamento");
            } while (!float.TryParse(Console.ReadLine(), out p));

            int input;
            do
            {
                Console.WriteLine("\nScegliere metodo di pagamento:\n" +
                    "1) Carta di credito\n" +
                    "2) PayPal\n" +
                    "3) Crypto\n");
            } while (!(int.TryParse(Console.ReadLine(), out input) && input >= 1 && input <= 3));

            switch (input)
            {
                case 1:

                    break;
                case 2:

                    break;
                case 3:

                    break;
            }
        }

        private void PagamentoCarta(float p)
        {
                
        }
    }
}