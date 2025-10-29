using System;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Interfaces;

namespace SocialMediaAdapter.Strategies
{
    public class PublishNowStrategy : IPublishStrategy
    {
        public async Task<Publicacao> ExecuteAsync(IPlatformAdapter adapter, Conteudo conteudo, DateTime? quando = null)
        {
            var res = await adapter.PublishAsync(conteudo);
            return new Publicacao
            {
                Plataforma = adapter.NomePlataforma,
                PostId = res.RawData?.GetHashCode().ToString() ?? Guid.NewGuid().ToString(),
                Data = DateTime.UtcNow,
                Resultado = res
            };
        }
    }
}
