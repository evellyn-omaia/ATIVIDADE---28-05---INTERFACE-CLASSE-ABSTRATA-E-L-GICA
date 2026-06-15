using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public abstract class Veiculos
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public double VelocidadeAtual { get; set; }

        public abstract void Acelerar();
        public abstract void Frear();

        public void Exibir()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Velocidade atual: {VelocidadeAtual}");
        }
    }
}