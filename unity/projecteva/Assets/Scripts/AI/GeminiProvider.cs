using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

public class GeminiProvider : IAIProvider
{
    private static readonly HttpClient client = new HttpClient();

    private const string MODEL = "gemini-3.5-flash";

    public async Task<string> GenerateReply(string systemPrompt, string userMessage)
    {
        string url =
            $"https://generativelanguage.googleapis.com/v1beta/models/{MODEL}:generateContent?key={Config.GeminiApiKey}";

        var request = new
        {
            system_instruction = new
            {
                parts = new[]
                {
                    new
                    {
                        text = systemPrompt
                    }
                }
            },

            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = userMessage
                        }
                    }
                }
            }
        };

        string json = JsonConvert.SerializeObject(request);

        var response = await client.PostAsync(
            url,
            new StringContent(json, Encoding.UTF8, "application/json"));

        string body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return "Gemini Error:\n" + body;
        }

        GeminiResponse result = JsonConvert.DeserializeObject<GeminiResponse>(body);

        if (result == null ||
            result.candidates == null ||
            result.candidates.Length == 0 ||
            result.candidates[0].content == null ||
            result.candidates[0].content.parts == null ||
            result.candidates[0].content.parts.Length == 0)
        {
            return "Sorry, I couldn't generate a reply.";
        }

        return result.candidates[0].content.parts[0].text;
    }
}

public class GeminiResponse
{
    public Candidate[] candidates;
}

public class Candidate
{
    public Content content;
}

public class Content
{
    public Part[] parts;
}

public class Part
{
    public string text;
}