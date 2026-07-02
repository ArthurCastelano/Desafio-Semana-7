//Antes de executar o código, descomente os desafios um por um para que fique melhor organizado e fácil de entender.


//DESAFIO 1

//Console.Write("Digite o nome do aluno: ");
//string nome = Console.ReadLine()!;
//Console.WriteLine();

//Console.Write("Digite a Nota 1: ");
//decimal nota1 = int.Parse(Console.ReadLine()!);

//Console.Write("Digite a Nota 2: ");
//decimal nota2 = int.Parse(Console.ReadLine()!);

//decimal media = (nota1 + nota2) / 2;

//Console.WriteLine();

//Console.WriteLine("==============================");
//Console.WriteLine($"Aluno(a): {nome}");
//Console.WriteLine($"Média Final: {media:F1}");

//if (media >= 7)
//{
//    Console.WriteLine("Situação: APROVADO ");
//}
//else if (media >= 5)
//{
//    Console.WriteLine("Situação: RECUPERAÇÃO ");
//}
//else
//{
//    Console.WriteLine("Situação: REPROVADO ");
//}
//Console.WriteLine("==============================");


// DESAFIO 2

//Console.Write("Digite o nome do produto: ");
//string nomeProduto = Console.ReadLine()!;

//Console.Write("Digite a quantidade atual em estoque: ");
//int quantidade = int.Parse(Console.ReadLine()!);

//Console.WriteLine("==============================");
//Console.WriteLine($"Produto: {nomeProduto}");
//Console.WriteLine($"Quantidade em estoque: {quantidade}");

//if (quantidade < 5)
//{
//    Console.WriteLine("Status: Estoque Crítico");
//}
//else if (quantidade <= 10)
//{
//    Console.WriteLine("Status: Estoque baixo");
//}
//else
//{
//    Console.WriteLine("Status: Estoque ok");
//}
//Console.WriteLine("==============================");


//DESAFIO 3

//Console.WriteLine("===== Fila de Atendimento =====");

//var filaAtendimento = new Queue<string>();

//filaAtendimento.Enqueue("Maria");
//filaAtendimento.Enqueue("João");
//filaAtendimento.Enqueue("Pedro");

//Console.WriteLine("Pacientes na fila :");

//foreach (var paciente in filaAtendimento)
//{
//    Console.WriteLine(paciente);
//}

//Console.WriteLine("===============================");

//string atendido = filaAtendimento.Dequeue();

//Console.WriteLine($"Paciente atendido: {atendido}");
//Console.WriteLine("===============================");
//Console.WriteLine("Pacientes aguardando:");

//foreach (var cliente in filaAtendimento)
//{
//    Console.WriteLine(cliente);
//}


//DESAFIO 4

//var historicoNavegacao = new Stack<string>();

//historicoNavegacao.Push("Home");
//historicoNavegacao.Push("Produtos");
//historicoNavegacao.Push("Carrinho");

//Console.WriteLine("--- Histórico Atual ---");

//foreach (var item in historicoNavegacao)
//{
//    Console.WriteLine(item);
//}

//Console.WriteLine();

//var paginaRetornada = historicoNavegacao.Pop();

//Console.WriteLine("=== CLICOU EM VOLTAR ============");
//Console.WriteLine($"Você saiu da página: {paginaRetornada}");
//Console.WriteLine($"Página atual: {historicoNavegacao.Peek()}");

//Console.Write("Histórico restante:");

//foreach (var item in historicoNavegacao)
//{
//    Console.Write(item + " ");
//}

//Console.WriteLine();
//Console.WriteLine("=================================");


//DESAFIO 5

//string usuarioCorreto = "admin";
//string senhaCorreta = "123456";

//Console.Write("Digite o usuário: ");
//string usuarioDigitado = Console.ReadLine()!;

//Console.Write("Digite a senha: ");
//string senhaDigitada = Console.ReadLine()!;

//Console.WriteLine("---------------------------------------");

//if (usuarioDigitado == usuarioCorreto && senhaDigitada == senhaCorreta)
//{
//    Console.WriteLine(" Acesso Permitido! Bem-vindo ao sistema. ");
//}
//else
//{
//    Console.WriteLine(" Acesso Negado! Usuário ou senha inválidos. ");
//}

//Console.WriteLine("---------------------------------------");


//DESAFIO 6

//Console.WriteLine("=== Consulta de Preços ===");

//var dicionario = new Dictionary<string, double>();

//dicionario.Add("Mouse", 80);
//dicionario.Add("Teclado", 120);
//dicionario.Add("Monitor", 900);

//Console.Write("Digite o nome do produto que deseja consultar o preço: ");
//string produto = Console.ReadLine()!;

//if (dicionario.ContainsKey(produto))
//{
//    Console.WriteLine("O preço do produto {0} é: R$ {1}", produto, dicionario[produto]);
//}

//else
//{
//    Console.WriteLine("Produto não encontrado no dicionário.");
//}

//Console.WriteLine("======================================");


//DESAFIO 7

//Console.WriteLine("======= Cálculo do Total Gasto =======");
//Console.WriteLine();

//var lista = new List<string>();

//lista.Add("80");
//lista.Add("150");
//lista.Add("250");
//lista.Add("400");

//double totalgasto = 0;

//foreach (var item in lista)
//{
//    totalgasto += double.Parse(item);

//}
//Console.WriteLine("O total gasto é: R$" + totalgasto);
//var media = totalgasto / lista.Count;

//Console.WriteLine("A média de gasto é: R$" + media);

//if (media > 200)
//{
//    Console.WriteLine("Os gastos acima estão elevados.");
//}
//else
//{
//    Console.WriteLine("Os gastos estão na média.");
//}
//Console.WriteLine("======================================");


//DESAFIO 8

//Console.Write("Insira o valor da compra: ");
//double valorDaCompra = double.Parse(Console.ReadLine()!);
//Console.WriteLine();

//double valorFrete = CalcularFrete(valorDaCompra);

//double valorTotal = valorDaCompra + valorFrete;

//Console.WriteLine("========Resumo da Compra==========");
//Console.WriteLine();
//Console.WriteLine($"Valor da compra: R$ {valorDaCompra:F2}");

//Double CalcularFrete(double valor)
//{
//    if (valor > 300)
//    {
//        return 0;
//    }
//    else if (valor >= 200 && valor < 299)
//    {
//        return 10;
//    }
//    else
//    {
//        return 30;
//    }
//}

//Console.WriteLine($"Valor do frete: R$ {valorFrete:F2}");
//Console.WriteLine();
//Console.WriteLine("==================================");
//Console.WriteLine($"Valor total da compra: R$ {valorTotal:F2}");


//DESAFIO 9

//var chamado = new Queue<string>();

//Console.WriteLine("========== Lista de Chamados ==========");

//chamado.Enqueue("Impressora não funciona");
//chamado.Enqueue("Computador lento");
//chamado.Enqueue("Problema no e-mail");

//foreach (var item in chamado)
//{
//    Console.WriteLine("- " + item);
//}

//Console.WriteLine("=========================================");

//var atendido = chamado.Dequeue();
//Console.WriteLine("Chamado atendido: " + atendido);

//Console.WriteLine("Chamados restantes:");

//foreach (var item in chamado)
//{
//    Console.WriteLine("- " + item);
//}


//DESAFIO 10

//Console.Write("Digite o cargo do funcionário ( Admin, Gerente, funcionário): ");
//var cargoDigitado = Console.ReadLine()!;

//string cargo = cargoDigitado.ToLower();

//switch (cargo)
//{
//    case "admin":
//        Console.WriteLine("Acesso total ao sistema.");
//        break;

//    case "gerente":
//        Console.WriteLine("Permissão: Gerenciar a equipe e os relatórios");
//        break;

//    case "funcionario":
//        Console.WriteLine("Acesso restrito ao sistema.");
//        break;

//    default:
//        Console.WriteLine("Cargo inválido.");
//        break;
//}

