using WEBAPI_Core_Projections.Models;

namespace WEBAPI_Core_Projections.Repositories
{
    public class ProductRepository : IProductRepository
    {

        //initializing collection with some records 
        private static readonly List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price = 55000, Category = "Electronics" },
        new Product { Id = 2, Name = "Keyboard", Price = 1200, Category = "Electronics" },
        new Product { Id = 3, Name = "Chair", Price = 2500, Category = "Furniture" },
        new Product { Id = 4, Name = "Notebook", Price = 50, Category = "Stationery" }
    };

        public IEnumerable<Product> GetAll()
        {
           return _products;
        }
    }
}
