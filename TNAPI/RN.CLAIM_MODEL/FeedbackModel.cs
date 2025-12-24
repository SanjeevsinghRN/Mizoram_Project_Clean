using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_MODEL
{
    public class FeedbackModel
    {
        public string URN_Number { get; set; }
        public string AADHAAR_Number { get; set; }
        public string Mobile_Number { get; set; }
        public string Beneficiary_Name { get; set; }
        public string Beneficiary_Ref_Number { get; set; }
        public string Ration_Card_Number { get; set; }
        public string Hospital_Name { get; set; }
        public string Ownership_Type { get; set; }
        public string Hospital_DC { get; set; }
        public string Hospital_District { get; set; }
        public string Beneficiary_District { get; set; }
        public string Email { get; set; }
        public int Treatment_Quality { get; set; }
        public int Healthcare_Rating { get; set; }
        public int Muchs_Rating { get; set; }
        public string Staff_Courteous { get; set; }
        public int Access_Ease { get; set; }
        public string Additional_Comments { get; set; }
    }
}
