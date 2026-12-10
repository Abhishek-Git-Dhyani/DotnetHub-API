using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class AddArticleDto
    {
        public Guid ArticleId { get; set; }
        public string? ArticleHeader { get; set; }
        public string? ArticleDescription { get; set; }
        public DateTime ReleaseDate { get; set; }
        public TextBlock Blocktype { get; set; }
        public string? Title { get; set; }
        public IFormFile? Image { get; set; }
        public string Text { get; set; }
        public string? Code { get; set; }
        public string? Language { get; set; }
    }
}
