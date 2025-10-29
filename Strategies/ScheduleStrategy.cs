using System;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Interfaces;

namespace SocialMediaAdapter.Strategies
{
    public class ScheduleStrategy : IPublishStrategy
    {
        public async Task<Publicacao> ExecuteAsync(IPlatformAdapter adapter, Conteudo conteudo, DateTime? quando = null)
        {
            if (quando == null) throw new ArgumentException("Data de agendamento obrigatória para ScheduleStrategy");
            var res = await adapter.ScheduleAsync(conteudo, quando.Value);
            return new Publicacao
            {
                Plataforma = adapter.NomePlataforma,
                PostId = res.RawData?.GetHashCode().ToString() ?? Guid.NewGuid().ToString(),
                Data = quando.Value,
                Resultado = res
            };
        }
    }
}
