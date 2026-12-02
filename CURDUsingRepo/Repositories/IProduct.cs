using CURDUsingRepo.Models;
using System;
using System.Collections.Generic;

namespace CURDUsingRepo.Repositories
{
    public interface IProduct
    {
        List<Product> GetProducts();
        List<Product> GetByCategory(Int64 cid);
        Product GetByProductByID(Int64 id); 
        void CreateProduct(Product product);    
        void UpdateProduct(Product product);
        void DeleteProduct(Int64 id);   
    }
}
