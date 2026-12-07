using System.Security.Cryptography;
using System.Text;

namespace Dotnethub_DataAccessLayer.Data
{
    public static class DataSeed
    {
        public static async Task SeedUserDataAsync(IMongoDatabase database)
        {
            var userCollection = database.GetCollection<Users>("Users");

            var exist = await userCollection.Find(_ => true).AnyAsync();

            if (!exist)
            {
                var hmac = new HMACSHA512();

                var password = hmac.ComputeHash(Encoding.UTF8.GetBytes("@Lenovok200"));
                var salt = hmac.Key;

                var OneAboveAll = new Users()
                {
                    UserId = Guid.NewGuid(),
                    Email = "01.abhihek.dhyani@gmail.com",
                    UserName = "Abhishek Dhyani",
                    Password = password,
                    PasswordSalt = salt,
                    UserType = UserType.Administrator
                };

                await userCollection.InsertOneAsync(OneAboveAll);

                Console.WriteLine("MongoDb : Usercollection successfully seeded");
            }
        }
    }
}
