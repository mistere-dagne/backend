using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.DTOs;

/// <summary>
/// Contains the information required to register a new restaurant.
/// </summary>
/// <param name="Name" example="Addis Kitchen">The name of the restaurant.</param>
/// <param name="Address" example="Bole, Addis Ababa">The restaurant's physical address.</param>
/// <param name="Phone" example="0912000000">The restaurant's Ethiopian contact phone number.</param>
/// <param name="OwnerName" example="Abebe Bekele">The name of the restaurant owner.</param>
/// <param name="OwnerPhone" example="0912111111">The owner's Ethiopian contact phone number.</param>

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