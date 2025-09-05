using DotNetTrainingBatch2.DISample.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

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

        public async Task<int> AddProductAsync(TblProduct product)
        {
            await _db.TblProducts.AddAsync(product);
           var result =await _db.SaveChangesAsync();
            return result;
        }

        public async Task<int> UpdateProductAsync(TblProduct product)
        {
            var item =await _db.TblProducts.FirstOrDefaultAsync(x=> x.ProductId == product.ProductId);
            if (item is null)
            {
                throw new Exception("Product not found.");
                //return 0;
            }

            item.ProductCode = product.ProductCode;
            item.ProductName = product.ProductName;
            item.Price = product.Price;

            var result = await _db.SaveChangesAsync();
            return result;
        }

        public async Task<int> DeleteProductAsync(int productId)
        {
            var item = await _db.TblProducts.FirstOrDefaultAsync(x => x.ProductId == productId);
            if (item is null)
            {
                throw new Exception("Product not found.");
           
            }

            item.DeleteFlag = true;

            //_db.Remove(item);

            var result = await _db.SaveChangesAsync();
            return result;
        }

        public async Task<List<TblProduct>> GetProductsAsync(int pageNo, int pageSize)
        {
            var lst=await _db.TblProducts
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return lst;

        }
    }
}
