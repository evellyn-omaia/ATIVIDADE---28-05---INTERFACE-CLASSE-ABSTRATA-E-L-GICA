using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Retangulo : Forma, IDesenho
    {
        public double Base { get; set; }
        public double Altura { get; set; }

        public override double CalcularArea()
        {
            return Base * Altura;
        }

        public void Desenhar()
        {
            Console.WriteLine("Desenhando um Retângulo.");
        }
    }
}