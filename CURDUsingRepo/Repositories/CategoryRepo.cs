using CURDUsingRepo.Context;
using CURDUsingRepo.Models;
using System.Collections.Generic;
using System.Linq;

namespace CURDUsingRepo.Repositories
{
    public class CategoryRepo : ICategory
    {
        CompanyContext cc;
        public CategoryRepo(CompanyContext _cc)
        {
            cc = _cc;
        }   
        public List<Category> GetCategories()
        {
            return this.cc.Categories.ToList();
        }
    }
}
