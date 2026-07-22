using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Domain.Enums
{

    public enum PaymentStatus
    {
        Pending = 1,
        Successful = 2,
        Failed = 3,
        Cancelled = 4,
        Expired = 5,
        Refunded = 6
    }
   
}

