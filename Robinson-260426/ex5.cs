using System;

class Hospede
{
    public string Nome;
    public string Cpf;
    public string Telefone;

    public void ReceberDados()
    {
        Console.Write("Nome: ");
        Nome = Console.ReadLine();

        Console.Write("CPF: ");
        Cpf = Console.ReadLine();

        Console.Write("Telefone: ");
        Telefone = Console.ReadLine();
    }

    public void MostrarDados()
    {
        Console.WriteLine("\n--- Dados do Hóspede ---");
        Console.WriteLine("Nome: " + Nome);
        Console.WriteLine("CPF: " + Cpf);
        Console.WriteLine("Telefone: " + Telefone);
    }

    public void AtualizarTelefone(string novoTelefone)
    {
        Telefone = novoTelefone;
    }
}

class Reserva
{
    public int NumeroReserva;
    public int QuantidadeDiarias;
    public double ValorDiaria;
    public double ValorTotal;

    public void ReceberDadosReserva()
    {
        Console.Write("Número da reserva: ");
        NumeroReserva = int.Parse(Console.ReadLine());

        Console.Write("Quantidade de diárias: ");
        QuantidadeDiarias = int.Parse(Console.ReadLine());

        Console.Write("Valor da diária: ");
        ValorDiaria = double.Parse(Console.ReadLine());
    }

    public void CalcularTotal()
    {
        ValorTotal = QuantidadeDiarias * ValorDiaria;
    }

    public void AplicarDesconto(double percentual)
    {
        double desconto = ValorTotal * (percentual / 100);
        ValorTotal -= desconto;
    }

    public void MostrarReserva()
    {
        Console.WriteLine("\n--- Dados da Reserva ---");
        Console.WriteLine("Número: " + NumeroReserva);
        Console.WriteLine("Diárias: " + QuantidadeDiarias);
        Console.WriteLine("Valor da diária: " + ValorDiaria);
        Console.WriteLine("Valor total: " + ValorTotal);
    }
}

class Program
{
    static void Main()
    {
        Hospede h = new Hospede();
        Reserva r = new Reserva();

        h.ReceberDados();
        r.ReceberDadosReserva();

        r.CalcularTotal();
        r.AplicarDesconto(10);

        h.MostrarDados();
        r.MostrarReserva();

        Console.Write("\nNovo telefone: ");
        string novoTel = Console.ReadLine();
        h.AtualizarTelefone(novoTel);

        h.MostrarDados();
    }
}
