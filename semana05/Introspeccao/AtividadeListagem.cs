using System;
using System.Collections.Generic;
using System.Threading;

class AtividadeListagem : Atividade
{
    private List<string> _prompts = new List<string>
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes pessoais?",
        "Quem são as pessoas que você ajudou esta semana?",
        "Quando você sentiu o Espírito Santo neste mês?",
        "Quem são alguns dos seus heróis pessoais?"
    };

    public AtividadeListagem()
        : base(
            "Listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área."
        )
    {
    }

    protected override void ExecutarAtividade()
    {
        Random aleatorio = new Random();
        Console.WriteLine(_prompts[aleatorio.Next(_prompts.Count)]);
        Console.WriteLine();
        Console.WriteLine("Comece a listar itens:");

        int quantidade = 0;
        DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());

        while (DateTime.Now < fim)
        {
            Console.Write("> ");
            string item = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(item))
            {
                quantidade++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Você listou {quantidade} itens.");
        Thread.Sleep(500);
    }
}
