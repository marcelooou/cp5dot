using System.Text.Json.Serialization;

namespace HashtagGeneratorApi.Services.Ollama;

/// <summary>
/// Modela o JSON que esperamos que o *modelo* Ollama gere internamente.
/// Esta será a estrutura do JSON que estará como string na propriedade "response"
/// da resposta principal do Ollama.
/// </summary>
public record OllamaResponseContent
{
    /// <summary>
    /// A lista de hashtags geradas pelo modelo.
    /// O JsonPropertyName garante que a deserialização funcione
    /// mesmo que o casing (maiúsculas/minúsculas) esteja diferente.
    /// </summary>
    [JsonPropertyName("hashtags")]
    public List<string> Hashtags { get; init; } = [];
}