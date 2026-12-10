
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using projetoIA.model;

namespace projetoIA.services
{
    public class OllamaService
    {
        private readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:11434/")
        };

        public async Task<string> EnviarMensagemAsync(
            List<ChatMessage> mensagens)
        {
            var requisicao = new
            {
                model = "llama3.2:latest",
                messages = mensagens,
                stream = false
            };

            var resposta = await _httpClient.PostAsJsonAsync(
                "api/chat",
                requisicao
            );

            resposta.EnsureSuccessStatusCode();

            string json = await resposta.Content.ReadAsStringAsync();

            using JsonDocument documento = JsonDocument.Parse(json);

            return documento.RootElement
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;
        }
    }
}
