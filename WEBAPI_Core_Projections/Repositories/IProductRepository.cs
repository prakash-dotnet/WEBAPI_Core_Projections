using WEBAPI_Core_Projections.Models;

namespace WEBAPI_Core_Projections.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
    }
}
