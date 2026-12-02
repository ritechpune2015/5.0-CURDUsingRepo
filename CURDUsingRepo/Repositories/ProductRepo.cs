using CURDUsingRepo.Context;
using CURDUsingRepo.Models;
using System.Collections.Generic;
using System.Linq;

namespace CURDUsingRepo.Repositories
{
    public class ProductRepo : IProduct
    {
        CompanyContext cc;
        public ProductRepo(CompanyContext _cc)
        {
            cc = _cc;
        }

        public void CreateProduct(Product product)
        {
             this.cc.Products.Add(product);
             this.cc.SaveChanges();
        }

        public void DeleteProduct(long id)
        {
            //var prod = this.cc.Products.SingleOrDefault(p=>p.ProductID==id);
            var prod=this.cc.Products.Find(id);
            this.cc.Products.Remove(prod);
            this.cc.SaveChanges();
        }

        public List<Product> GetByCategory(long cid)
        {
           return this.cc.Products.Where(p=>p.CategoryID==cid).ToList();
        }

        public Product GetByProductByID(long id)
        {
            return this.cc.Products.Find(id);
        }

        public List<Product> GetProducts()
        {
            return this.cc.Products.ToList();
        }

        public void UpdateProduct(Product product)
        {
            this.cc.Products.Update(product);
            this.cc.SaveChanges();
        }
        
    }
}
