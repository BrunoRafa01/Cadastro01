using Cadastro01;
using System.Text.Json;

namespace Cadastro01
{
    public class PessoaRepository
    {
        private readonly string _caminhoArquivo = "banco_dados.json";

        
        public List<Pessoa> LerPessoas()
        {
           
            if (!File.Exists(_caminhoArquivo))
                return new List<Pessoa>();

            string jsonString = File.ReadAllText(_caminhoArquivo);

            return JsonSerializer.Deserialize<List<Pessoa>>(jsonString) ?? new List<Pessoa>();
        }

       
        public void SalvarPessoas(List<Pessoa> pessoas)
        {
            var options = new JsonSerializerOptions { WriteIndented = true }; 
            string jsonString = JsonSerializer.Serialize(pessoas, options);

            File.WriteAllText(_caminhoArquivo, jsonString);
        }

        
        public void Adicionar(Pessoa pessoa)
        {
            var lista = LerPessoas();
            
            pessoa.Id = lista.Any() ? lista.Max(p => p.Id) + 1 : 1;

            lista.Add(pessoa);
            SalvarPessoas(lista);
        }

  
        public void Listar()
        {
            var lista = LerPessoas();
            Console.WriteLine("\n--- Lista de Pessoas ---");
            foreach (var p in lista)
            {
                Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} | Email: {p.Email} | Senha: {p.Senha}");
            }
            Console.WriteLine("------------------------\n");
        }
    }
}