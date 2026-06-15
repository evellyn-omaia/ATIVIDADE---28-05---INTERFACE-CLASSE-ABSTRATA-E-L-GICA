using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Quadrado : Forma, IDesenho
    {
        public double Lado { get; set; }

        public override double CalcularArea()
        {
            return Lado * Lado;
        }

        public void Desenhar()
        {
            Console.WriteLine("Desenhando um Quadrado.");
        }
    }
}