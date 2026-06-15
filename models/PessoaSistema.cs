using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public abstract class PessoaSistema
    {
        public string Nome { get; set; }
        public string Email { get; set; }

        public abstract void ExibirPermissao();
    }
}