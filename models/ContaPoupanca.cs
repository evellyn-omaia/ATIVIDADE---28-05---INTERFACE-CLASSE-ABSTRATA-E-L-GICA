using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class ContaPoupanca : Conta, ITransferencia
    {
        public override double CalcularTaxa()
        {
            return 0.00;
        }

        public void Transferir(Conta destino, double valor)
        {
            if (valor > Saldo)
            {
                Console.WriteLine("Saldo insuficiente para transferência.");
                return;
            }

            Saldo -= valor;
            destino.Saldo += valor;

            Console.WriteLine($"Transferência de R$ {valor:F2} realizada.");
        }
    }
}