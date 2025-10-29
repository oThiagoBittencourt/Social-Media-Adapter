using System;
using System.Threading.Tasks;
using SocialMediaAdapter.Models;
using SocialMediaAdapter.Interfaces;

namespace SocialMediaAdapter.Strategies
{
    public interface IPublishStrategy
    {
        Task<Publicacao> ExecuteAsync(IPlatformAdapter adapter, Conteudo conteudo, DateTime? quando = null);
    }
}