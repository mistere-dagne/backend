using System.ComponentModel.DataAnnotations; 
using AddisEats.Api.Validation;

namespace AddisEats.Api.DTOs;

public record CreateOrderDTO (
    
    //annotation = data about field //write always before the field!
    
    [Range(1, int.MaxValue, ErrorMessage = "Restaurant ID must be a postive integer.")]
    int RestaurantId,

    int MenuItemId,

    [Required(ErrorMessage="Customer name is required.")]
    string CustomerName,

    [StringLength(60, MinimumLength = 1, ErrorMessage="Delivery address is required.")]
    string DeliveryAddress,
    
    [Required(ErrorMessage="Customer phone is required.")]
    [EthiopianMobile] //custom //multiple annotation for a single field is allowed
    string CustomerPhone,
    
    [Range(1,50, ErrorMessage= "Quantity must be between 1 and 50.")]
    int Quantity,

    [Required(ErrorMessage="Total amount is required.")]
    [ETBAmount] //custom
    decimal TotalAmount

    //it returns 400 if input is not valid 
);