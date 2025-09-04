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
    }
}
