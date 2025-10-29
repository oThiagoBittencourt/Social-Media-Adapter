using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Interfaces;

namespace SocialMediaAdapter.Adapters
{
    public class TikTokAdapter : IPlatformAdapter
    {
        public string NomePlataforma => "TikTok";
        private string _apiKey;

        public async Task<UnifiedResponse> AuthenticateAsync(IDictionary<string, string> config)
        {
            await Task.Delay(50);
            if (config != null && config.ContainsKey("api_key"))
            {
                _apiKey = config["api_key"];
                return new UnifiedResponse { Sucesso = true, Mensagem = "Autenticado (TikTok)" };
            }
            return new UnifiedResponse { Sucesso = false, Mensagem = "API key ausente (TikTok)" };
        }

        public async Task<UnifiedResponse> PublishAsync(Conteudo conteudo)
        {
            await Task.Delay(150);
            if (string.IsNullOrEmpty(conteudo.MidiaUrl))
                return new UnifiedResponse { Sucesso = false, Mensagem = "TikTok exige vídeo (simulação)" };
            var id = Guid.NewGuid().ToString();
            return new UnifiedResponse { Sucesso = true, Mensagem = $"Publicado no TikTok (id={id})", RawData = new { id } };
        }

        public async Task<UnifiedResponse> ScheduleAsync(Conteudo conteudo, DateTime quando)
        {
            await Task.Delay(40);
            return new UnifiedResponse { Sucesso = true, Mensagem = "Agendamento criado (TikTok simulado)", RawData = new { scheduleId = Guid.NewGuid().ToString(), when = quando } };
        }

        public async Task<UnifiedResponse> GetStatsAsync(string postId)
        {
            await Task.Delay(80);
            var stats = new Estatisticas { PostId = postId, Curtidas = 500, Compartilhamentos = 120, Visualizacoes = 20000 };
            return new UnifiedResponse { Sucesso = true, Mensagem = "Estatísticas obtidas (TikTok)", RawData = stats };
        }
    }
}
