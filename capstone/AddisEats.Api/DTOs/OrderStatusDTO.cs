using AddisEats.Api.Models;

namespace AddisEats.Api.DTOs;

/// <summary>
/// Contains the information required to update an order's status.
/// </summary>
/// <param name="Status" example="Preparing">The new status to assign to the order.</param>

public record OrderStatusDTO(OrderStatus Status);