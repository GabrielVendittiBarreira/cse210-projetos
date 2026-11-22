using System.Collections.Generic;

class Video
{
    public string Titulo { get; }
    public string Autor { get; }
    public int DuracaoSegundos { get; }

    private List<Comentario> _comentarios = new List<Comentario>();

    public Video(string titulo, string autor, int duracaoSegundos)
    {
        Titulo = titulo;
        Autor = autor;
        DuracaoSegundos = duracaoSegundos;
    }

    public void AdicionarComentario(Comentario comentario)
    {
        _comentarios.Add(comentario);
    }

    public int ObterNumeroComentarios()
    {
        return _comentarios.Count;
    }

    public List<Comentario> ObterComentarios()
    {
        return _comentarios;
    }
}
