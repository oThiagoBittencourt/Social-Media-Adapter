using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SocialMediaAdapter.Interfaces;
using SocialMediaAdapter.Adapters;
using SocialMediaAdapter.Models;

namespace SocialMediaAdapter.Factory
{
    public static class SocialMediaFactory
    {
        public static async Task<IPlatformAdapter> CreateAdapterAsync(string plataforma, IDictionary<string, string> config)
        {
            IPlatformAdapter adapter = plataforma.ToLower() switch
            {
                "twitter" => new TwitterAdapter(),
                "instagram" => new InstagramAdapter(),
                "linkedin" => new LinkedInAdapter(),
                "tiktok" => new TikTokAdapter(),
                _ => null
            };
            if (adapter == null) return null;
            var auth = await adapter.AuthenticateAsync(config);
            Console.WriteLine(auth.Sucesso ? $"[Factory] Adapter para {plataforma} criado e autenticado." : $"[Factory] Falha ao autenticar {plataforma}: {auth.Mensagem}");
            return adapter;
        }
    }
}
