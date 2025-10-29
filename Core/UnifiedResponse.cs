namespace SocialMediaAdapter.Models
{
    public class UnifiedResponse
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
        public object RawData { get; set; }
        public override string ToString() => $"Sucesso={Sucesso}, Mensagem='{Mensagem}'";
    }
}
