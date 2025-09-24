using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teste123
{
    internal class produto
    {
        public string descrição;
        public string nome;
        public double valor;
        public void Criaprod() 
        {
            Console.WriteLine("Digite a Descrição do produto");
            descrição = Console.ReadLine();
            Console.WriteLine("Digite o valor do produto");
            valor = double.Parse(Console.ReadLine());
        }

    }
}
