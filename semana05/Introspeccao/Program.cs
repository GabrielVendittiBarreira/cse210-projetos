using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu");
            Console.WriteLine("  1. Atividade de respiração");
            Console.WriteLine("  2. Atividade de reflexão");
            Console.WriteLine("  3. Atividade de listagem");
            Console.WriteLine("  4. Sair");
            Console.Write("Selecione uma opção de 1 a 4: ");

            string opcao = Console.ReadLine();

            if (opcao == "1")
            {
                new AtividadeRespiracao().Executar();
            }
            else if (opcao == "2")
            {
                new AtividadeReflexao().Executar();
            }
            else if (opcao == "3")
            {
                new AtividadeListagem().Executar();
            }
            else if (opcao == "4")
            {
                break;
            }
            else
            {
                Console.WriteLine("Opção inválida.");
                Thread.Sleep(1000);
            }
        }

        // Elemento criativo: mantém o histórico das atividades concluídas nesta execução.
        Console.WriteLine();
        Console.WriteLine("Atividades concluídas nesta execução:");
        foreach (string registro in Atividade.ObterRegistros())
        {
            Console.WriteLine($"- {registro}");
        }
    }
}
