using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Mappers;

namespace AddisEats.Api.Services.OrderServices;

public class OrderService : IOrderService
{
    //lets first prepare an empty list before implementiong our methods - for temporary memory/RAM
    private static readonly List<Order> _orders = new List<Order>(); //list of orders
    //another var //if error delete 'readonly'
    private static int _nextId = 1; //for id setting
    //lets do z functions:
    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(o => o.Id == id);
    }
    public Order CreateOrder(CreateOrderDTO createDTO)
    {
        Order o = createDTO.ToOrder();

        o.Id = _nextId++;

        _orders.Add(o);

        return o;
    }
    public bool UpdateStatus(int id, OrderStatus status)
    {
        var order = GetById(id);

        if (order == null)
        {
            return false;
        }

        order.Status = status;

        return true;
    }
}