using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Interfaces;

namespace SocialMediaAdapter.Adapters
{
    public class TwitterAdapter : IPlatformAdapter
    {
        public string NomePlataforma => "Twitter";
        private string _bearerToken;

        public async Task<UnifiedResponse> AuthenticateAsync(IDictionary<string, string> config)
        {
            await Task.Delay(50);
            if (config != null && config.ContainsKey("bearer"))
            {
                _bearerToken = config["bearer"];
                return new UnifiedResponse { Sucesso = true, Mensagem = "Autenticado (Twitter)" };
            }
            return new UnifiedResponse { Sucesso = false, Mensagem = "Credenciais ausentes (Twitter)" };
        }

        public async Task<UnifiedResponse> PublishAsync(Conteudo conteudo)
        {
            await Task.Delay(100);
            var fakeId = Guid.NewGuid().ToString();
            var raw = new { id = fakeId, body = conteudo.Texto };
            return new UnifiedResponse { Sucesso = true, Mensagem = $"Publicado no Twitter (id={fakeId})", RawData = raw };
        }

        public async Task<UnifiedResponse> ScheduleAsync(Conteudo conteudo, DateTime quando)
        {
            await Task.Delay(30);
            return new UnifiedResponse { Sucesso = false, Mensagem = "Twitter API (simulada) não suporta agendamento" };
        }

        public async Task<UnifiedResponse> GetStatsAsync(string postId)
        {
            await Task.Delay(60);
            var stats = new Estatisticas { PostId = postId, Curtidas = 10, Compartilhamentos = 2, Visualizacoes = 123 };
            return new UnifiedResponse { Sucesso = true, Mensagem = "Estatísticas obtidas (Twitter)", RawData = stats };
        }
    }
}
