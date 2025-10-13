using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly List<ProductCategory> productCategoryList = new()
        {
            new ProductCategory(1, "Kaas", 1, 1), //"Kaas" belongs to category 1 "Zuivel"
            new ProductCategory(2, "Melk", 2, 1), //"Melk" belongs to category 1 "Zuivel"
            new ProductCategory(3, "Brood", 3, 3), //"Brood" belongs to category 3 "Bakkerij"
        };

        public List<ProductCategory> GetAll()
        {
            return productCategoryList;
        }

        public List<ProductCategory> GetAllOnCategoryId(int id)
        {
            return productCategoryList.Where(c => c.CategoryId == id).ToList();
        }

        public List<ProductCategory> Add(ProductCategory category)
        {
            productCategoryList.Add(category);
            return productCategoryList;
        }
    }
}
