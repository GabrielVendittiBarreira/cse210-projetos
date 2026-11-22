class Produto
{
    private string _nome;
    private string _idProduto;
    private decimal _preco;
    private int _quantidade;

    public Produto(string nome, string idProduto, decimal preco, int quantidade)
    {
        _nome = nome;
        _idProduto = idProduto;
        _preco = preco;
        _quantidade = quantidade;
    }

    public string ObterNome()
    {
        return _nome;
    }

    public string ObterId()
    {
        return _idProduto;
    }

    public decimal CalcularCustoTotal()
    {
        return _preco * _quantidade;
    }
}
