using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
     public class UserDetails
    {
        #region CONSTRUCTOR
        public UserDetails()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region PRIVATE VARIABLE
        string userid = string.Empty;
        string username = string.Empty;
        string password = string.Empty;
        string createdate = string.Empty;
        string creatorid = string.Empty;
        string creatorrole = string.Empty;
        string active = string.Empty;
        string email = string.Empty;
        string securityquestion = string.Empty;
        string securityanswer = string.Empty;
        string lastlogindate = string.Empty;
        string userrole = string.Empty;
        string faildattempt = string.Empty;
        string entitycode = string.Empty;
        string entitytype = string.Empty;
        string lastname = string.Empty;
        string dob = string.Empty;
        string address = string.Empty;
        string city = string.Empty;
        string state = string.Empty;
        string pincode = string.Empty;
        string country = string.Empty;
        string phone = string.Empty;
        string mobile = string.Empty;
        #endregion
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Active { get; set; }
        public string Email { get; set; }
        public string UserRole { get; set; }
        public int FailedAttempts { get; set; }
        public string EntityCode { get; set; }
        public string EntityType { get; set; }
        public string MobileNumber { get; set; }
    }
}
