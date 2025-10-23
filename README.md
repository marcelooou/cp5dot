# Marcelo Siqueira Bonfim, RM558254
# 🧠 Hashtag Generator API (.NET 8 + Ollama)

Este projeto é uma **Minimal API** em **.NET 8** que gera hashtags relevantes a partir de um texto, consumindo um **modelo de linguagem local (LLM)** através da API REST do **Ollama**.

O foco principal é demonstrar uma integração **robusta e limpa**, usando **HttpClientFactory** e **structured outputs (JSON)** do Ollama para garantir respostas formatadas.

---

## 🚀 Tecnologias Utilizadas

- **.NET 8** — Para a construção da Minimal API  
- **Ollama** — Para servir o modelo de linguagem localmente  
- **REST Client (VS Code)** — Para testes de API através do arquivo `.http`  

---

## ⚙️ Guia 

### 🧩 Passo 1

1. [.NET 8 SDK](https://dotnet.microsoft.com/download)
2. [Ollama](https://ollama.ai/)
3. [Visual Studio Code](https://code.visualstudio.com/)
4. Extensão **REST Client** (no VS Code Marketplace)

---

### 🤖 Passo 2: Configurar o Ollama

O **Ollama** é o servidor de IA que precisa estar rodando antes da API.

**Baixar o Modelo de IA:**  
```bash
ollama pull llama3.2:3b
```

**Iniciar o Servidor Ollama:**  
- **macOS:** abra o aplicativo `Ollama.app`.  
- **Linux/Windows:** execute no terminal:
  ```bash
  ollama serve
  ```

> 🔸 Mantenha este terminal aberto — o Ollama ouvirá na porta **11434**.

---

### 🧱 Passo 3: Clonar e Executar a API .NET

**Clonar o Repositório:**  
```bash
git clone https://github.com/marcelooou/CP5dotnet
cd HashtagGeneratorApi
```

**Executar a API:**  
```bash
dotnet run
```

O terminal mostrará algo como:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5151
```

> Anote essa URL (exemplo: `http://localhost:5151`) e mantenha o terminal aberto.

---

### 🧪 Passo 4: Testar com o Arquivo `.http`

Com a API e o Ollama rodando, abra o projeto no **VS Code** e localize o arquivo `api-tests.http`.

**Atualize a URL base:**  
No topo do arquivo, altere a variável `@host` para a URL anotada no passo anterior:

```http
@host = http://localhost:5151
```

**Executar o Teste:**  
Clique em **Send Request** acima do teste `# @name TesteSucesso`.  
Você verá a resposta **HTTP/1.1 200 OK** com o JSON contendo suas hashtags geradas.


