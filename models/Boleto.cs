using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Boleto : IPagamento
    {
        public void Pagar(double valor)
        {
            Console.WriteLine($"Boleto gerado no valor de R$ {valor:F2}.");
        }
    }
}