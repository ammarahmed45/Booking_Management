using System;
using System.Collections.Generic;
using System.Text;

namespace BookIt.Domain.Enums
{
    public enum BookingStatus
    {
        Pending,
        Approved,
        Rejected,
        CheckedOut,
        Returned,
        Cancelled
    }
}
