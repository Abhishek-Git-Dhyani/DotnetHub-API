
namespace Dotnethub_DataAccessLayer.Repositories
{
    public class UserRepository : GenericRepository<Users> , IUserRepository
    {
        private readonly IMongoCollection<Users> users;
        public UserRepository(MongoDbContext context) : base(context, "Users")
        {
            this.users = context.GetCollection<Users>("Users");
        }

        public async Task<Users> GetUserByName(string name)
        {
            return await users.Find(x => x.UserName == name).FirstOrDefaultAsync();
        }
    }
}
