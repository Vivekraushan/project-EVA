using System.Threading.Tasks;

public interface IAIProvider
{
    Task<string> GenerateReply(string systemPrompt, string userMessage);
}