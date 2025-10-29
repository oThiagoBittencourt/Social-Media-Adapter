using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Interfaces;

namespace SocialMediaAdapter.Adapters
{
    public class InstagramAdapter : IPlatformAdapter
    {
        public string NomePlataforma => "Instagram";
        private string _accessToken;

        public async Task<UnifiedResponse> AuthenticateAsync(IDictionary<string, string> config)
        {
            await Task.Delay(50);
            if (config != null && config.ContainsKey("access_token"))
            {
                _accessToken = config["access_token"];
                return new UnifiedResponse { Sucesso = true, Mensagem = "Autenticado (Instagram)" };
            }
            return new UnifiedResponse { Sucesso = false, Mensagem = "Token ausente (Instagram)" };
        }

        public async Task<UnifiedResponse> PublishAsync(Conteudo conteudo)
        {
            await Task.Delay(120);
            if (string.IsNullOrEmpty(conteudo.MidiaUrl))
                return new UnifiedResponse { Sucesso = false, Mensagem = "Instagram exige mídia (simulação)" };
            var fake = new { media_id = Guid.NewGuid().ToString() };
            return new UnifiedResponse { Sucesso = true, Mensagem = "Publicado no Instagram", RawData = fake };
        }

        public async Task<UnifiedResponse> ScheduleAsync(Conteudo conteudo, DateTime quando)
        {
            await Task.Delay(50);
            var ticket = new { scheduleId = Guid.NewGuid().ToString(), when = quando };
            return new UnifiedResponse { Sucesso = true, Mensagem = "Agendamento criado (Instagram)", RawData = ticket };
        }

        public async Task<UnifiedResponse> GetStatsAsync(string postId)
        {
            await Task.Delay(60);
            var stats = new Estatisticas { PostId = postId, Curtidas = 250, Compartilhamentos = 30, Visualizacoes = 1200 };
            return new UnifiedResponse { Sucesso = true, Mensagem = "Estatísticas obtidas (Instagram)", RawData = stats };
        }
    }
}
