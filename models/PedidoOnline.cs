using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public class PedidoOnline : Pedido
    {
        public override void FinalizarPedido()
        {
            Console.WriteLine("===== PEDIDO ONLINE =====");
            Console.WriteLine($"Número do pedido: {Numero}");
            Console.WriteLine($"Valor total: R$ {ValorTotal:F2}");

            FormaPagamento.Pagar(ValorTotal);

            Console.WriteLine("Pedido online finalizado com sucesso.");
        }
    }
}