using static CarRentalManagement.Helpers.ApplicationConstanta;

namespace CarRentalManagement.Models
{
    public class Rental
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public Guid CarId { get; set; }
        public string CarName { get; set; }
        public decimal CarRentalRate { get; set; }
        public DateTimeOffset RentDate { get; set; }
        public DateTimeOffset ReturnDate { get; set; }
        public DateTimeOffset ActualReturnDate { get; set; }
        public decimal TotalPrice { get; set; }
        public Status Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
