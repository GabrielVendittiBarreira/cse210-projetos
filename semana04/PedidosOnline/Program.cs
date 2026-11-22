using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Endereco endereco1 = new Endereco(
            "Rua das Palmeiras, 120",
            "Provo",
            "Utah",
            "Estados Unidos"
        );
        Cliente cliente1 = new Cliente("Maria Silva", endereco1);

        Pedido pedido1 = new Pedido(cliente1);
        pedido1.AdicionarProduto(new Produto("Caderno", "C001", 8.50m, 2));
        pedido1.AdicionarProduto(new Produto("Caneta", "C002", 2.25m, 5));

        Endereco endereco2 = new Endereco(
            "Av. Paulista, 1000",
            "São Paulo",
            "São Paulo",
            "Brasil"
        );
        Cliente cliente2 = new Cliente("João Souza", endereco2);

        Pedido pedido2 = new Pedido(cliente2);
        pedido2.AdicionarProduto(new Produto("Moletom", "M001", 45.00m, 1));
        pedido2.AdicionarProduto(new Produto("Tênis", "T001", 120.00m, 1));
        pedido2.AdicionarProduto(new Produto("Meias", "M002", 12.00m, 3));

        List<Pedido> pedidos = new List<Pedido>
        {
            pedido1,
            pedido2
        };

        for (int i = 0; i < pedidos.Count; i++)
        {
            Pedido pedido = pedidos[i];

            Console.WriteLine($"PEDIDO {i + 1}");
            Console.WriteLine();
            Console.WriteLine("Etiqueta de embalagem:");
            Console.WriteLine(pedido.ObterEtiquetaEmbalagem());
            Console.WriteLine();
            Console.WriteLine("Etiqueta de envio:");
            Console.WriteLine(pedido.ObterEtiquetaEnvio());
            Console.WriteLine();
            Console.WriteLine($"Preço total: {pedido.CalcularPrecoTotal():C}");
            Console.WriteLine(new string('-', 40));
        }
    }
}