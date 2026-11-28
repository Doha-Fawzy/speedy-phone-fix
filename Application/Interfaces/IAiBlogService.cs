using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Ai;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    /// <summary>
    /// Service contract for AI-powered blog generation and translation using Google Gemini.
    /// </summary>
    public interface IAiBlogService
    {
        /// <summary>
        /// Generates a complete SEO-optimized Swedish blog post based on topic and keywords.
        /// </summary>
        Task<AiSwedishArticleDto> GenerateSwedishArticleAsync(string topic, string keywords);

        /// <summary>
        /// Translates a Swedish blog post into professional English, generating localized English slugs and metadata.
        /// </summary>
        Task<AiEnglishTranslationDto> TranslateToEnglishAsync(
            string svTitle, 
            string svContent, 
            string svExcerpt, 
            string svMetaTitle, 
            string svMetaDesc);

        /// <summary>
        /// Generates an editorial featured image for the blog post using DALL-E 3,
        /// downloads the temporary image stream, saves it locally to wwwroot/images/blog/,
        /// and returns the local relative URL.
        /// </summary>
        /// <param name="articleTitle">The generated blog article title used to formulate the prompt.</param>
        /// <returns>Local relative path of the saved image (e.g., /images/blog/guid.png).</returns>
        Task<string?> GenerateBlogImageAsync(string articleTitle);
    }
}
