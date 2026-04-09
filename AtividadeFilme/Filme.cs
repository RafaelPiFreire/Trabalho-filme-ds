using atividade_ds_filme;
namespace atividade_ds_filme
{
    public class Filme : Midia
    {
        public Categoria Genero { get; set;}

        public Filme(string? titulo, int? duracao, Categoria genero) : base(titulo, duracao)
        {
            Genero = genero;
        }

        public void Exibir()
        {
            if (Titulo == "" || Titulo == null)
            {
                Console.WriteLine("Erro: Esse filme deve conter um título.");
            }
            else if (Duracao <= 0 || Duracao == null)
            {
                Console.WriteLine("Erro: A duração desse filme deve ser maior que zero.");
            }
            else
            {
                Console.WriteLine($"Filme: {Titulo} | Duracao: {Duracao}| Genero: {Genero.Nome}");
            }
        }
    }
}