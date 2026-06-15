using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class Email : INotificacao
    {
        public void EnviarMensagem(string mensagem)
        {
            Console.WriteLine($"E-mail enviado: {mensagem}");
        }
    }
}