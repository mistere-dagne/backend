namespace CarRentalApi.Models;

public class Rental
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public int CustomerId { get; set; }

    public int AgencyId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal TotalPrice { get; set; }

    public RentalStatus Status { get; set; } = RentalStatus.Pending;
}
