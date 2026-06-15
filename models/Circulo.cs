using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Circulo : Forma, IDesenho
    {
        public double Raio { get; set; }

        public override double CalcularArea()
        {
            return Math.PI * Math.Pow(Raio, 2);
        }

        public void Desenhar()
        {
            Console.WriteLine("Desenhando um Círculo.");
        }
    }
}