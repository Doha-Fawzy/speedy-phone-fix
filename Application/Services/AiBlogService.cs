using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SPEEDYPHONEFIX.v2.Application.DTOs.Ai;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    /// <summary>
    /// Service implementation for interacting with OpenAI API (gpt-4o-mini & DALL-E 3)
    /// to generate bilingual SEO content and featured images for the CMS Blog.
    /// </summary>
    public class AiBlogService : IAiBlogService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<AiBlogService> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private const string OpenAiEndpoint = "https://api.openai.com/v1/chat/completions";
        private const string OpenAiDalleEndpoint = "https://api.openai.com/v1/images/generations";
        private const string OpenAiModel = "gpt-4o-mini";

        public AiBlogService(
            HttpClient httpClient, 
            IConfiguration configuration, 
            ILogger<AiBlogService> logger,
            IWebHostEnvironment webHostEnvironment)
        {
            _httpClient = httpClient;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _apiKey = configuration["OpenAI:ApiKey"] 
                      ?? throw new InvalidOperationException("OpenAI API key is not configured in appsettings.json under 'OpenAI:ApiKey'.");
        }

        public async Task<AiSwedishArticleDto> GenerateSwedishArticleAsync(string topic, string keywords)
        {
            var prompt = $@"
Du är en expert på SEO-copywriting och en erfaren certifierad tekniker inom mobilreparation för 'Speedy Phone Fix', en ledande reparationskedja i Sverige.
Skapa ett fullständigt, engagerande och tekniskt auktoritativt blogginlägg på svenska om följande ämne:
Ämne: {topic}
Nyckelord: {keywords}

Riktlinjer och kvalitetskrav enligt Google E-E-A-T:
1. Roll & Expertis (Persona):
   - Agera som en expert SEO-copywriter och certifierad mobilreparationstekniker (Act as an expert SEO copywriter and smartphone repair technician).
   - Följ strikt Googles E-E-A-T-riktlinjer (Experience, Expertise, Authoritativeness, Trustworthiness): dela praktisk felsökning, verkliga reparationsinsikter, professionella tips och pålitliga råd som bygger förtroende hos läsaren.

2. Struktur & Semantisk HTML:
   - Skriv en omfattande, välstrukturerad och pedagogisk artikel formaterad i ren semantisk HTML (Write a comprehensive, engaging article using proper HTML semantic tags).
   - Använd <h2> och <h3> för logiska underrubriker som guidar läsaren (use <h2> and <h3> for subheadings).
   - Använd <ul> och <li> för checklistor, felsökningssteg eller punktlistor (<ul>/<li> for lists).
   - Använd <strong> för att framhäva viktiga råd och tekniska termer (<strong> for emphasis).
   - Använd INTE <html>, <head> eller <body> taggar.

3. Nyckelord & SEO:
   - Integrera de tillhandahållna nyckelorden på ett helt naturligt sätt i texten utan upprepning eller sökordsfyllning (Naturally integrate the provided keywords without keyword stuffing).
   - Inkludera 'Speedy Phone Fix' på ett naturligt och hjälpsamt sätt som lösningen för professionell reparation och originalreservdelar.

4. Meta Data & Tonalitet:
   - Inkludera en oemotståndlig, klickoptimerad 'metaDescription' (STRIKT max 155 tecken) formulerad för högsta möjliga klickfrekvens (CTR) i Googles sökresultat (Include a compelling, click-optimized Meta Description (max 155 characters)).
   - 'metaTitle': Koncis och klickoptimerad SEO-titel (max 60-70 tecken, max 160 tecken gräns).
   - Tonaliteten ska vara professionell, hjälpsam, trygg och naturligt anpassad för den svenska marknaden med korrekt svensk terminologi (Ensure the tone is professional, helpful, and localized for the Swedish market).

Specifika fältkrav för JSON:
1. 'title': Fängslande, SEO-optimerad svensk rubrik (max 200 tecken).
2. 'slug': Ren, SEO-vänlig svensk URL-slug med bindestreck (t.ex. 'byta-skarm-iphone-14-pro', max 150 tecken).
3. 'content': Fullständig artikel formaterad i ren semantisk HTML (<h2>, <h3>, <p>, <ul>, <li>, <strong>) med naturligt omnämnande av Speedy Phone Fix och dess expertis.
4. 'excerpt': Kort, kärnfull sammanfattning av artikeln (max 500 tecken).
5. 'metaTitle': Klickoptimerad SEO Meta Title med varumärkes- eller platsanknytning (max 160 tecken).
6. 'metaDescription': Klickoptimerad SEO Meta Description (strikt max 155 tecken).

Respond strictly in JSON format matching this structure:
{{
  ""title"": ""..."",
  ""slug"": ""..."",
  ""content"": ""..."",
  ""excerpt"": ""..."",
  ""metaTitle"": ""..."",
  ""metaDescription"": ""...""
}}";

            return await CallOpenAiAsync<AiSwedishArticleDto>(prompt, 
                "You are an elite SEO copywriter and master smartphone repair technician for Speedy Phone Fix. You strictly adhere to Google's E-E-A-T guidelines to craft authoritative, practical, and localized Swedish content. You must respond strictly in valid JSON format.");
        }

        public async Task<AiEnglishTranslationDto> TranslateToEnglishAsync(
            string svTitle, 
            string svContent, 
            string svExcerpt, 
            string svMetaTitle, 
            string svMetaDesc)
        {
            var prompt = $@"
You are a professional translator and SEO copywriter for 'Speedy Phone Fix'.
Translate the following Swedish blog article and its metadata into natural, engaging, professional English.

Original Swedish Content:
Title: {svTitle}
Content: {svContent}
Excerpt: {svExcerpt}
MetaTitle: {svMetaTitle}
MetaDescription: {svMetaDesc}

Requirements:
1. 'title': Compelling English title (max 200 chars).
2. 'slug': Clean SEO-friendly English URL slug using hyphens (e.g., 'how-to-fix-cracked-phone-screen', max 150 chars).
3. 'content': Complete translation in clean semantic HTML (keeping exact same <h2>, <h3>, <p>, <ul> structure). Do NOT include <html>, <head>, or <body> tags.
4. 'excerpt': Summary in English (max 500 chars).
5. 'metaTitle': SEO Meta Title in English (max 160 chars).
6. 'metaDescription': SEO Meta Description in English (max 250 chars).

Respond strictly in JSON format matching this structure:
{{
  ""title"": ""..."",
  ""slug"": ""..."",
  ""content"": ""..."",
  ""excerpt"": ""..."",
  ""metaTitle"": ""..."",
  ""metaDescription"": ""...""
}}";

            return await CallOpenAiAsync<AiEnglishTranslationDto>(prompt);
        }

        private async Task<T> CallOpenAiAsync<T>(string userPrompt, string? customSystemPrompt = null) where T : class, new()
        {
            var systemMessage = customSystemPrompt 
                ?? "You are an expert SEO copywriter and smartphone repair specialist for Speedy Phone Fix adhering to Google's E-E-A-T quality guidelines. You must respond strictly in valid JSON format.";

            var requestBody = new
            {
                model = OpenAiModel,
                messages = new[]
                {
                    new { role = "system", content = systemMessage },
                    new { role = "user", content = userPrompt }
                },
                response_format = new { type = "json_object" },
                temperature = 0.7
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, OpenAiEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.SendAsync(request);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("OpenAI API error ({StatusCode}): {Response}", response.StatusCode, responseString);
                    throw new HttpRequestException($"OpenAI API returned status {response.StatusCode}: {responseString}");
                }

                using var doc = JsonDocument.Parse(responseString);
                var root = doc.RootElement;
                
                var choices = root.GetProperty("choices");
                if (choices.GetArrayLength() == 0)
                {
                    throw new InvalidOperationException("OpenAI API returned no choices.");
                }

                var textResponse = choices[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (string.IsNullOrWhiteSpace(textResponse))
                {
                    throw new InvalidOperationException("OpenAI returned empty text content.");
                }

                var cleanJson = textResponse.Trim();
                if (cleanJson.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
                {
                    cleanJson = cleanJson.Substring(7);
                }
                else if (cleanJson.StartsWith("```", StringComparison.OrdinalIgnoreCase))
                {
                    cleanJson = cleanJson.Substring(3);
                }

                if (cleanJson.EndsWith("```", StringComparison.OrdinalIgnoreCase))
                {
                    cleanJson = cleanJson.Substring(0, cleanJson.Length - 3);
                }
                cleanJson = cleanJson.Trim();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = JsonSerializer.Deserialize<T>(cleanJson, options);
                return result ?? throw new InvalidOperationException("Failed to deserialize OpenAI JSON response.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while communicating with OpenAI API.");
                throw;
            }
        }

        public async Task<string?> GenerateBlogImageAsync(string articleTitle)
        {
            if (string.IsNullOrWhiteSpace(articleTitle))
                return null;

            var prompt = $"Create a high-quality, modern, and minimalist editorial illustration about: {articleTitle}. Concept: Smartphone and electronics repair. Style: Premium web asset, hyper-crisp details, isolated on a pure solid white background for optimal web compression, soft studio lighting. STRICTLY no text, no letters, no words, no clutter.";

            var requestBody = new
            {
                model = "chatgpt-image-latest",
                prompt = prompt,
                n = 1,
                size = "1024x1024"
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, OpenAiDalleEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.SendAsync(request);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("OpenAI DALL-E error ({StatusCode}): {Response}", response.StatusCode, responseString);
                    Console.WriteLine($"[DALL-E ERROR] Status: {response.StatusCode}, Response: {responseString}");
                    throw new HttpRequestException($"DALL-E API error ({response.StatusCode}): {responseString}");
                }

                using var doc = JsonDocument.Parse(responseString);
                var root = doc.RootElement;
                if (!root.TryGetProperty("data", out var dataArray) || dataArray.GetArrayLength() == 0)
                {
                    _logger.LogError("OpenAI DALL-E returned no data array. Full response: {Response}", responseString);
                    Console.WriteLine($"[DALL-E ERROR] No data array in response: {responseString}");
                    throw new InvalidOperationException($"DALL-E returned no images: {responseString}");
                }

                var firstItem = dataArray[0];
                string? b64Json = firstItem.TryGetProperty("b64_json", out var b64Element) ? b64Element.GetString() : null;
                string? tempUrl = firstItem.TryGetProperty("url", out var urlElement) ? urlElement.GetString() : null;

                if (string.IsNullOrWhiteSpace(b64Json) && string.IsNullOrWhiteSpace(tempUrl))
                {
                    throw new InvalidOperationException($"No 'url' or 'b64_json' found. Raw response: {responseString}");
                }

                // Save locally to wwwroot/images/blog/
                string webRootPath = _webHostEnvironment.WebRootPath 
                    ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
                string targetDir = Path.Combine(webRootPath, "images", "blog");

                if (!Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                string fileName = $"{Guid.NewGuid()}.png";
                string physicalPath = Path.Combine(targetDir, fileName);

                if (!string.IsNullOrWhiteSpace(b64Json))
                {
                    // Direct Base64 decode to disk
                    byte[] imageBytes = Convert.FromBase64String(b64Json);
                    await System.IO.File.WriteAllBytesAsync(physicalPath, imageBytes);
                }
                else if (!string.IsNullOrWhiteSpace(tempUrl))
                {
                    // Fallback: Download from temporary URL
                    var imageResponse = await _httpClient.GetAsync(tempUrl);
                    if (!imageResponse.IsSuccessStatusCode)
                    {
                        var imgErr = await imageResponse.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to download image from temp URL! Status: {StatusCode}, Response: {Response}", imageResponse.StatusCode, imgErr);
                        Console.WriteLine($"[DALL-E DOWNLOAD ERROR] Status: {imageResponse.StatusCode}, Response: {imgErr}");
                        throw new HttpRequestException($"Failed to download DALL-E image ({imageResponse.StatusCode}): {imgErr}");
                    }

                    using var stream = await imageResponse.Content.ReadAsStreamAsync();
                    using var fileStream = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None);
                    await stream.CopyToAsync(fileStream);
                }

                return $"/images/blog/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while generating or downloading DALL-E image for title: {Title}", articleTitle);
                Console.WriteLine($"[DALL-E EXCEPTION] Title: {articleTitle}, Message: {ex.Message}");
                throw;
            }
        }
    }
}
