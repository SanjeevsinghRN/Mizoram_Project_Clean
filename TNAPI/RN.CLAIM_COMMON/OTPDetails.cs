using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
     public class OTPDetails
    {
        public string OTP { get; set; }
        public string OTPATTEMPTS { get; set;  }
        public DateTime OTPExpiryDate { get; set; }
    }
}
