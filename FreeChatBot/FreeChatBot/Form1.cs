using System.Net.Http.Json;
using System.Text.Json;

namespace FreeChatBot;

public partial class Form1 : Form
{
    private const string Model = "gemini-3.5-flash-lite";
    private static readonly HttpClient HttpClient = new()
    {
        BaseAddress = new Uri("https://generativelanguage.googleapis.com/")
    };

    public Form1()
    {
        InitializeComponent();
    }

    private async void ButtonSend_Click(object sender, EventArgs e)
    {
        var prompt = TextBoxInput.Text.Trim();

        if (string.IsNullOrEmpty(prompt))
        {
            MessageBox.Show(
                "Please enter a prompt.",
                "Missing prompt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            TextBoxInput.Focus();
            return;
        }

        ButtonSend.Enabled = false;
        TextBoxOutput.Text = "Loading...";

        try
        {
            TextBoxOutput.Text = await GetGeminiResponseAsync(prompt);
        }
        catch (Exception exception)
        {
            TextBoxOutput.Text = $"Error: {exception.Message}";
        }
        finally
        {
            ButtonSend.Enabled = true;
        }
    }

    private static async Task<string> GetGeminiResponseAsync(string prompt)
    {
        var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "GEMINI_API_KEY is not set. Add it as an environment variable and restart the application.");
        }

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                maxOutputTokens = 500
            }
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"v1beta/models/{Model}:generateContent");
        request.Headers.Add("x-goog-api-key", apiKey);
        request.Content = JsonContent.Create(requestBody);

        using var response = await HttpClient.SendAsync(request);
        var responseJson = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseJson);
        var root = document.RootElement;

        if (!response.IsSuccessStatusCode)
        {
            var apiMessage = root.TryGetProperty("error", out var error) &&
                             error.TryGetProperty("message", out var message)
                ? message.GetString()
                : null;

            throw new HttpRequestException(
                apiMessage ?? $"Gemini returned HTTP {(int)response.StatusCode}.");
        }

        if (!root.TryGetProperty("candidates", out var candidates) ||
            candidates.GetArrayLength() == 0 ||
            !candidates[0].TryGetProperty("content", out var content) ||
            !content.TryGetProperty("parts", out var parts))
        {
            throw new InvalidOperationException(
                "Gemini did not return a text answer. The prompt may have been blocked by a safety filter.");
        }

        var answerParts = parts.EnumerateArray()
            .Where(part => part.TryGetProperty("text", out _))
            .Select(part => part.GetProperty("text").GetString())
            .Where(text => !string.IsNullOrWhiteSpace(text));

        var answer = string.Concat(answerParts);
        return string.IsNullOrWhiteSpace(answer)
            ? "Gemini returned an empty answer."
            : answer;
    }
}
