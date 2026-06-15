using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Arqueiro : Personagem, IHabilidadeEspecial
    {
        public override void Atacar()
        {
            Console.WriteLine($"{Nome} atacou à distância causando {Ataque} de dano.");
        }

        public void UsarHabilidade()
        {
            Console.WriteLine($"{Nome} usou Chuva de Flechas!");
        }
    }
}