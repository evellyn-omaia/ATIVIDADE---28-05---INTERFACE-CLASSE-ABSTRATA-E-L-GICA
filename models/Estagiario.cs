using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Estagiario : Funcionarios, IRelatorio
    {
        public override double CalcularSalario()
        {
            return SalarioBase;
        }

        public void ExibirRelatorio()
        {
            Console.WriteLine("===== ESTAGIÁRIO =====");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Salário Base: R$ {SalarioBase:F2}");
            Console.WriteLine($"Salário Final: R$ {CalcularSalario():F2}");
        }
    }
}