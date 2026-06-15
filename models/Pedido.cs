using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividades_classes_abstratas_28._05.models
{
    public abstract class Pedido
    {
        public int Numero { get; set; }
        public double ValorTotal { get; set; }
        public IPagamento FormaPagamento { get; set; }

        public abstract void FinalizarPedido();
    }
}