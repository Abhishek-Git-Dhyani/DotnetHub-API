namespace Dotnethub_DataAccessLayer.Entities
{
    public class Article
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid ArticleId { get; set; } = Guid.NewGuid();
        public string ArticleHeader { get; set; }
        public string ArticleDescription { get; set; }
        public DateTime ReleaseDate { get; set; }
        public ICollection<ArticleBody> Articlebody { get; set; } = new List<ArticleBody>();
    }
}
