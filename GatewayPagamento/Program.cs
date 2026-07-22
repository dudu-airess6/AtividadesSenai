using System;
using System.Collections.Generic;

// 1. ABSTRAÇÃO e ENCAPSULAMENTO
public abstract class Pagamento 
{
    // Encapsulamento: A propriedade só pode ser lida por fora, mas alterada por dentro (ou nas filhas)
    public string MetodoPagamento { get; protected set; }

    public Pagamento(string metodo)
    {
        MetodoPagamento = metodo;
    }

    // Método virtual: Tem um comportamento base, mas permite ser reescrito
    public virtual void Processar(double valor)
    {
        Console.WriteLine($"\n--- Processando via {MetodoPagamento} ---");
    }
}

// 2. HERANÇA e POLIMORFISMO
public class PagamentoCartao : Pagamento
{
    // O construtor chama o construtor da classe base (Pagamento)
    public PagamentoCartao() : base("Cartão de Crédito") { }

    // Polimorfismo: Reescrevendo o método para a regra do Cartão
    public override void Processar(double valor)
    {
        base.Processar(valor); // Chama o texto base
        double taxa = valor * 0.05;
        double valorFinal = valor + taxa;
        Console.WriteLine($"Valor Original: R$ {valor:F2}");
        Console.WriteLine($"Taxa (5%):      + R$ {taxa:F2}");
        Console.WriteLine($"Total a Pagar:  R$ {valorFinal:F2}");
    }
}

public class PagamentoBoleto : Pagamento
{
    public PagamentoBoleto() : base("Boleto Bancário") { }

    public override void Processar(double valor)
    {
        base.Processar(valor);
        // Regra do Boleto: Valor fixo, não sofre alteração de juros ou desconto
        Console.WriteLine($"Valor Original: R$ {valor:F2}");
        Console.WriteLine($"Taxas/Descontos: Nenhum");
        Console.WriteLine($"Total a Pagar:  R$ {valor:F2}");
    }
}

public class PagamentoPix : Pagamento
{
    public PagamentoPix() : base("PIX") { }

    public override void Processar(double valor)
    {
        base.Processar(valor);
        double desconto = valor * 0.05;
        double valorFinal = valor - desconto;
        Console.WriteLine($"Valor Original: R$ {valor:F2}");
        Console.WriteLine($"Desconto (5%):  - R$ {desconto:F2}");
        Console.WriteLine($"Total a Pagar:  R$ {valorFinal:F2}");
    }
}

// Execução
class Program
{
    static void Main()
    {
        double valorDaCompra = 100.00;

        // Abstração na prática: Uma lista genérica de "Pagamentos"
        List<Pagamento> formasDePagamento = new List<Pagamento>
        {
            new PagamentoCartao(),
            new PagamentoBoleto(),
            new PagamentoPix()
        };

        Console.WriteLine($"💰 VALOR DO CARRINHO: R$ {valorDaCompra:F2}");

        // O sistema não precisa saber QUAL é o pagamento, apenas pede para "Processar"
        foreach (var pagamento in formasDePagamento)
        {
            pagamento.Processar(valorDaCompra);
        }
    }
}