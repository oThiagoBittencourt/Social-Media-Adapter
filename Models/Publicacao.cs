using System;

namespace SocialMediaAdapter.Models
{
    public class Publicacao
    {
        public string Plataforma { get; set; }
        public string PostId { get; set; }
        public DateTime Data { get; set; }
        public UnifiedResponse Resultado { get; set; }
    }
}
