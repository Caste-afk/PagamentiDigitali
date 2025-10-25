using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PagamentiDigitali
{
    internal interface IAutentica
    {
        bool Autentica(string pub, string priv);
        string Disconnetti();
    }
}
