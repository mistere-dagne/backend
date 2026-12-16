using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.DTOs;

/// <summary>
/// Contains the information required to register a new restaurant.
/// </summary>
/// <param name="Name">
/// The name of the restaurant. Example: Addis Kitchen.
/// </param>
/// <param name="Address">
/// The restaurant's physical address. Example: Bole, Addis Ababa.
/// </param>
/// <param name="Phone">
/// The restaurant's Ethiopian contact phone number. Example: 0912345678.
/// </param>
/// <param name="OwnerName">
/// The name of the restaurant owner. Example: Abebe Bekele.
/// </param>
/// <param name="OwnerPhone">
/// The owner's Ethiopian contact phone number. Example: 0912345678.
/// </param>

public record AddRestaurantDTO(
    
    [Required(ErrorMessage = "Restaurant name is required.")]
    [StringLength(100, MinimumLength = 2)]
    string Name,

    [Required(ErrorMessage = "Restaurant address is required.")]
    [StringLength(200, MinimumLength = 5)]
    string Address,

    [Required(ErrorMessage = "Restaurant phone is required.")]
    [EthiopianMobile]
    string Phone,

    [Required(ErrorMessage = "Owner name is required.")]
    [StringLength(100, MinimumLength = 2)]
    string OwnerName,

    [Required(ErrorMessage = "Owner phone is required.")]
    [EthiopianMobile]
    string OwnerPhone
);