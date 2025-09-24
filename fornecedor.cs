using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teste123
{
    internal class fornecedor:Pessoa
    {
        public string cnpj;
        public string rzosocial;
        public void Adc_forn() 
        {
            Console.WriteLine("Digite seu cnpj");
            cnpj = Console.ReadLine();
            Console.WriteLine("Digite sua razao social");
            rzosocial = Console.ReadLine();
        }
    }
}
