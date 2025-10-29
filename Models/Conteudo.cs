namespace SocialMediaAdapter.Models
{
    public class Conteudo
    {
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public string MidiaUrl { get; set; }
        public override string ToString() => $"{Titulo}: {Texto} ({MidiaUrl})";
    }
}
