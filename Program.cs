using atividade_2DS.AtividadeFilme;

class Program
{
    static void Main(string[] args)
    {

        Categoria A = new Categoria("Ação");
        Categoria B = new Categoria("Comédia");


        Filme filme1 = new Filme("Vingadores: Ultimato", 181, A );
        Filme filme2 = new Filme("O Auto da Compadecida", 104, B);
        Filme filme3 = new Filme("As Branquelas", 109, B);
        Filme filme4 = new Filme("Deadpool & Wolverine", 128, B);
        Filme filme5 = new Filme("Indiana Jones e a Última Cruzada", 187, A);


        filme1.Exibir();
        filme2.Exibir();
        filme3.Exibir();
        filme4.Exibir();
        filme5.Exibir();
    }
}

