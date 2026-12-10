using Dotnethub_DataAccessLayer.Entities.ValueObjects;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class FullArticleDto
    {
        public Guid ArticleId { get; set; }
        public string ArticleHeader { get; set; }
        public string ArticleDescription { get; set; }
        public DateTime ReleaseDate { get; set; }
        public ICollection<ArticleBody> ArticleBody { get; set; } = new List<ArticleBody>();
    }
}
