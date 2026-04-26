using System;

class CalculadoraDeSalario
{
    public string NomeFuncionario;
    public double SalarioBase;
    public double SalarioFinal;

    public void ReceberDados()
    {
        Console.Write("Digite o nome do funcionário: ");
        NomeFuncionario = Console.ReadLine();

        Console.Write("Digite o salário base: ");
        SalarioBase = double.Parse(Console.ReadLine());

        // Inicialmente, o salário final começa igual ao base
        SalarioFinal = SalarioBase;
    }

    public void CalcularAumento(double percentual)
    {
        double aumento = SalarioFinal * (percentual / 100);
        SalarioFinal += aumento;

        Console.WriteLine("Aumento aplicado!");
    }

    public void CalcularDesconto(double percentual)
    {
        double desconto = SalarioFinal * (percentual / 100);
        SalarioFinal -= desconto;

        Console.WriteLine("Desconto aplicado!");
    }

    public void MostrarSalario()
    {
        Console.WriteLine("\n--- Dados do Funcionário ---");
        Console.WriteLine("Nome: " + NomeFuncionario);
        Console.WriteLine("Salário Base: " + SalarioBase);
        Console.WriteLine("Salário Final: " + SalarioFinal);
    }
}

class Program
{
    static void Main()
    {
        CalculadoraDeSalario calc = new CalculadoraDeSalario();

        calc.ReceberDados();

        // Passando parâmetros
        calc.CalcularAumento(10);   // aumento de 10%
        calc.CalcularDesconto(5);   // desconto de 5%

        calc.MostrarSalario();
    }
}
