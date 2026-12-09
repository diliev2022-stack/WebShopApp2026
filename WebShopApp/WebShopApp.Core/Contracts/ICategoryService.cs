
using WebShopApp.Infrastructure.Data.Entities;

namespace WebShopApp.Core.Contracts
{
    public interface ICategoryService
    {
        List<Category> GetCategories();

        Category GetCategoryById(int categoryId);

        List<Product> GetProductsByCategory(int categoryId);
    }
}
