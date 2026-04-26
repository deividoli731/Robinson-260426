using System;

class Cliente
{
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Cidade { get; set; }

    public void ExibirDados()
    {
        Console.WriteLine("Cliente: " + Nome + " | CPF: " + Cpf + " | Cidade: " + Cidade);
    }

    public string RetornarApresentacao()
    {
        return "Cliente " + Nome + " da cidade de " + Cidade;
    }
}

class Vendedor
{
    public string Nome { get; set; }

    private string matricula;
    public string Matricula
    {
        get { return matricula; }
    }

    private double percentualComissao;
    public double PercentualComissao
    {
        get { return percentualComissao >= 0 ? percentualComissao : 0; }
        set { if (value >= 0) percentualComissao = value; }
    }

    public void GerarMatricula()
    {
        matricula = Nome + "10";
    }

    public void ExibirDados()
    {
        Console.WriteLine("Vendedor: " + Nome + " | Matrícula: " + Matricula + " | Comissão: " + PercentualComissao);
    }

    public double CalcularComissao(double valorPedido)
    {
        return valorPedido * (PercentualComissao / 100);
    }
}

class Produto
{
    public string Descricao { get; set; }

    private double precoUnitario;
    public double PrecoUnitario
    {
        get { return precoUnitario >= 0 ? precoUnitario : 0; }
        set { if (value >= 0) precoUnitario = value; }
    }

    private int quantidade;
    public int Quantidade
    {
        get { return quantidade > 0 ? quantidade : 1; }
        set { if (value > 0) quantidade = value; }
    }

    public void ExibirDados()
    {
        Console.WriteLine("Produto: " + Descricao + " | Preço: " + PrecoUnitario + " | Qtd: " + Quantidade);
    }

    public double CalcularSubtotal()
    {
        return PrecoUnitario * Quantidade;
    }
}

class Pagamento
{
    public string FormaPagamento { get; set; }

    private int parcelas;
    public int Parcelas
    {
        get { return parcelas >= 1 ? parcelas : 1; }
        set { if (value >= 1) parcelas = value; }
    }

    public void ExibirDados()
    {
        Console.WriteLine("Pagamento: " + FormaPagamento + " | Parcelas: " + Parcelas);
    }

    public bool ValidarPagamento()
    {
        return Parcelas >= 1;
    }

    public double CalcularAcrescimo(double valorBase)
    {
        if (Parcelas > 1)
            return valorBase + (valorBase * 0.05);
        return valorBase;
    }
}

class Entrega
{
    public string Endereco { get; set; }

    private double distanciaKm;
    public double DistanciaKm
    {
        get { return distanciaKm >= 0 ? distanciaKm : 0; }
        set { if (value >= 0) distanciaKm = value; }
    }

    public string TipoEntrega { get; set; }

    public void ExibirDados()
    {
        Console.WriteLine("Entrega: " + Endereco + " | Distância: " + DistanciaKm + "km | Tipo: " + TipoEntrega);
    }

    public double CalcularTaxaEntrega()
    {
        return DistanciaKm * 2;
    }
}

class Pedido
{
    private int numero;
    public int Numero
    {
        get { return numero; }
    }

    public Cliente Cliente { get; set; }
    public Vendedor Vendedor { get; set; }
    public Produto Produto { get; set; }
    public Pagamento Pagamento { get; set; }
    public Entrega Entrega { get; set; }

    public Pedido(int num)
    {
        numero = num;
    }

    public double CalcularValorFinal()
    {
        double subtotal = Produto.CalcularSubtotal();
        double comAcrescimo = Pagamento.CalcularAcrescimo(subtotal);
        double entrega = Entrega.CalcularTaxaEntrega();

        return comAcrescimo + entrega;
    }

    public double CalcularComissaoVendedor()
    {
        return Vendedor.CalcularComissao(Produto.CalcularSubtotal());
    }

    public void ExibirResumo()
    {
        Console.WriteLine("\n--- RESUMO DO PEDIDO ---");
        Console.WriteLine("Número: " + Numero);

        Cliente.ExibirDados();
        Vendedor.ExibirDados();
        Produto.ExibirDados();
        Pagamento.ExibirDados();
        Entrega.ExibirDados();

        Console.WriteLine("Valor Final: " + CalcularValorFinal());
        Console.WriteLine("Comissão do Vendedor: " + CalcularComissaoVendedor());
    }
}

class Program
{
    static void Main()
    {
        Cliente c = new Cliente { Nome = "João", Cpf = "123", Cidade = "SP" };

        Vendedor v = new Vendedor { Nome = "Carlos", PercentualComissao = 10 };
        v.GerarMatricula();

        Produto p = new Produto { Descricao = "Notebook", PrecoUnitario = 3000, Quantidade = 1 };

        Pagamento pg = new Pagamento { FormaPagamento = "Cartão", Parcelas = 2 };

        Entrega e = new Entrega { Endereco = "Rua A", DistanciaKm = 10, TipoEntrega = "Normal" };

        Pedido pedido = new Pedido(1)
        {
            Cliente = c,
            Vendedor = v,
            Produto = p,
            Pagamento = pg,
            Entrega = e
        };

        pedido.ExibirResumo();
    }
}
