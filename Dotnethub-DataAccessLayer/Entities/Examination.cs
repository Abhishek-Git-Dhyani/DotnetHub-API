using Dotnethub_DataAccessLayer.Entities.ValueObjects;
using Dotnethub_DataAccessLayer.Enums;

namespace Dotnethub_DataAccessLayer.Entities
{
    public class Examination
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid TopicId { get; set;  }
        public string Header { get; set; }
        public string Description { get; set; }
        public ICollection<Questions> Questions { get; set; }
    }

    public class Questions
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid Id { get; set; }
        public QuestionCategory QuestionType { get; set; }
        public string Question { get; set; }
        public CodeBlock? Code { get; set; }
        public Option[] Options { get; set; }
        public int Answer { get; set; }

    }
}
