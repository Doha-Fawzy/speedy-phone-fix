using System.ComponentModel.DataAnnotations;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Seo
{
    /// <summary>
    /// DTO for creating and updating SEO metadata per page section.
    /// </summary>
    public class SeoRecordUpsertDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Section name is required.")]
        [MaxLength(100, ErrorMessage = "Section name cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-z0-9\-]+$", ErrorMessage = "Section name must be lowercase alphanumeric with hyphens (e.g., 'home', 'kontakt-oss').")]
        public string SectionName { get; set; } = string.Empty;

        // Swedish Language Metadata (Primary)
        [MaxLength(200, ErrorMessage = "Swedish Title cannot exceed 200 characters.")]
        public string? TitleSv { get; set; }

        [MaxLength(500, ErrorMessage = "Swedish Description cannot exceed 500 characters.")]
        public string? DescriptionSv { get; set; }

        [MaxLength(500, ErrorMessage = "Swedish Keywords cannot exceed 500 characters.")]
        public string? KeywordsSv { get; set; }

        // English Language Metadata (Secondary)
        [MaxLength(200, ErrorMessage = "English Title cannot exceed 200 characters.")]
        public string? TitleEn { get; set; }

        [MaxLength(500, ErrorMessage = "English Description cannot exceed 500 characters.")]
        public string? DescriptionEn { get; set; }

        [MaxLength(500, ErrorMessage = "English Keywords cannot exceed 500 characters.")]
        public string? KeywordsEn { get; set; }
    }
}
