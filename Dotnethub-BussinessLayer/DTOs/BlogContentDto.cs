using Dotnethub_DataAccessLayer.Enums;
using Microsoft.AspNetCore.Http;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class BlogContentDto
    {
        public Guid BlogId { get; set; }
        public BlockCategory Blocktype { get; set; }
        public string Text { get; set; }
        public IFormFile? Image { get; set; }
    }
}