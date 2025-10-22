namespace HashtagGeneratorApi.Contracts.Responses;

/// <summary>
/// Define o corpo da resposta (payload) de sucesso do endpoint POST /hashtags.
/// </summary>
/// <param name="Model">O modelo do Ollama que foi usado na geração.</param>
/// <param name="Count">A contagem final de hashtags retornadas.</param>
/// <param name="Hashtags">A lista de hashtags geradas.</param>
public record HashtagGenerationResponse(
    string Model,
    int Count,
    List<string> Hashtags
);