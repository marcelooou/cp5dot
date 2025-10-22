using HashtagGeneratorApi.Contracts.Requests;
using HashtagGeneratorApi.Services;
using Microsoft.AspNetCore.Mvc; // Necessário para [FromBody] e IResult

var builder = WebApplication.CreateBuilder(args);

// --- 1. Configuração dos Serviços (Injeção de Dependência) ---

// Adiciona serviços para logging, configuração (appsettings.json), etc.
builder.Services.AddProblemDetails(); // Adiciona tratamento de erro padronizado

// Adiciona e configura o HttpClientFactory.
// Vamos criar um "cliente nomeado" para o Ollama.
builder.Services.AddHttpClient("OllamaClient", client =>
{
    // A URL base será lida da configuração, mas o endpoint exato (/api/generate)
    // será definido no serviço, pois podemos querer usar outros endpoints no futuro.

    // Definimos um timeout padrão para evitar que a API fique "presa"
    // indefinidamente se o Ollama demorar muito.
    client.Timeout = TimeSpan.FromSeconds(60);
});

// Registra nosso serviço de geração de hashtags.
// Quando um construtor pedir um 'IOllamaService', o container de DI
// fornecerá uma instância de 'OllamaService'.
builder.Services.AddScoped<IOllamaService, OllamaService>();

// --- 2. Construção da Aplicação ---
var app = builder.Build();

// --- 3. Configuração do Pipeline HTTP ---

// Redireciona HTTP para HTTPS (boa prática)
app.UseHttpsRedirection();

// Adiciona o middleware de tratamento de exceções.
// Isso garante que não vamos "vazar" exceções para o cliente.
app.UseExceptionHandler();
app.UseStatusCodePages();

// --- 4. Definição do Endpoint (Minimal API) ---

// Mapeia o endpoint POST /hashtags
app.MapPost("/hashtags", async (
    [FromBody] HashtagGenerationRequest request,
    IOllamaService ollamaService) =>
{
    // Usamos um try-catch para capturar qualquer erro de negócio ou
    // de comunicação com o Ollama (Critério de Aceitação: 400 em caso de erro).
    try
    {
        // Validação simples de entrada
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return Results.BadRequest(new { message = "O campo 'text' não pode ser vazio." });
        }

        if (string.IsNullOrWhiteSpace(request.Model))
        {
            return Results.BadRequest(new { message = "O campo 'model' não pode ser vazio." });
        }

        // Chama o serviço para fazer o trabalho pesado
        var response = await ollamaService.GenerateHashtagsAsync(request);

        // Retorna 200 OK com o JSON de resposta (Critério de Aceitação)
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        // Se algo der errado (ex: Ollama offline, modelo não gerou JSON, etc.),
        // retornamos um 400 Bad Request com uma mensagem útil.

        // Logamos o erro detalhado no console (para o desenvolvedor)
        app.Logger.LogError(ex, "Erro ao gerar hashtags: {ErrorMessage}", ex.Message);

        // Retornamos uma mensagem segura para o cliente
        return Results.BadRequest(new { message = $"Erro ao processar a requisição: {ex.Message}" });
    }
})
.WithName("GenerateHashtags") // Nome do endpoint (útil para HATEOAS, testes, etc.)
.WithDescription("Gera hashtags com base em um texto usando um modelo Ollama.");

// --- 5. Execução da Aplicação ---
app.Run();