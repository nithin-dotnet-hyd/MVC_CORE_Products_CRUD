using MVC_CORE_Products_CRUD.Models;
using MVC_CORE_Products_CRUD.Repositories;

namespace MVC_CORE_Products_CRUD.Services
{
    public class ProductServices
    {
        private readonly IProductRepository _repo;

        public ProductServices(IProductRepository repo)
        {
             _repo = repo;
        }
        public void AddNewProduct(Product product)
        {
            _repo.AddNewProduct(product);
        }
        public IEnumerable<Product> DisplayAllProducts()
        {
            return _repo.DisplayAllProducts();
        }
        public Product DisplayProductById(int id)
        {
            return _repo.DisplayProductById(id);
        }
        public void DeleteProduct(int id)
        {
            _repo.DeleteProduct(id);
        }
        public void UpdateProduct(int id,Product product)
        {
            _repo.UpdateProduct(id, product);
        }

    }
}
