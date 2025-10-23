using HashtagGeneratorApi.Contracts.Requests;
using HashtagGeneratorApi.Services;
using Microsoft.AspNetCore.Mvc; // Necessário para [FromBody] e IResult

var builder = WebApplication.CreateBuilder(args);

// --- 1. Configuração dos Serviços (Injeção de Dependência) ---

// Adiciona tratamento de erros padronizado para respostas HTTP
builder.Services.AddProblemDetails(); 

// Configura HttpClientFactory para criar clientes HTTP reutilizáveis
builder.Services.AddHttpClient("OllamaClient", client =>
{
    // Timeout padrão de 60 segundos para evitar chamadas travadas
    client.Timeout = TimeSpan.FromSeconds(60);
});

// Registra o serviço de geração de hashtags para injeção de dependência
builder.Services.AddScoped<IOllamaService, OllamaService>();

// --- 2. Construção da Aplicação ---
var app = builder.Build();

// --- 3. Configuração do Pipeline HTTP ---

// Redireciona automaticamente HTTP para HTTPS
app.UseHttpsRedirection();

// Middleware para tratamento de exceções e respostas padronizadas
app.UseExceptionHandler();
app.UseStatusCodePages();

// --- 4. Definição do Endpoint (Minimal API) ---

// Endpoint POST /hashtags para gerar hashtags a partir de um texto
app.MapPost("/hashtags", async (
    [FromBody] HashtagGenerationRequest request,
    IOllamaService ollamaService) =>
{
    try
    {
        // Valida entrada: campo 'text' não pode ser vazio
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return Results.BadRequest(new { message = "O campo 'text' não pode ser vazio." });
        }

        // Valida entrada: campo 'model' não pode ser vazio
        if (string.IsNullOrWhiteSpace(request.Model))
        {
            return Results.BadRequest(new { message = "O campo 'model' não pode ser vazio." });
        }

        // Chama o serviço que gera as hashtags
        var response = await ollamaService.GenerateHashtagsAsync(request);

        // Retorna sucesso com o resultado em JSON
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        // Loga o erro detalhado para fins de debug
        app.Logger.LogError(ex, "Erro ao gerar hashtags: {ErrorMessage}", ex.Message);

        // Retorna uma mensagem segura de erro para o cliente
        return Results.BadRequest(new { message = $"Erro ao processar a requisição: {ex.Message}" });
    }
})
.WithName("GenerateHashtags") // Nome do endpoint (útil para testes e documentação)
.WithDescription("Gera hashtags com base em um texto usando um modelo Ollama.");

// --- 5. Execução da Aplicação ---
app.Run();
