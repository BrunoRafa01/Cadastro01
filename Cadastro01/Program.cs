using Cadastro01;
using Cadastro01;

class Program
{
    static void Main(string[] args)
    {
        var repo = new PessoaRepository();
        bool rodando = true;

        while (rodando)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEMA DE CADASTRO ===");
            Console.WriteLine("1. Adicionar Pessoa");
            Console.WriteLine("2. Listar Pessoas");
            Console.WriteLine("3. Sair");
            Console.Write("Escolha uma opção: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Digite o Nome: ");
                    string? nome = Console.ReadLine();

                    Console.Write("Digite o Email: ");
                    string? email = Console.ReadLine();

                    Console.Write("Digite a Senha: ");
                    string? senha = Console.ReadLine();
              
                    var novaPessoa = new Pessoa { Nome = nome, Email = email, Senha = senha };

                    repo.Adicionar(novaPessoa);
                    Console.WriteLine("Pessoa cadastrada com sucesso!");
                    Console.ReadKey();
                    break;

                case "2":
                    repo.Listar();
                    Console.WriteLine("Pressione qualquer tecla para voltar...");
                    Console.ReadKey();
                    break;

                case "3":
                    rodando = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}