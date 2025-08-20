using CoreBusiness;

namespace Usecases
{
    public interface IViewCategoriesUseCase
    {
        IEnumerable<Category> Execute();
    }
}