using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
    public class Login_BIS
    {

    }

    public class Login_BIS_Request
    {
        public string LoginAs { get; set; }
        public string MobileNumber { get; set; }
        public string OTPType { get; set; }
        public string OTP { get; set; }
        public string Captcha { get; set; }
        public string IpAddress { get; set; }
        public string SystemInfo { get; set; }
    }

    public class Login_BIS_Response
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string IsExist { get; set; }
        public int? BeneficiaryType { get; set; }
    }

    public class Login_BIS_Request_OTP
    {
        public string LoginAs { get; set; }
        public string MobileNumber { get; set; }
        public string OTPType { get; set; }

    }
}
