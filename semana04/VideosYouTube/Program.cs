using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video(
            "Como Fazer Café na Prensa Francesa",
            "Café Todo Dia",
            420
        );
        video1.AdicionarComentario(new Comentario("Ana", "Explicação muito clara e fácil de seguir."));
        video1.AdicionarComentario(new Comentario("Lucas", "Agora vou tentar preparar meu café assim."));
        video1.AdicionarComentario(new Comentario("Mariana", "O tempo de infusão fez toda a diferença."));

        Video video2 = new Video(
            "Dicas de Organização para Estudar",
            "Aprenda Melhor",
            615
        );
        video2.AdicionarComentario(new Comentario("João", "Gostei muito da dica do cronograma."));
        video2.AdicionarComentario(new Comentario("Beatriz", "O método Pomodoro funciona bem para mim."));
        video2.AdicionarComentario(new Comentario("Carlos", "Vou adaptar essas dicas à minha rotina."));
        video2.AdicionarComentario(new Comentario("Rafaela", "Obrigado pelo conteúdo organizado."));

        Video video3 = new Video(
            "Trilha pelo Parque Nacional",
            "Aventuras ao Ar Livre",
            865
        );
        video3.AdicionarComentario(new Comentario("Pedro", "Que paisagem incrível!"));
        video3.AdicionarComentario(new Comentario("Lúcia", "Quais equipamentos você recomenda levar?"));
        video3.AdicionarComentario(new Comentario("Tiago", "Essa trilha entrou na minha lista."));

        List<Video> videos = new List<Video>
        {
            video1,
            video2,
            video3
        };

        foreach (Video video in videos)
        {
            Console.WriteLine($"Título: {video.Titulo}");
            Console.WriteLine($"Autor: {video.Autor}");
            Console.WriteLine($"Duração: {video.DuracaoSegundos} segundos");
            Console.WriteLine($"Número de comentários: {video.ObterNumeroComentarios()}");

            foreach (Comentario comentario in video.ObterComentarios())
            {
                Console.WriteLine($"  {comentario.Nome}: {comentario.Texto}");
            }

            Console.WriteLine();
        }
    }
}