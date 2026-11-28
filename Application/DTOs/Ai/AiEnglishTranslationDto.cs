using System.Text.Json.Serialization;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Ai
{
    /// <summary>
    /// Data Transfer Object representing the AI-translated English blog article.
    /// </summary>
    public class AiEnglishTranslationDto
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("slug")]
        public string Slug { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty; // Semantic HTML matching Swedish structure

        [JsonPropertyName("excerpt")]
        public string? Excerpt { get; set; }

        [JsonPropertyName("metaTitle")]
        public string? MetaTitle { get; set; }

        [JsonPropertyName("metaDescription")]
        public string? MetaDescription { get; set; }
    }
}
