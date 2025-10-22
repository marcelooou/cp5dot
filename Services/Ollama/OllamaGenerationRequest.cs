using System.Text.Json.Serialization;

namespace HashtagGeneratorApi.Services.Ollama;

/// <summary>
/// Define a requisição (payload) que será enviada para a API do Ollama (POST /api/generate).
/// </summary>
/// <param name="Model">O nome do modelo a ser usado (ex: "llama3.2:3b").</param>
/// <param name="Prompt">A instrução completa para o modelo.</param>
/// <param name="Format">Instrui o Ollama a garantir que a resposta seja JSON. (Requisito)</param>
/// <param name="Stream">Define como "false" para receber a resposta completa de uma vez. (Requisito)</param>
public record OllamaGenerationRequest(
    [property: JsonPropertyName("model")] string Model,
    [property: JsonPropertyName("prompt")] string Prompt,
    [property: JsonPropertyName("format")] string Format = "json",
    [property: JsonPropertyName("stream")] bool Stream = false
);