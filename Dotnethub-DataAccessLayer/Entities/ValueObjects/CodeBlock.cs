namespace Dotnethub_DataAccessLayer.Entities.ValueObjects
{
    public class CodeBlock
    {
        public string Title { get; set; }
        public string Language { get; set; } = "text";
        public string Code { get; set; }
    }
}
