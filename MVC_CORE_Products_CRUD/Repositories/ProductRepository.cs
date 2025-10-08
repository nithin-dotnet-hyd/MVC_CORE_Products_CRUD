using MVC_CORE_Products_CRUD.Models;

namespace MVC_CORE_Products_CRUD.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public static List<Product> _products = new List<Product>();
        
        public void AddNewProduct(Product product)
        {

            product.Id = _products.Any() ? _products.Max(x => x.Id) + 1 : 1;

            _products.Add(product);
        }

        public void DeleteProduct(int id)
        {
            var prod = _products.FirstOrDefault(x => x.Id == id);
            if (prod != null)
            {
                _products.Remove(prod);
            }
        }

        public IEnumerable<Product> DisplayAllProducts()
        {
            return _products;
        }

        public Product DisplayProductById(int id)
        {
            var prod = _products.FirstOrDefault(x => x.Id == id);
            return prod;  
        }

        public void UpdateProduct(int id, Product product)
        {
            var prod = _products.FirstOrDefault(x=>x.Id == id);
            if (prod != null)
            {
                prod.Name = product.Name;
                prod.Price = product.Price;
            }
        }
    }
}
