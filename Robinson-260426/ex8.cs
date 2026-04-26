using System;

class ReservaHotel
{
    public string NomeHospede { get; set; }
    public int NumeroQuarto { get; set; }
    public int QuantidadeDiarias { get; set; }
    public double ValorDiaria { get; set; }
    public string Status { get; set; }

    public ReservaHotel(string nomeHospede, int numeroQuarto)
    {
        NomeHospede = string.IsNullOrWhiteSpace(nomeHospede) ? "Hóspede não informado" : nomeHospede;
        NumeroQuarto = numeroQuarto <= 0 ? 1 : numeroQuarto;
        QuantidadeDiarias = 1;
        ValorDiaria = 50;
        Status = "Ativa";
    }

    public ReservaHotel(string nomeHospede, int numeroQuarto, int quantidadeDiarias, double valorDiaria)
    {
        NomeHospede = string.IsNullOrWhiteSpace(nomeHospede) ? "Hóspede não informado" : nomeHospede;
        NumeroQuarto = numeroQuarto <= 0 ? 1 : numeroQuarto;
        QuantidadeDiarias = quantidadeDiarias <= 0 ? 1 : quantidadeDiarias;
        ValorDiaria = valorDiaria <= 0 ? 50 : valorDiaria;
        Status = "Ativa";
    }

    public double CalcularTotal()
    {
        return QuantidadeDiarias * ValorDiaria;
    }

    public void ExibirReserva()
    {
        Console.WriteLine("\n--- Reserva ---");
        Console.WriteLine("Hóspede: " + NomeHospede);
        Console.WriteLine("Quarto: " + NumeroQuarto);
        Console.WriteLine("Diárias: " + QuantidadeDiarias);
        Console.WriteLine("Valor da diária: " + ValorDiaria);
        Console.WriteLine("Status: " + Status);
    }

    public void AdicionarDiarias(int quantidade)
    {
        if (quantidade > 0)
        {
            QuantidadeDiarias += quantidade;
            Console.WriteLine("Diárias adicionadas!");
        }
        else
        {
            Console.WriteLine("Quantidade inválida!");
        }
    }

    public void CancelarReserva()
    {
        Status = "Cancelada";
    }

    public void ReativarReserva()
    {
        Status = "Ativa";
    }
}

class Program
{
    static void Main()
    {
        ReservaHotel r1 = new ReservaHotel("Carlos", 12);
        ReservaHotel r2 = new ReservaHotel("", -8, 0, -300);

        r1.ExibirReserva();
        r2.ExibirReserva();

        Console.WriteLine("\nTotal r1: " + r1.CalcularTotal());
        Console.WriteLine("Total r2: " + r2.CalcularTotal());

        r1.AdicionarDiarias(2);
        r1.ExibirReserva();

        r2.CancelarReserva();
        r2.ExibirReserva();

        r2.ReativarReserva();
        r2.ExibirReserva();
    }
}
