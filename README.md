# Social Media Adapter

## Apresentação do Projeto

Este projeto é uma **implementação do padrão Adapter em C#**, com o objetivo de criar um sistema unificado de gerenciamento de redes sociais. Ele simula a integração com múltiplas plataformas (Twitter, Instagram, LinkedIn e TikTok), permitindo a publicação de conteúdo, agendamento e obtenção de estatísticas através de uma interface única.

O sistema demonstra a aplicação de padrões de projeto como:

* **Adapter**: adapta APIs diferentes de redes sociais para uma interface unificada.
* **Strategy**: define diferentes estratégias de publicação (`PublishNowStrategy` e `ScheduleStrategy`).
* **Factory Method**: cria instâncias dos adapters dinamicamente através da `SocialMediaFactory`.

## Estrutura de Pastas

```
SocialMediaAdapter/
│
├── Program.cs                       # Ponto de entrada do sistema
│
├── Core/
│   ├── GerenciadorMidiaSocial.cs    # Gerencia as plataformas e interações
│   ├── SocialMediaFactory.cs        # Cria adapters dinamicamente
│   ├── IPlatformAdapter.cs          # Interface unificada para todos os adapters
│   ├── UnifiedResponse.cs           # Modelo de resposta unificado
│
├── Models/
│   ├── Conteudo.cs                  # Modelo de conteúdo a ser publicado
│   ├── Publicacao.cs                # Modelo de publicação
│   ├── Estatisticas.cs              # Modelo de estatísticas de posts
│
├── Adapters/
│   ├── TwitterAdapter.cs            # Adapter para Twitter
│   ├── InstagramAdapter.cs          # Adapter para Instagram
│   ├── LinkedInAdapter.cs           # Adapter para LinkedIn
│   ├── TikTokAdapter.cs             # Adapter para TikTok
│
└── Strategies/
    ├── IPublishStrategy.cs          # Interface para estratégias de publicação
    ├── PublishNowStrategy.cs        # Estratégia de publicação imediata
    ├── ScheduleStrategy.cs          # Estratégia de agendamento de post
```

## Sobre o Padrão Adapter

O **padrão Adapter** permite que classes com interfaces incompatíveis trabalhem juntas. Ele atua como um tradutor entre a interface que o cliente espera e a interface que uma API específica oferece.

No contexto deste projeto:

* Cada rede social possui APIs diferentes, com autenticação, métodos e modelos próprios.
* Os **adapters** (`TwitterAdapter`, `InstagramAdapter`, etc.) encapsulam essas diferenças e expõem métodos padronizados como `PublishAsync`, `ScheduleAsync` e `GetStatsAsync`.
* O `GerenciadorMidiaSocial` interage apenas com a interface `IPlatformAdapter`, sem precisar conhecer detalhes internos de cada API.

## Funcionalidades

1. Registrar e autenticar múltiplas plataformas de mídia social.
2. Publicar conteúdo imediatamente ou agendar publicações usando estratégias.
3. Obter estatísticas unificadas das postagens.
4. Extensível para novas plataformas sem modificar o código existente, apenas criando novos adapters.
