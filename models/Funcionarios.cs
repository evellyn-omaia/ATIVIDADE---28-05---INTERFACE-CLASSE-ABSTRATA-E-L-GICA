using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public abstract class Funcionarios
    {
        public string Nome { get; set; }
             public double SalarioBase { get; set; }

        public abstract double CalcularSalario();
    }
}