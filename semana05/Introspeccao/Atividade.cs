using System;
using System.Collections.Generic;
using System.Threading;

abstract class Atividade
{
    private string _nome;
    private string _descricao;
    private int _duracaoSegundos;
    private static List<string> _registros = new List<string>();

    protected Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public void Executar()
    {
        Console.Clear();
        ExibirInicio();
        Console.Write("Quantos segundos você gostaria de realizar esta atividade? ");
        string entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out _duracaoSegundos) || _duracaoSegundos <= 0)
        {
            Console.WriteLine("Informe uma duração válida em segundos.");
            Thread.Sleep(1500);
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Prepare-se para começar...");
        MostrarContagemRegressiva(3);

        ExecutarAtividade();
        ExibirFim();
    }

    protected abstract void ExecutarAtividade();

    private void ExibirInicio()
    {
        Console.WriteLine($"Atividade: {_nome}");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();
    }

    private void ExibirFim()
    {
        Console.WriteLine();
        Console.WriteLine("Muito bem! Você fez um ótimo trabalho!");
        MostrarAnimacao(3);
        Console.WriteLine();
        Console.WriteLine($"Você concluiu: {_nome}");
        Console.WriteLine($"Duração: {_duracaoSegundos} segundos");
        _registros.Add($"{_nome} — {_duracaoSegundos} segundos");
        MostrarAnimacao(3);
    }

    protected void MostrarContagemRegressiva(int segundos)
    {
        for (int restante = segundos; restante > 0; restante--)
        {
            Console.Write(restante);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    protected void MostrarAnimacao(int segundos)
    {
        char[] caracteres = { '|', '/', '-', '\\' };
        DateTime fim = DateTime.Now.AddSeconds(segundos);
        int indice = 0;

        while (DateTime.Now < fim)
        {
            Console.Write(caracteres[indice]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            indice = (indice + 1) % caracteres.Length;
        }
    }

    protected void ExecutarAteDuracao(int duracao, Action mostrarAtividade)
    {
        DateTime fim = DateTime.Now.AddSeconds(duracao);

        while (DateTime.Now < fim)
        {
            mostrarAtividade();
        }
    }

    public static List<string> ObterRegistros()
    {
        return new List<string>(_registros);
    }

    public static void Registrar(string registro)
    {
        _registros.Add(registro);
    }

    protected int ObterDuracao()
    {
        return _duracaoSegundos;
    }
}
