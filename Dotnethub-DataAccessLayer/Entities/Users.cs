using Dotnethub_DataAccessLayer.Enums;

namespace Dotnethub_DataAccessLayer.Entities
{
    public class Users
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid UserId { get; set; }
        public UserType UserType { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public byte[] Password { get; set; }
        public byte[] PasswordSalt { get; set; }
    }
}
