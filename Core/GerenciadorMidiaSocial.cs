using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Interfaces;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Factory;

namespace SocialMediaAdapter.Core
{
    public class GerenciadorMidiaSocial
    {
        private readonly IDictionary<string, IPlatformAdapter> _adapters = new Dictionary<string, IPlatformAdapter>(StringComparer.OrdinalIgnoreCase);

        public async Task RegistrarPlataformaAsync(string nome, IDictionary<string, string> config)
        {
            var adapter = await SocialMediaFactory.CreateAdapterAsync(nome, config);
            if (adapter != null) _adapters[nome] = adapter;
            else throw new InvalidOperationException($"Plataforma '{nome}' não suportada.");
        }

        public async Task<Publicacao> PublicarAsync(string plataforma, Conteudo conteudo, IPublishStrategy strategy, DateTime? quando = null)
        {
            if (!_adapters.TryGetValue(plataforma, out var adapter)) throw new KeyNotFoundException($"Adapter para '{plataforma}' não registrado.");
            return await strategy.ExecuteAsync(adapter, conteudo, quando);
        }

        public async Task<UnifiedResponse> ObterEstatisticasAsync(string plataforma, string postId)
        {
            if (!_adapters.TryGetValue(plataforma, out var adapter)) return new UnifiedResponse { Sucesso = false, Mensagem = "Plataforma não registrada" };
            return await adapter.GetStatsAsync(postId);
        }

        public IEnumerable<string> PlataformasRegistradas() => _adapters.Keys;
    }
}
