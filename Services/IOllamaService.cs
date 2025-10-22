using HashtagGeneratorApi.Contracts.Requests;
using HashtagGeneratorApi.Contracts.Responses;

namespace HashtagGeneratorApi.Services;

/// <summary>
/// Define o contrato para o serviço de geração de hashtags.
/// Isso permite desacoplar a lógica de negócio da API
/// e facilita a injeção de dependência e os testes.
/// </summary>
public interface IOllamaService
{
    /// <summary>
    /// Gera hashtags com base em um texto, uma contagem e um modelo especificado.
    /// </summary>
    /// <param name="request">O DTO contendo o texto, a contagem opcional e o modelo.</param>
    /// <returns>Um DTO de resposta contendo as hashtags geradas.</returns>
    Task<HashtagGenerationResponse> GenerateHashtagsAsync(HashtagGenerationRequest request);
}