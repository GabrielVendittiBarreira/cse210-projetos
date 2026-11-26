using System;
using System.Collections.Generic;

class AtividadeReflexao : Atividade
{
    private List<string> _experiencias = new List<string>
    {
        "Pense em uma ocasião em que você defendeu outra pessoa.",
        "Pense em uma ocasião em que você fez algo realmente difícil.",
        "Pense em uma ocasião em que você ajudou alguém necessitado.",
        "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
    };

    private List<string> _perguntas = new List<string>
    {
        "Por que essa experiência foi significativa para você?",
        "Você já fez algo assim antes?",
        "Como você começou?",
        "Como você se sentiu quando terminou?",
        "O que tornou esse momento diferente de outras vezes?",
        "Qual é a sua coisa favorita sobre essa experiência?",
        "O que você pode aprender com essa experiência?",
        "O que você aprendeu sobre si mesmo por meio dessa experiência?",
        "Como você pode manter essa experiência em mente no futuro?"
    };

    public AtividadeReflexao()
        : base(
            "Reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência."
        )
    {
    }

    protected override void ExecutarAtividade()
    {
        Random aleatorio = new Random();
        Console.WriteLine(_experiencias[aleatorio.Next(_experiencias.Count)]);
        Console.WriteLine();
        Console.WriteLine("Quando estiver pronto, pressione Enter.");
        Console.ReadLine();

        DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());
        Embaralhar(_perguntas);
        int indice = 0;

        while (DateTime.Now < fim)
        {
            Console.WriteLine();
            Console.WriteLine(_perguntas[indice % _perguntas.Count]);
            indice++;
            Console.Write("> ");
            Console.ReadLine();

            if (DateTime.Now < fim)
            {
                MostrarAnimacao(4);
            }
        }
    }

    private void Embaralhar(List<string> itens)
    {
        Random aleatorio = new Random();
        for (int i = itens.Count - 1; i > 0; i--)
        {
            int j = aleatorio.Next(i + 1);
            (itens[i], itens[j]) = (itens[j], itens[i]);
        }
    }
}
