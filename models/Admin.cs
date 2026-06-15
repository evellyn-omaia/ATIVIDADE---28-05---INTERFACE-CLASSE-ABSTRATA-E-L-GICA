using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Admin : PessoaSistema, IAutenticacao
    {
        public bool Login(string usuario, string senha)
        {
            return usuario == "admin" && senha == "123";
        }

        public override void ExibirPermissao()
        {
            Console.WriteLine("Permissão: Acesso Total ao Sistema.");
        }
    }
}