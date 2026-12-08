using AddisEats.Api.Models;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Mappers;

public static class OrderMapper
{
    public static Order ToOrder(this CreateOrderDTO createDTO)
    {
        return new Order
        {
            RestaurantId = createDTO.RestaurantId,
            MenuItemId = createDTO.MenuItemId,
            CustomerName = createDTO.CustomerName,
            DeliveryAddress = createDTO.DeliveryAddress,
            CustomerPhone = createDTO.CustomerPhone,
            Quantity = createDTO.Quantity,
            IsScheduled = createDTO.IsScheduled,
            ScheduledFor = createDTO.ScheduledFor,

        };
    }
}
