namespace SPEEDYPHONEFIX.v2.Application.DTOs.Seo
{
    /// <summary>
    /// ViewModel representing the resolved SEO meta tags rendered in the frontend <head>.
    /// </summary>
    public class SeoMetaTagsViewModel
    {
        public string SectionName { get; set; } = string.Empty;
        public string Title { get; set; } = "SPEEDYPHONEFIX";
        public string Description { get; set; } = string.Empty;
        public string Keywords { get; set; } = string.Empty;
        public string Language { get; set; } = "sv";
    }
}
