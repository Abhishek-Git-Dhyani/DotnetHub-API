using Dotnethub_DataAccessLayer.Enums;
using Microsoft.AspNetCore.Http;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class ArticleContentDto
    {
        public Guid ArticleId { get; set; }
        public BlockCategory Blocktype { get; set; }
        public string Text { get; set; }
        public IFormFile? Image { get; set; }
    }
}
