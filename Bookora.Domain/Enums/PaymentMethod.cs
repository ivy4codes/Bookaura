using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Domain.Enums
{
   
    public enum PaymentMethod
    {
        Card = 1,
        BankTransfer = 2,
        USSD = 3,
        ApplePay = 4,
        GooglePay = 5
    }
}

