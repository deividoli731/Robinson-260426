using System;

class Aluno
{
    public string RA;
    public string Nome;
    public double NotaProva;
    public double NotaTrabalho;
    public double NotaFinal;

    public void ReceberDados()
    {
        Console.Write("Digite o RA: ");
        RA = Console.ReadLine();

        Console.Write("Digite o Nome: ");
        Nome = Console.ReadLine();

        Console.Write("Digite a Nota da Prova: ");
        NotaProva = double.Parse(Console.ReadLine());

        Console.Write("Digite a Nota do Trabalho: ");
        NotaTrabalho = double.Parse(Console.ReadLine());
    }

    public void CalcularMedia()
    {
        NotaFinal = NotaProva + NotaTrabalho;
    }

    public bool CalcularNotaFinal()
    {
        double mediaMinima = 7.0;

        if (NotaFinal >= mediaMinima)
        {
            Console.WriteLine("Aluno aprovado direto!");
            return true;
        }
        else
        {
            double falta = mediaMinima - NotaFinal;
            Console.WriteLine("Precisa tirar " + falta + " na prova final.");
            return false;
        }
    }

    public void ImprimirNotaFinal()
    {
        Console.WriteLine("Nota Final: " + NotaFinal);
    }
}

class Program
{
    static void Main()
    {
        Aluno aluno = new Aluno();

        aluno.ReceberDados();
        aluno.CalcularMedia();
        aluno.ImprimirNotaFinal();
        aluno.CalcularNotaFinal();
    }
}
