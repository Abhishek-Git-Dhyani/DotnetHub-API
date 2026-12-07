
namespace Dotnethub_DataAccessLayer.Repositories
{
    public class ExaminationRepository : GenericRepository<Examination>, IExaminationRepository 
    {
        public ExaminationRepository(MongoDbContext context) : base(context, "Examination")
        {
            
        }
    }
}
