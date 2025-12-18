using Microsoft.EntityFrameworkCore;
using Practice01.Models;
using Practice01.ViewModels;
using System.Linq;

namespace Practice01.Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly NorthWindContext _northWindContext;

        public OrdersRepository(NorthWindContext northWindContext)
        {
            _northWindContext = northWindContext;
        }

        public void Create(Orders order)
        {
            _northWindContext.Orders.Add(order);
            _northWindContext.SaveChanges();
        }

        public void Delete(int orderID)
        {
            //var order = _northWindContext.Orders.FirstOrDefault(o => o.OrderID == orderID);
            //_northWindContext.Orders.Remove(order);
            _northWindContext.Orders.Where(o => o.OrderID == orderID).ExecuteDeleteAsync();
            _northWindContext.SaveChanges();
        }

        public ICollection<OrdersViewModel> GetAll()
        {            
            //var orders = _northWindContext.Orders.ToList();
            var orders = _northWindContext.Orders
                .OrderByDescending(o => o.OrderID)
                .Take(10)
                .Include(o => o.Shippers)
                .Select(o => new OrdersViewModel
                {
                    OrderID = o.OrderID,
                    CustomerID = o.CustomerID,
                    EmployeeID = o.EmployeeID,
                    OrderDate = o.OrderDate,
                    RequiredDate = o.RequiredDate,
                    ShippedDate = o.ShippedDate,
                    ShipCompanyName = o.Shippers.CompanyName,
                    Freight = o.Freight,
                    ShipName = o.ShipName,
                    ShipAddress = o.ShipAddress,
                    ShipCity = o.ShipCity,
                    ShipRegion = o.ShipRegion,
                    ShipPostalCode = o.ShipPostalCode,
                    ShipCountry = o.ShipCountry
                })
                .AsNoTracking()
                //.Include(o => o.OrderDetails)
                .ToList();

            //明確載入
            //_northWindContext.Entry(order)
            //    .Collection(o => o.OrderDetails).Query()                                
            //    .Load();                 

            return orders;
        }

        public Orders Single(int orderID)
        {            
            var order = _northWindContext.Orders.FirstOrDefault(o => o.OrderID == orderID) ?? new Orders();                                 
            return order;
        }
        
        public void Update(Orders order)
        {
            _northWindContext.Entry(order).State = EntityState.Modified;
            _northWindContext.SaveChanges();
        }        
    }
}
