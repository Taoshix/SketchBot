using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;

namespace SketchBot.Models
{
    public static class DiscordBots
    {
        private static readonly HttpClient DblHttpClient = new HttpClient();

        public static async Task UpdateDblStatsAsync(int servercount, ulong botId)
        {
            Config config = Config.Load();
            if (string.IsNullOrWhiteSpace(config.DblApiKey))
            {
                Console.WriteLine("Top.gg stats update skipped: SKETCHBOT_DBL_API_KEY is not configured.");
                return;
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"https://top.gg/api/bots/{botId}/stats");
            request.Headers.TryAddWithoutValidation("Authorization", config.DblApiKey);
            request.Content = new StringContent(
                JsonConvert.SerializeObject(new { server_count = servercount }),
                Encoding.UTF8,
                "application/json");

            try
            {
                using var response = await DblHttpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    if (responseBody.Length > 500)
                    {
                        responseBody = responseBody.Substring(0, 500);
                    }
                    Console.WriteLine(
                        $"Top.gg stats update failed with HTTP {(int)response.StatusCode} ({response.StatusCode}): {responseBody}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Top.gg stats update request failed: {ex.Message}");
            }
        }
        public static async Task UpdateDiscordBotsGgStatsAsync(int servercount, ulong botId)
        {
            try
            {
                Config config = Config.Load();
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("Authorization", config.DbggApiKey);
                var json = JsonConvert.SerializeObject(new { guildCount = servercount });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync($"https://discord.bots.gg/api/v1/bots/{botId}/stats", content);
                var responseText = await response.Content.ReadAsStringAsync();
                Console.WriteLine(responseText);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
