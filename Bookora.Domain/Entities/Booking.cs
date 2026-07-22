using Bookora.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Bookora.Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid ResourceId { get; set; }

        public User User { get; set; } = null!;

        public Resource Resource { get; set; } = null!;

        public DateTime BookingDate { get; set; } 

        public DateTime StartDate { get; set; } 

        public DateTime EndDate { get; set; } 

        public int NumberOfGuests { get; set; }

        public decimal PriceAtBooking { get; set; }

        public decimal TotalAmount { get; set; }

        public string? SpecialRequest { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }


    }
}
