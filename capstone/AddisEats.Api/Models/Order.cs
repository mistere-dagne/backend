namespace AddisEats.Api.Models;

public class Order
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public int MenuItemId { get; set; }
    public string CustomerName { get; set; } = string.Empty; //or we can just say = "" //default
    public string DeliveryAddress { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public int Quantity { get; set; } 
    public decimal TotalAmount { get; set; } 
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
//forgot to add these
    public bool IsScheduled { get; set; }
    public DateTime? ScheduledFor { get; set; }

}