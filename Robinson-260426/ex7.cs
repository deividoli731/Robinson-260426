using System;

class Filme
{
    public string Titulo { get; set; }
    public string Genero { get; set; }
    public int DuracaoMinutos { get; set; }
    public int Classificacao { get; set; }

    public Filme(string titulo, string genero, int duracaoMinutos, int classificacao)
    {
        Titulo = string.IsNullOrWhiteSpace(titulo) ? "Sem título" : titulo;

        Genero = string.IsNullOrWhiteSpace(genero) ? "Não informado" : genero;

        DuracaoMinutos = duracaoMinutos <= 0 ? 1 : duracaoMinutos;

        Classificacao = classificacao < 0 ? 0 : classificacao;
    }

    public void ExibirResumo()
    {
        Console.WriteLine("Título: " + Titulo);
        Console.WriteLine("Gênero: " + Genero);
        Console.WriteLine("Duração: " + DuracaoMinutos + " minutos");
        Console.WriteLine("Classificação: " + Classificacao + " anos\n");
    }

    public bool EhPermitido(int idadePessoa)
    {
        return idadePessoa >= Classificacao;
    }

    public void AlterarDuracao(int novaDuracao)
    {
        if (novaDuracao > 0)
        {
            DuracaoMinutos = novaDuracao;
            Console.WriteLine("Duração alterada com sucesso!");
        }
        else
        {
            Console.WriteLine("Valor inválido para duração!");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Cadastro do Filme 1:");
        Console.Write("Título: ");
        string t1 = Console.ReadLine();

        Console.Write("Gênero: ");
        string g1 = Console.ReadLine();

        Console.Write("Duração: ");
        int d1 = int.Parse(Console.ReadLine());

        Console.Write("Classificação: ");
        int c1 = int.Parse(Console.ReadLine());

        Filme filme1 = new Filme(t1, g1, d1, c1);

        Filme filme2 = new Filme("", "", -10, -5);

        Console.WriteLine("\n--- Filme 1 ---");
        filme1.ExibirResumo();

        Console.WriteLine("--- Filme 2 (com valores inválidos) ---");
        filme2.ExibirResumo();

        Console.WriteLine("Teste de idade:");
        Console.WriteLine("Idade 10 pode assistir? " + filme1.EhPermitido(10));
        Console.WriteLine("Idade 18 pode assistir? " + filme1.EhPermitido(18));

        Console.WriteLine("\nAlterando duração:");
        filme1.AlterarDuracao(120);
        filme1.AlterarDuracao(-5);

        filme1.ExibirResumo();
    }
}
