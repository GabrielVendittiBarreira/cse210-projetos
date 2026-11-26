using System;

class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao()
        : base(
            "Respiração",
            "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração."
        )
    {
    }

    protected override void ExecutarAtividade()
    {
        DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());
        bool inspirar = true;

        while (DateTime.Now < fim)
        {
            Console.WriteLine(inspirar ? "Inspire..." : "Expire...");
            inspirar = !inspirar;
            MostrarContagemRegressiva(4);
            Console.WriteLine();
        }
    }
}
