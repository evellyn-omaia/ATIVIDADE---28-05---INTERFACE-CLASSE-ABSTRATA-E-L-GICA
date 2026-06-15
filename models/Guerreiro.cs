using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Guerreiro : Personagem, IHabilidadeEspecial
    {
        public override void Atacar()
        {
            Console.WriteLine($"{Nome} causou {Ataque} de dano físico.");
        }

        public void UsarHabilidade()
        {
            Console.WriteLine($"{Nome} usou Golpe Poderoso!");
        }
    }
}