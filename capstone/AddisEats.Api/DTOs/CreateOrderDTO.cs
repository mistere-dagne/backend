using System.ComponentModel.DataAnnotations; 
using AddisEats.Api.Validation;

namespace AddisEats.Api.DTOs;

/// <summary>
/// Contains the information required to create a new order.
/// </summary>
/// <param name="RestaurantId">
/// The ID of the restaurant to order from.
/// Example: 14.
/// </param>
/// <param name="MenuItemId">
/// The ID of the menu item being ordered.
/// Example: 3.
/// </param>
/// <param name="CustomerName">
/// The name of the customer placing the order.
/// Example: Abebe Bekele.
/// </param>
/// <param name="DeliveryAddress">
/// The delivery area in Addis Ababa.
/// Example: Bole.
/// </param>
/// <param name="CustomerPhone">
/// The customer's Ethiopian mobile phone number.
/// Example: 0912345678.
/// </param>
/// <param name="Quantity">
/// The number of items being ordered.
/// Example: 2.
/// </param>
/// <param name="IsScheduled">
/// Indicates whether the order is scheduled for a future time.
/// Example: false.
/// </param>
/// <param name="ScheduledFor">
/// The scheduled delivery date and time, if applicable.
/// Example: 2026-12-20T14:30:00.
/// </param>

public record CreateOrderDTO (
    
    [Range(1, int.MaxValue, ErrorMessage = "Restaurant ID must be a positive integer.")]
    int RestaurantId,

    [Range(1, int.MaxValue, ErrorMessage = "Menu item ID must be a positive integer.")]
    int MenuItemId,

    [Required(ErrorMessage="Customer name is required.")]
    string CustomerName,

    [Required(ErrorMessage = "Delivery address is required.")]
    [StringLength(60, MinimumLength = 1, ErrorMessage="Delivery address is required.")]
    string DeliveryAddress,
    
    [Required(ErrorMessage="Customer phone is required.")]
    [EthiopianMobile] //custom //multiple annotation for a single field is allowed
    string CustomerPhone,
    
    [Range(1,50, ErrorMessage= "Quantity must be between 1 and 50.")]
    int Quantity,

    // bc the client must not decide how much an order costs

    //it returns 400 if input is not valid 

    //in the above : each annotation checks one property independently. BUT  what if a validation rule depends on two properties? -> The problem IValidatableObject solves!
    //* Property-level validation vs Whole-object validation

    bool IsScheduled,
    DateTime? ScheduledFor
    //imagine an order with these 2 properties ,Its invalid if the customer says they want to schedule an order but doesn't provide a date- This is a cross-field validation rule: connects two properties


) : IValidatableObject  //our record implements the validation interface //ie refers that his record supports whole-object validation
{
    public IEnumerable<ValidationResult> Validate(  //method called to check our cross-field value 
        ValidationContext validationContext)
    {
        if (IsScheduled && ScheduledFor is null)
        {
            yield return new ValidationResult(  //reports a validtaion error
                "A time is required.",
                new[] { nameof(ScheduledFor) } //tells which field the error belongs to
            );
        }
    }
}
