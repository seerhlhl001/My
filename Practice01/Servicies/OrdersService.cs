using Practice01.Models;
using Practice01.ViewModels;
using Practice01.Repositories;

namespace Practice01.Servicies
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepository _ordersRepository;

        public OrdersService(IOrdersRepository ordersRepository)
        {
            _ordersRepository = ordersRepository;
        }

        public void Create(Orders orders)
        {
            _ordersRepository.Create(orders);
        }

        public void Delete(int orderID)
        {
            _ordersRepository.Delete(orderID);
        }

        public ICollection<OrdersViewModel> GetAll()
        {
            return _ordersRepository.GetAll();
        }

        public Orders Single(int orderID)
        {
            return _ordersRepository.Single(orderID);
        }

        public void Update(Orders orders)
        {
            _ordersRepository.Update(orders);
        }
    }
}
