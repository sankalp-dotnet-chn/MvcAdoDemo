using System.Collections.Generic;
using MvcAdoDemo.Models;

namespace MvcAdoDemo.Data
{
    public interface IProductRepository
    {
        List<Product> GetAll();
        Product GetById(int id);
        int Create(Product product);
        bool Update(Product product);
        bool Delete(int id);
    }
}
