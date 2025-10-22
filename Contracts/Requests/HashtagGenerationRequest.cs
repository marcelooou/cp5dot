namespace HashtagGeneratorApi.Contracts.Requests;

/// <summary>
/// Define o corpo da requisição (payload) esperado pelo endpoint POST /hashtags.
/// Usamos 'int?' (nullable int) para o Count, permitindo-nos verificar
/// se o cliente enviou o valor ou não.
/// </summary>
/// <param name="Text">O texto base para a geração das hashtags.</param>
/// <param name="Count">O número desejado de hashtags. Opcional.</param>
/// <param name="Model">O nome do modelo Ollama a ser usado (ex: "llama3.2:3b").</param>
public record HashtagGenerationRequest(
    string Text,
    int? Count,
    string Model
);