using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teste123
{
    internal class Cliente : Pessoa
    {
        public string cpf;
        public string rg;

        public void Adc_cliente()
        {
            Console.WriteLine("Digite seu nome");
            nome = Console.ReadLine();
            Console.WriteLine("Digite seu cpf")
                cpf = Console.ReadLine();
        }
    }
}
