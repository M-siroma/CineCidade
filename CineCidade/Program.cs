// See https://aka.ms/new-console-template for more information
using CineCidade;

Cliente cliente = new Cliente();
Sessao sessao = new Sessao();

Console.Write("Digite seu nome: ");
cliente.Nome = Console.ReadLine().ToUpper();

Console.Write("Digite sua idade: ");
cliente.Idade = int.Parse(Console.ReadLine());

Console.Write("Digite a quantidade de ingressos: ");
sessao.QuantidadeIngressos = int.Parse(Console.ReadLine());

Console.Write("Digite o cupom de desconto: ");
sessao.CupomDesconto = Console.ReadLine();

Console.WriteLine($"Nome do cliente: {cliente.Nome}");
Console.WriteLine($"Idade: {cliente.Idade} anos");
Console.WriteLine($"Preço bruto: R${sessao.CalcularPreco()}");
Console.WriteLine($"Preço final: R${sessao.CalcularPrecoComDesconto()}");
Console.WriteLine($"Sessão noturna: {sessao.EhSessaoNoturna(cliente.Idade)}");
