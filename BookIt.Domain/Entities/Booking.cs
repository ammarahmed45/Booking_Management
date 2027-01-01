using BookIt.Domain.Common;
using BookIt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookIt.Domain.Entities
{
    public class Booking:BaseEntity
    {
        public string UserId { get; set; } = string.Empty;

        public Guid ResourceId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public string? Notes { get; set; }

        public Resource Resource { get; set; } = null!;
    }
}
