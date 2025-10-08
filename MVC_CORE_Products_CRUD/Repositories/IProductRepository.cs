using MVC_CORE_Products_CRUD.Models;

namespace MVC_CORE_Products_CRUD.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> DisplayAllProducts();
        Product DisplayProductById(int id);
        void AddNewProduct(Product product);
        void UpdateProduct(int id,Product product);
        void DeleteProduct(int id);
    }
}
