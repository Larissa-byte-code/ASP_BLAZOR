using CoreBusiness;
using Usecases.DataStorePluginInterfaces;
using System.Collections.Generic;
namespace Plugins.DataStore.InMemory
{
    public class CategoryInMemoryRepository : ICategoryRepository
    {
       private List<Category> categories;
        public CategoryInMemoryRepository( )
        {
            //Add some default categories
            categories = new List<Category>()
            {
                new Category { CategoryId=1,Name="test", Description="test"},
                new Category { CategoryId=2,Name="test1", Description="test1"},
                new Category { CategoryId=3,Name="test2", Description="test2"}
            };
        }

        public IEnumerable<Category> GetCategories()
        {
            return categories;
        }
    }
}
