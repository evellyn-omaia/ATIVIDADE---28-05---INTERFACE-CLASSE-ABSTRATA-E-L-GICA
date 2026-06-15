using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Moto : Veiculos, IBuzina
    {
        public override void Acelerar()
        {

            VelocidadeAtual += 15;
            Console.WriteLine($"Velocidade atual {VelocidadeAtual}");

        }

        public override void Frear()
        {

            if (VelocidadeAtual == 0)
            {
                Console.WriteLine("Velocidade minima alcançada.");
                Console.WriteLine($"Velocidade atual {VelocidadeAtual}");
            }
            else
            {
                VelocidadeAtual -= 15;
                Console.WriteLine($"Velocidade atual {VelocidadeAtual}");
            }

        }

        public void Buzinar()
        {
            Console.WriteLine("Moto buzinando: Pim pim!");
        }

    }
}