using RAGSharp.IO;
using RAGSharp.RAG;
using RAGSharp.Stores;

namespace RAGPortal.Services;

public class ChatService
{
    private readonly List<ChatMessage> _conversation = [];

    public IReadOnlyList<ChatMessage> GetConversation() => _conversation.AsReadOnly();

    public async Task AddMessage(string role, string content)
    {
        //load doc
        var docs = await new FileLoader().LoadAsync("data\\sample.txt");

        // Create RAG retriever with Azure OpenAI embeddings
        var retriever = new RagRetriever(
            embeddings: new AzureOpenAiEmbeddingClient(
                endpoint: "https://oai-rag-general-doc-search.openai.azure.com",
                apiKey: "DQcrQwHWKMx62VQqmJeW3KxjT7lU7du2LLgjviE8k8R6cTdVFQCuJQQJ99CBACmepeSXJ3w3AAAAACOGqCpr",
                deploymentName: "text-embedding-ada-002"
            ),
            store: new InMemoryVectorStore()
        );

        //ingest
        await retriever.AddDocumentsAsync(docs);

        //search
        var results = await retriever.Search("quantum mechanics", topK: 3);
        foreach (var r in results)
            Console.WriteLine($"{r.Score:F2}: {r.Content}");
        
        _conversation.Add(new ChatMessage
        {
            Role = role,
            Content = content,
            Timestamp = DateTime.UtcNow
        });
    }

    public void ClearConversation()
    {
        _conversation.Clear();
    }
}


