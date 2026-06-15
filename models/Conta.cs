using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public abstract class Conta
    {
        public int Numero { get; set; }
        public double Saldo { get; set; }

        public void Depositar(double valor)
        {
            Saldo += valor;
            Console.WriteLine($"Depósito de R$ {valor:F2} realizado.");
        }

        public void Sacar(double valor)
        {
            if (valor > Saldo)
            {
                Console.WriteLine("Saldo insuficiente.");
                return;
            }

            Saldo -= valor;
            Console.WriteLine($"Saque de R$ {valor:F2} realizado.");
        }

        public void ExibirExtrato()
        {
            Console.WriteLine($"Conta: {Numero}");
            Console.WriteLine($"Saldo atual: R$ {Saldo:F2}");
        }

        public abstract double CalcularTaxa();
    }
}