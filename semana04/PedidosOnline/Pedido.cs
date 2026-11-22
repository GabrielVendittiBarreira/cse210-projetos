using System;
using System.Collections.Generic;
using System.Text;

class Pedido
{
    private List<Produto> _produtos;
    private Cliente _cliente;

    public Pedido(Cliente cliente)
    {
        _cliente = cliente;
        _produtos = new List<Produto>();
    }

    public void AdicionarProduto(Produto produto)
    {
        _produtos.Add(produto);
    }

    public decimal CalcularPrecoTotal()
    {
        decimal totalProdutos = 0;

        foreach (Produto produto in _produtos)
        {
            totalProdutos += produto.CalcularCustoTotal();
        }

        decimal custoEnvio = _cliente.EstaNosEUA() ? 5m : 35m;
        return totalProdutos + custoEnvio;
    }

    public string ObterEtiquetaEmbalagem()
    {
        StringBuilder etiqueta = new StringBuilder();

        foreach (Produto produto in _produtos)
        {
            etiqueta.AppendLine($"{produto.ObterNome()} ({produto.ObterId()})");
        }

        return etiqueta.ToString().TrimEnd();
    }

    public string ObterEtiquetaEnvio()
    {
        return $"{_cliente.ObterNome()}\n{_cliente.ObterEndereco().ObterEnderecoCompleto()}";
    }
}
