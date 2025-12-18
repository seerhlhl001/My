using Practice01.Models;
using Practice01.ViewModels;

namespace Practice01.Repositories
{
    public interface IOrdersRepository
    {
        ICollection<OrdersViewModel> GetAll();

        Orders Single(int orderID);

        void Create(Orders order);

        void Update(Orders order);

        void Delete(int orderID);
    }
}
