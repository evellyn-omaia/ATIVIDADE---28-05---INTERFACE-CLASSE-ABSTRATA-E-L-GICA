using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Cachorro : Animal, IComportamento
    {
        public override void EmitirSom()
        {
            Console.WriteLine("Au Au!");
        }

        public void Comer()
        {
            Console.WriteLine($"{Nome} está comendo.");
        }

        public void Dormir()
        {
            Console.WriteLine($"{Nome} está dormindo.");
        }
    }
}