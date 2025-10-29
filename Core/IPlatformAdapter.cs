using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;

namespace SocialMediaAdapter.Interfaces
{
    public interface IPlatformAdapter
    {
        string NomePlataforma { get; }
        Task<UnifiedResponse> AuthenticateAsync(IDictionary<string, string> config);
        Task<UnifiedResponse> PublishAsync(Conteudo conteudo);
        Task<UnifiedResponse> ScheduleAsync(Conteudo conteudo, DateTime quando);
        Task<UnifiedResponse> GetStatsAsync(string postId);
    }
}
