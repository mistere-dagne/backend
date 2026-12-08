using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.DTOs;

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