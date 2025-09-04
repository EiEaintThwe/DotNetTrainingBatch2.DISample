using DotNetTrainingBatch2.DISample.Database.AppDbContextModels;

namespace DotNetTrainingBatch2.DISample.DA
{
    public class ProductDataAccess
    {
        private readonly AppDbContext _db;

        public ProductDataAccess(AppDbContext db)
        {
            _db = db;
        }

        public List<TblProduct> GetProducts(int pageNo, int pageSize)
        {
            return _db.TblProducts
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToList();

        }
    }
}
