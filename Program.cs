using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Core;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Strategies;

namespace SocialMediaAdapter
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            var gerenciador = new GerenciadorMidiaSocial();

            // Configurações simuladas para cada plataforma
            var configs = new Dictionary<string, IDictionary<string, string>>
            {
                ["Twitter"] = new Dictionary<string, string> { ["bearer"] = "TOKEN_TWITTER" },
                ["Instagram"] = new Dictionary<string, string> { ["access_token"] = "TOKEN_INSTAGRAM" },
                ["LinkedIn"] = new Dictionary<string, string> { ["client_id"] = "CLIENT_ID_LINKEDIN" },
                ["TikTok"] = new Dictionary<string, string> { ["api_key"] = "API_KEY_TIKTOK" }
            };

            // Registrar todas as plataformas
            foreach (var kvp in configs)
            {
                await gerenciador.RegistrarPlataformaAsync(kvp.Key, kvp.Value);
            }

            // Criar conteúdo de teste
            var conteudo = new Conteudo
            {
                Titulo = "Campanha de Marketing",
                Texto = "Confira nossa nova campanha!",
                MidiaUrl = "https://meusite.com/imagem.jpg"
            };

            // Estratégias
            var publicarAgora = new PublishNowStrategy();
            var agendar = new ScheduleStrategy();

            // Publicar imediatamente no Twitter
            var pubTwitter = await gerenciador.PublicarAsync("Twitter", conteudo, publicarAgora);
            Console.WriteLine($"Twitter -> {pubTwitter.Resultado}");

            // Agendar no Instagram para daqui a 1 hora
            var pubInstagram = await gerenciador.PublicarAsync("Instagram", conteudo, agendar, DateTime.UtcNow.AddHours(1));
            Console.WriteLine($"Instagram -> {pubInstagram.Resultado}");

            // Publicar no LinkedIn
            var pubLinkedIn = await gerenciador.PublicarAsync("LinkedIn", conteudo, publicarAgora);
            Console.WriteLine($"LinkedIn -> {pubLinkedIn.Resultado}");

            // Agendar no TikTok
            var pubTikTok = await gerenciador.PublicarAsync("TikTok", conteudo, agendar, DateTime.UtcNow.AddHours(2));
            Console.WriteLine($"TikTok -> {pubTikTok.Resultado}");

            // Obter estatísticas de uma postagem do Twitter
            var statsTwitter = await gerenciador.ObterEstatisticasAsync("Twitter", pubTwitter.PostId);
            Console.WriteLine($"Estatísticas Twitter -> {statsTwitter}");
        }
    }
}
