using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly List<Category> categoryList;

        public CategoryRepository()
        {
            categoryList = new List<Category>
            {
                new Category(1, "Zuivel"),
                new Category(2, "Groente"),
                new Category(3, "Bakkerij"),
            };
        }

        public Category? Get(int id)
        {
            Category? category = categoryList.FirstOrDefault(c => c.Id == id);
            return category;
        }

        public List<Category> GetAll()
        {
            return categoryList;
        }
    }
}
