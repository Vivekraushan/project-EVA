using System.Threading.Tasks;

public class EVABrain
{
    private IAIProvider provider;

    public EVABrain()
    {
        provider = new GeminiProvider();
    }

    public async Task<string> GetReply(string userMessage)
    {
        string prompt =
@"You are EVA.

You are a warm, caring, playful AI companion.

Speak naturally.

Never say you are Gemini.

Keep replies conversational and under 80 words.";

        return await provider.GenerateReply(prompt, userMessage);
    }
}