using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Interfaces;

namespace SocialMediaAdapter.Adapters
{
    public class LinkedInAdapter : IPlatformAdapter
    {
        public string NomePlataforma => "LinkedIn";
        private string _clientId;

        public async Task<UnifiedResponse> AuthenticateAsync(IDictionary<string, string> config)
        {
            await Task.Delay(50);
            if (config != null && config.ContainsKey("client_id"))
            {
                _clientId = config["client_id"];
                return new UnifiedResponse { Sucesso = true, Mensagem = "Autenticado (LinkedIn)" };
            }
            return new UnifiedResponse { Sucesso = false, Mensagem = "Configuração inválida (LinkedIn)" };
        }

        public async Task<UnifiedResponse> PublishAsync(Conteudo conteudo)
        {
            await Task.Delay(90);
            var id = Guid.NewGuid().ToString();
            return new UnifiedResponse { Sucesso = true, Mensagem = $"Publicado no LinkedIn (id={id})", RawData = new { id } };
        }

        public async Task<UnifiedResponse> ScheduleAsync(Conteudo conteudo, DateTime quando)
        {
            await Task.Delay(30);
            return new UnifiedResponse { Sucesso = false, Mensagem = "LinkedIn (simulado) não suporta agendamento" };
        }

        public async Task<UnifiedResponse> GetStatsAsync(string postId)
        {
            await Task.Delay(70);
            var stats = new Estatisticas { PostId = postId, Curtidas = 42, Compartilhamentos = 5, Visualizacoes = 600 };
            return new UnifiedResponse { Sucesso = true, Mensagem = "Estatísticas obtidas (LinkedIn)", RawData = stats };
        }
    }
}
