namespace Dotnethub_DataAccessLayer.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        public readonly IMongoCollection<T> _collection;
        public GenericRepository(MongoDbContext context, string collectionName)
        {
            _collection = context.GetCollection<T>(collectionName);
        }
        public async Task<IEnumerable<T>> GetAll()
        {
            return await _collection
                .Find(Builders<T>.Filter.Empty)
                .ToListAsync();
        }
        public async Task<T> GetbyId(Guid Id)
        {
            var filter = Builders<T>.Filter
                .Eq("_id", new BsonBinaryData(Id, GuidRepresentation.Standard));

            return await _collection
                .Find(filter)
                .FirstOrDefaultAsync();
        }
        public async Task Insert(T obj)
        {
            await _collection.InsertOneAsync(obj);
        }
        public async Task Update(Guid Id ,T obj)
        {
            var filter = Builders<T>.Filter.Eq("_id", new BsonBinaryData(Id, GuidRepresentation.Standard));

            await _collection.ReplaceOneAsync(filter, obj);
        }
        public async Task Delete(Guid Id)
        {
            var filter = Builders<T>.Filter.Eq("_id", new BsonBinaryData(Id, GuidRepresentation.Standard));

            await _collection.DeleteOneAsync(filter);
        }
    }
}
