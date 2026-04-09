using atividade_ds_filme;
namespace atividade_ds_filme

{
    public class Midia
    {
        public string? Titulo { get; set;}
        public int? Duracao { get; set;}

        public Midia(string? titulo, int? duracao)
        {
            Titulo = titulo;
            Duracao = duracao;
        }
    }
}