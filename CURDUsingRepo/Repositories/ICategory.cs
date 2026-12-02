using CURDUsingRepo.Models;
using System.Collections.Generic;

namespace CURDUsingRepo.Repositories
{
    public interface ICategory
    {
        List<Category> GetCategories();
    }
}
