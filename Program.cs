using System.Runtime.InteropServices.Marshalling;
using Atividades_classes_abstratas_28._05.models;

Carro carro = new Carro();

carro.Marca = "Toyota";
carro.Modelo = "Corolla";


Moto moto = new Moto();

moto.Marca = "Honda";
moto.Modelo = "CG 160";


int opcao;

bool estado= true;
while(estado)
{

    Console.WriteLine("===== MENU =====");
    Console.WriteLine("1 - Acelerar Carro");
    Console.WriteLine("2 - Frear Carro");
    Console.WriteLine("3 - Buzinar Carro");
    Console.WriteLine("4 - Mostrar Carro");
    Console.WriteLine();
    Console.WriteLine("5 - Acelerar Moto");
    Console.WriteLine("6 - Frear Moto");
    Console.WriteLine("7 - Buzinar Moto");
    Console.WriteLine("8 - Mostrar Moto");
    Console.WriteLine();
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    opcao = int.Parse(Console.ReadLine());

    Console.WriteLine();

    switch (opcao)
    {
        case 1:
            carro.Acelerar();
            Console.WriteLine("Carro acelerado.");
            break;

        case 2:
            carro.Frear();
            Console.WriteLine("Carro freou.");
            break;

        case 3:
            carro.Buzinar();
            break;

        case 4:
            carro.Exibir();
            break;

        case 5:
            moto.Acelerar();
            Console.WriteLine("Moto acelerada.");
            break;

        case 6:
            moto.Frear();
            Console.WriteLine("Moto freou.");
            break;

        case 7:
            moto.Buzinar();
            break;

        case 8:
            moto.Exibir();
            break;

        case 0:
            Console.WriteLine("Encerrando...");
            estado = false;
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
} 

Gerente gerente = new Gerente();

    gerente.Nome = "Ana";
    gerente.SalarioBase = 5000;


Desenvolvedor desenvolvedor = new Desenvolvedor();

    desenvolvedor.Nome = "Carlos";
    desenvolvedor.SalarioBase = 4000;


Estagiario estagiario = new Estagiario();
    estagiario.Nome = "Lucas";
    estagiario.SalarioBase = 1500;


gerente.ExibirRelatorio();
Console.WriteLine();

desenvolvedor.ExibirRelatorio();
Console.WriteLine();

estagiario.ExibirRelatorio();

PedidoOnline pedidoOnline = new PedidoOnline
{
    Numero = 1,
    ValorTotal = 250.00,
    FormaPagamento = new Pix()
};

PedidoLoja pedidoLoja = new PedidoLoja
{
    Numero = 2,
    ValorTotal = 480.00,
    FormaPagamento = new CartaoCredito()
};

PedidoOnline outroPedidoOnline = new PedidoOnline();
    outroPedidoOnline.Numero = 3;
    outroPedidoOnline.ValorTotal = 120.00;
    outroPedidoOnline.FormaPagamento = new Boleto();


pedidoOnline.FinalizarPedido();

Console.WriteLine();

pedidoLoja.FinalizarPedido();

Console.WriteLine();

outroPedidoOnline.FinalizarPedido();

Cachorro cachorro = new Cachorro
{
    Nome = "Rex",
    Idade = 4
};

Gato gato = new Gato
{
    Nome = "Mingau",
    Idade = 2
};

Vaca vaca = new Vaca
{
    Nome = "Mimosa",
    Idade = 6
};

Console.WriteLine("===== CACHORRO =====");
cachorro.EmitirSom();
cachorro.Comer();
cachorro.Dormir();

Console.WriteLine();

Console.WriteLine("===== GATO =====");
gato.EmitirSom();
gato.Comer();
gato.Dormir();

Console.WriteLine();

Console.WriteLine("===== VACA =====");
vaca.EmitirSom();
vaca.Comer();
vaca.Dormir();

Admin admin = new Admin
{
    Nome = "Evellyn",
    Email = "admin@email.com"
};

UsuarioComum usuario = new UsuarioComum
{
    Nome = "Mateus",
    Email = "usuario@email.com"
};

Console.WriteLine("=== LOGIN ADMIN ===");

if (admin.Login("admin", "123"))
{
    Console.WriteLine("Login realizado com sucesso!");
    Console.WriteLine($"Nome: {admin.Nome}");
    admin.ExibirPermissao();
}
else
{
    Console.WriteLine("Login inválido.");
}

Console.WriteLine();

Console.WriteLine("=== LOGIN USUÁRIO ===");

if (usuario.Login("usuario", "123"))
{
    Console.WriteLine("Login realizado com sucesso!");
    Console.WriteLine($"Nome: {usuario.Nome}");
    usuario.ExibirPermissao();
}
else
{
    Console.WriteLine("Login inválido.");
}

List<Forma> formas = new List<Forma>();

double areaTotal = 0;
Forma maiorForma = null;

int opcaoa;


while(estado)
{
    Console.WriteLine("\n===== FORMAS =====");
    Console.WriteLine("1 - Quadrado");
    Console.WriteLine("2 - Retângulo");
    Console.WriteLine("3 - Círculo");
    Console.WriteLine("0 - Finalizar");
    Console.Write("Escolha: ");

    opcaoa = int.Parse(Console.ReadLine());

    switch (opcaoa)
    {
        case 1:

            Quadrado quadrado = new Quadrado();

            Console.Write("Lado: ");
            quadrado.Lado = double.Parse(Console.ReadLine());

            formas.Add(quadrado);

            break;

        case 2:

            Retangulo retangulo = new Retangulo();

            Console.Write("Base: ");
            retangulo.Base = double.Parse(Console.ReadLine());

            Console.Write("Altura: ");
            retangulo.Altura = double.Parse(Console.ReadLine());

            formas.Add(retangulo);

            break;

        case 3:

            Circulo circulo = new Circulo();

            Console.Write("Raio: ");
            circulo.Raio = double.Parse(Console.ReadLine());

            formas.Add(circulo);

            break;

            case 0:
            estado = false;
            break;
    }

}

Console.WriteLine("\n===== RESULTADOS =====");

foreach (Forma forma in formas)
{
    double area = forma.CalcularArea();

    areaTotal += area;

    if (maiorForma == null ||
        area > maiorForma.CalcularArea())
    {
        maiorForma = forma;
    }
}

Console.WriteLine($"Área Total: {areaTotal:F2}");

if (maiorForma != null)
{
    Console.WriteLine(
        $"Maior Área: {maiorForma.CalcularArea():F2}"
    );

    Console.WriteLine(
        $"Forma: {maiorForma.GetType().Name}"
    );
}


Usuariocomum usuario1 = new Usuariocomum
{
    Nome = "Evellyn",
    Telefone = "(54) 99999-9999"
};

Usuariocomum usuario2 = new Usuariocomum
{
    Nome = "Mateus",
    Telefone = "(54) 98888-8888"
};

Console.WriteLine("===== USUÁRIOS =====");
usuario1.ExibirDados();

Console.WriteLine();

usuario2.ExibirDados();

Console.WriteLine("\n===== NOTIFICAÇÕES =====");

INotificacao email = new Email();
email.EnviarMensagem("Seu pedido foi aprovado.");

Console.WriteLine();

INotificacao sms = new SMS();
sms.EnviarMensagem("Código de verificação: 123456");

Console.WriteLine();

INotificacao whatsapp = new WhatsApp();
whatsapp.EnviarMensagem("Olá! Sua entrega está a caminho.");

Guerreiro guerreiro = new Guerreiro
{
    Nome = "Thor",
    Vida = 100,
    Ataque = 25
};

Mago mago = new Mago
{
    Nome = "Merlin",
    Vida = 80,
    Ataque = 30
};

Arqueiro arqueiro = new Arqueiro
{
    Nome = "Legolas",
    Vida = 90,
    Ataque = 20
};

Console.WriteLine("===== GUERREIRO =====");
guerreiro.Atacar();
guerreiro.UsarHabilidade();

Console.WriteLine();

Console.WriteLine("===== MAGO =====");
mago.Atacar();
mago.UsarHabilidade();

Console.WriteLine();

Console.WriteLine("===== ARQUEIRO =====");
arqueiro.Atacar();
arqueiro.UsarHabilidade();

Console.WriteLine();
Console.WriteLine("===== BATALHA =====");

Console.WriteLine($"{guerreiro.Nome} VS {mago.Nome}");

guerreiro.Vida -= mago.Ataque;
mago.Vida -= guerreiro.Ataque;

Console.WriteLine($"{guerreiro.Nome} ficou com {guerreiro.Vida} de vida.");
Console.WriteLine($"{mago.Nome} ficou com {mago.Vida} de vida.");

if (guerreiro.Vida > mago.Vida)
{
    Console.WriteLine($"{guerreiro.Nome} venceu a batalha!");
}
else if (mago.Vida > guerreiro.Vida)
{
    Console.WriteLine($"{mago.Nome} venceu a batalha!");
}
else
{
    Console.WriteLine("Empate!");
}

ContaCorrente conta1 = new ContaCorrente
{
    Numero = 1001,
    Saldo = 1000
};

ContaPoupanca conta2 = new ContaPoupanca
{
    Numero = 2001,
    Saldo = 500
};

Console.WriteLine("===== CONTA CORRENTE =====");

conta1.Depositar(200);
conta1.Sacar(300);

Console.WriteLine($"Taxa: R$ {conta1.CalcularTaxa():F2}");

Console.WriteLine();

Console.WriteLine("===== TRANSFERÊNCIA =====");

conta1.Transferir(conta2, 250);

Console.WriteLine();

Console.WriteLine("===== EXTRATO CONTA CORRENTE =====");
conta1.ExibirExtrato();

Console.WriteLine();

Console.WriteLine("===== EXTRATO CONTA POUPANÇA =====");
conta2.ExibirExtrato();