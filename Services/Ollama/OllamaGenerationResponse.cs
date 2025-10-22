using System.Text.Json.Serialization;

namespace HashtagGeneratorApi.Services.Ollama;

/// <summary>
/// Modela a resposta principal recebida da API do Ollama (POST /api/generate)
/// quando "stream" é false.
/// </summary>
public record OllamaGenerationResponse
{
    /// <summary>
    /// O modelo que foi efetivamente usado para a geração.
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; init; } = string.Empty;

    /// <summary>
    /// A data e hora da criação da resposta.
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// A resposta do modelo. Quando format="json" é usado,
    /// este campo contém uma *string* que representa o JSON gerado.
    /// </summary>
    [JsonPropertyName("response")]
    public string Response { get; init; } = string.Empty;

    /// <summary>
    /// Indica se a geração foi concluída.
    /// </summary>
    [JsonPropertyName("done")]
    public bool Done { get; init; }

    // Nota: A API do Ollama retorna muitos outros campos de metadados
    // (total_duration, prompt_eval_count, etc.), mas não precisamos
    // mapeá-los se não formos usá-los. Estamos focados apenas no 'response'.
}