using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Desenvolvedor : Funcionarios, IRelatorio
    {
        public override double CalcularSalario()
        {
            return SalarioBase * 1.10;
        }

        public void ExibirRelatorio()
        {
            Console.WriteLine("===== DESENVOLVEDOR =====");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Salário Base: R$ {SalarioBase:F2}");
            Console.WriteLine($"Salário Final: R$ {CalcularSalario():F2}");
        }
    }
}