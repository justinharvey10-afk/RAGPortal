using Azure;
using Azure.AI.OpenAI;
using RAGSharp.Embeddings;

namespace RAGPortal.Services;

public class AzureOpenAiEmbeddingClient : IEmbeddingClient
{
    private readonly OpenAI.Embeddings.EmbeddingClient _embeddingClient;

    public AzureOpenAiEmbeddingClient(string endpoint, string apiKey, string deploymentName)
    {
        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey)
        );
        _embeddingClient = azureClient.GetEmbeddingClient(deploymentName);
    }

    public async Task<float[]> GetEmbeddingAsync(string text, string? model = null)
    {
        var result = await _embeddingClient.GenerateEmbeddingAsync(text);
        return result.Value.ToFloats().ToArray();
    }

    public async Task<IReadOnlyList<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts, string? model = null)
    {
        var embeddings = new List<float[]>();
        foreach (var text in texts)
        {
            var embedding = await GetEmbeddingAsync(text, model);
            embeddings.Add(embedding);
        }
        return embeddings;
    }
}






