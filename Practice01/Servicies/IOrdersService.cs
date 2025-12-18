using Practice01.Models;
using Practice01.ViewModels;

namespace Practice01.Servicies
{
    public interface IOrdersService
    {
        ICollection<OrdersViewModel> GetAll();

        Orders Single(int orderID);

        void Create(Orders orders);

        void Update(Orders orders);

        void Delete(int orderID);
    }
}
