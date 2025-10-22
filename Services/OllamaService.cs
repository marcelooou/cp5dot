using System.Text.Json;
using HashtagGeneratorApi.Contracts.Requests;
using HashtagGeneratorApi.Contracts.Responses;
using HashtagGeneratorApi.Services.Ollama;
using Microsoft.Extensions.Configuration; // Necessário para IConfiguration
using System.Net.Http; // Necessário para IHttpClientFactory
using System.Text; // Necessário para StringContent

namespace HashtagGeneratorApi.Services;

/// <summary>
/// Implementação do serviço que se comunica com a API do Ollama
/// para gerar as hashtags.
/// </summary>
public class OllamaService : IOllamaService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _ollamaBaseUrl;

    // Opções de serialização para usar camelCase nos nossos DTOs
    private static readonly JsonSerializerOptions _jsonSerializerOptions =
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    // Constantes para os valores padrão e máximo do 'count'
    private const int DefaultHashtagCount = 10;
    private const int MaxHashtagCount = 30;

    public OllamaService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;

        // Busca a URL base do Ollama do appsettings.json
        _ollamaBaseUrl = configuration["Ollama:BaseUrl"]
            ?? throw new InvalidOperationException("URL base do Ollama 'Ollama:BaseUrl' não está configurada.");
    }

    public async Task<HashtagGenerationResponse> GenerateHashtagsAsync(HashtagGenerationRequest request)
    {
        // 1. Validar e definir a contagem de hashtags (Critério de Aceitação)
        int count = request.Count.GetValueOrDefault(DefaultHashtagCount);
        if (count > MaxHashtagCount)
        {
            count = MaxHashtagCount;
        }
        if (count <= 0)
        {
            count = DefaultHashtagCount;
        }

        // 2. Construir o Prompt (A parte mais importante!)
        string prompt = BuildPrompt(request.Text, count);

        // 3. Criar a requisição para a API do Ollama
        var ollamaRequest = new OllamaGenerationRequest(
            Model: request.Model,
            Prompt: prompt
        );

        // 4. Chamar a API do Ollama
        var httpClient = _httpClientFactory.CreateClient("OllamaClient");

        var jsonRequest = JsonSerializer.Serialize(ollamaRequest, _jsonSerializerOptions);
        var httpContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

        HttpResponseMessage httpResponse;
        try
        {
            httpResponse = await httpClient.PostAsync(new Uri(_ollamaBaseUrl + "/api/generate"), httpContent);
        }
        catch (HttpRequestException ex)
        {
            // Trata erros de conexão com o Ollama (ex: serviço offline)
            throw new Exception($"Erro ao conectar com o Ollama. Verifique se o serviço está rodando em {_ollamaBaseUrl}. Detalhe: {ex.Message}");
        }

        if (!httpResponse.IsSuccessStatusCode)
        {
            // Trata erros da API do Ollama (ex: modelo não encontrado)
            var errorBody = await httpResponse.Content.ReadAsStringAsync();
            throw new Exception($"Erro da API do Ollama (Status: {httpResponse.StatusCode}): {errorBody}");
        }

        // 5. Deserializar a resposta principal do Ollama
        var responseBody = await httpResponse.Content.ReadAsStringAsync();
        var ollamaResponse = JsonSerializer.Deserialize<OllamaGenerationResponse>(responseBody, _jsonSerializerOptions);

        if (ollamaResponse == null || string.IsNullOrWhiteSpace(ollamaResponse.Response))
        {
            throw new Exception("Resposta do Ollama veio vazia ou em formato inesperado.");
        }

        // 6. Deserializar o JSON aninhado (o JSON gerado pelo *modelo*)
        OllamaResponseContent? structuredContent;
        try
        {
            // A propriedade 'response' é uma *string* que contém o JSON que queremos
            structuredContent = JsonSerializer.Deserialize<OllamaResponseContent>(ollamaResponse.Response, _jsonSerializerOptions);
        }
        catch (JsonException ex)
        {
            // O modelo falhou em gerar um JSON válido
            throw new Exception($"O modelo falhou em gerar um JSON válido. Resposta crua: {ollamaResponse.Response}. Erro: {ex.Message}");
        }

        if (structuredContent == null || structuredContent.Hashtags == null)
        {
            throw new Exception("O JSON gerado pelo modelo não contém a lista de 'hashtags' esperada.");
        }

        // 7. Limpar e formatar as hashtags (Critério de Aceitação)
        var cleanedHashtags = CleanAndValidateHashtags(structuredContent.Hashtags, count);

        // 8. Retornar a resposta final da nossa API
        return new HashtagGenerationResponse(
            Model: ollamaResponse.Model, // Usamos o modelo que o Ollama *realmente* usou
            Count: cleanedHashtags.Count,
            Hashtags: cleanedHashtags
        );
    }

    /// <summary>
    /// Cria o prompt focado em structured output (JSON).
    /// </summary>
    private string BuildPrompt(string text, int count)
    {
        // Esta instrução é crucial para o Ollama entender o formato JSON exato que queremos.
        return $@"
        Você é um assistente gerador de hashtags.
        Analise o texto a seguir e gere exatamente {count} hashtags relevantes.

        REGRAS IMPORTANTES:
        1. As hashtags devem começar com '#'.
        2. As hashtags não devem conter espaços (use CamelCase ou una as palavras).
        3. Não deve haver hashtags duplicadas.
        4. Retorne *APENAS* e *SOMENTE* um objeto JSON válido.
        5. O objeto JSON deve ter uma única chave chamada ""hashtags"", que contém um array de strings (as hashtags geradas).

        Não inclua nenhuma outra palavra, explicação, ou marcadores de código (como ```json) antes ou depois do JSON.

        TEXTO PARA ANÁLISE:
        ""{text}""

        JSON ESPERADO (exemplo):
        {{
          ""hashtags"": [""#Exemplo1"", ""#Exemplo2""]
        }}
        ";
    }

    /// <summary>
    /// Garante que a lista de hashtags segue os critérios de aceitação.
    /// </summary>
    private List<string> CleanAndValidateHashtags(List<string> rawHashtags, int expectedCount)
    {
        return rawHashtags
            // Garante que começa com # e remove espaços
            .Select(h => "#" + h.Replace("#", "").Replace(" ", "").Trim())
            // Remove duplicatas (insensível a maiúsculas/minúsculas)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            // Garante que não temos mais hashtags do que o solicitado
            .Take(expectedCount)
            .ToList();
    }
}