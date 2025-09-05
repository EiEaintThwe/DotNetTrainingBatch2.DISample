using DotNetTrainingBatch2.DISample.DA;
using DotNetTrainingBatch2.DISample.Database.AppDbContextModels;

namespace DotNetTrainingBatch2.DISample.BL
{
    public class ProductService
    {
        private readonly ProductDataAccess _productDataAccess;

        public ProductService(ProductDataAccess productDataAccess)
        {
            _productDataAccess = productDataAccess;
        }

        public List<TblProduct> GetProducts(int pageNo, int pageSize)
        {
           if(pageNo == 0)
            {
                throw new Exception("Page number cannot be zero.");
            }

            if (pageSize == 0)
            {
                throw new Exception("Page size cannot be zero.");
            }

            return _productDataAccess.GetProducts(pageNo, pageSize);

        }

        public async Task<List<TblProduct>> GetProductsAsync(int pageNo, int pageSize)
        {
            if (pageNo == 0)
            {
                throw new Exception("Page number cannot be zero.");
            }

            if (pageSize == 0)
            {
                throw new Exception("Page size cannot be zero.");
            }

            return await _productDataAccess.GetProductsAsync(pageNo, pageSize);

        }

        public async Task<int> AddProductAsync(TblProduct product)
        {
            if (product is null) 
            {
                //throw new ArgumentNullException(nameof(product),"Product cannot be null");
                throw new Exception("Product cannot be null.");
               
            }
            var result = await _productDataAccess.AddProductAsync(product);
            return result;

        }

        public async Task<int> UpdateProductAsync(TblProduct product)
        {
            if (product.ProductId == 0)
            {
               
                throw new Exception("Invalid product ID.");

            }
            var result = await _productDataAccess.UpdateProductAsync(product);
            return result;

        }

        public async Task<int> DeleteProductAsync(int productId)
        {
            if (productId == 0)
            {

                throw new Exception("Invalid product ID.");

            }
            var result = await _productDataAccess.DeleteProductAsync(productId);
            return result;

        }
    }
}
