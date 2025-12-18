using Practice01.Models;
using Practice01.ViewModels;

namespace Practice01.Repositories
{
    //public class MockOrdersRepository : IOrdersRepository
    public class MockOrdersRepository 
    {
        private ICollection<OrdersViewModel> _orders;

        public MockOrdersRepository()
        {
            //_orders = new List<OrdersViewModel>() {
            //    new OrdersViewModel(){ OrderID = 10248, CustomerID = "VINET", EmployeeID = 5, Freight = 32.38M,
            //                           OrderDate = "1996-07-04 00:00:00.000", RequiredDate = "1996-08-01 00:00:00.000", ShipAddress = "59 rue de l'Abbaye", ShipCity = "Reims",
            //                           ShipCountry = "France", ShipName = "Vins et alcools Chevalier", ShippedDate = "1996-07-16 00:00:00.000", ShipPostalCode = "51100",
            //                           ShipRegion = null, ShipVia = 3
            //    },
            //    new OrdersViewModel(){ OrderID = 10249, CustomerID = "TOMSP", EmployeeID = 6, Freight = 11.61M,
            //                           OrderDate = "1996-07-05 00:00:00.000", RequiredDate = "1996-08-16 00:00:00.000", ShipAddress = "Luisenstr. 48", ShipCity = "Münster",
            //                           ShipCountry = "Germany", ShipName = "Toms Spezialitäten", ShippedDate = "1996-07-10 00:00:00.000", ShipPostalCode = "44087",
            //                           ShipRegion = null, ShipVia = 1
            //    },
            //    new OrdersViewModel(){ OrderID = 10250, CustomerID = "HANAR", EmployeeID = 4, Freight = 65.83M,
            //                           OrderDate = "1996-07-08 00:00:00.000", RequiredDate = "1996-08-05 00:00:00.000", ShipAddress = "Rua do Paço, 67", ShipCity = "Rio de Janeiro",
            //                           ShipCountry = "Brazil", ShipName = "Hanari Carnes", ShippedDate = "1996-07-12 00:00:00.000", ShipPostalCode = "05454-876",
            //                           ShipRegion = "RJ", ShipVia = 2
            //    },

            //};
        }

        public void Create(OrdersViewModel order)
        {
            _orders.Add(order);
        }

        public void Create(Orders order)
        {
            throw new NotImplementedException();
        }

        public void Delete(int orderID)
        {
            //_orders.RemoveAll(o => o.OrderID == orderID);
            
        }

        public ICollection<OrdersViewModel> GetAll()
        {
            return _orders;
        }

        public OrdersViewModel Single(int orderID)
        {
            throw new NotImplementedException();
        }

        public void Update(OrdersViewModel order)
        {
            var targetOrder = _orders.FirstOrDefault(o => o.OrderID == order.OrderID);
            
            if (targetOrder != null)
            {
                targetOrder.OrderID = order.OrderID;
                targetOrder.CustomerID = order.CustomerID;
                targetOrder.EmployeeID = order.EmployeeID;
                targetOrder.OrderDate = order.OrderDate;
                targetOrder.RequiredDate = order.RequiredDate;
                targetOrder.ShippedDate = order.ShippedDate;
                //targetOrder.ShipVia = order.ShipVia;
                targetOrder.Freight = order.Freight;
                targetOrder.ShipName = order.ShipName;
                targetOrder.ShipAddress = order.ShipAddress;
                targetOrder.ShipCity = order.ShipCity;
                targetOrder.ShipRegion = order.ShipRegion;
                targetOrder.ShipPostalCode = order.ShipPostalCode;
                targetOrder.ShipCountry = order.ShipCountry;
            }
        }

        public void Update(Orders order)
        {
            throw new NotImplementedException();
        }
    }
}
