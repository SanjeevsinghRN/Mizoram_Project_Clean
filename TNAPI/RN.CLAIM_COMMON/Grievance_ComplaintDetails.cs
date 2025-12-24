using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
    public class Grievance_ComplaintDetails
    {
    }
    public class Grievance_Complaint
    {
        public string REFNO { get; set; }
        public Int32 HISTORY_ID { get; set; }
        public string CALL_REGARDING { get; set; }
        public string CALLCENTER_CODE { get; set; }
        public string COMPLAINT_DATE { get; set; }
        public string COMPLAINANT_NAME { get; set; }
        public Int64 MOBILE_NO { get; set; }
        public string LANDLINENO { get; set; }
        public string COMPLAIN_TYPE { get; set; }
        public string SOURCECOMPLAINT { get; set; }     
        public string SOURCECOMPLAINT_REFNO { get; set; }
        public string HOSPITAL_ZONE { get; set; }
        public string TPA { get; set; }
        public string ISSUEDETAILS { get; set; }
        public string HOSP_TYPE { get; set; }
        public string RATIONCARD { get; set; }
        public string AADHAARNO { get; set; }
        public string URNNO { get; set; }
        public string OWNERSHIPTYPE { get; set; }
        public string PRIORITY { get; set; }
        public string HOSPCODE { get; set; }
        public string HOSPNAME { get; set; }
        public string PREAUTH_REFNO { get; set; }
        public string PATIENT_NAME { get; set; }
        public string PATIENT_ZONE { get; set; }
        public string ESCALATED_TO { get; set; }
        public string COMPLAIN_STATUS { get; set; }
        public string ACTION_TAKEN { get; set; }       
        public string COMMENTS { get; set; }
        public string USERROLE { get; set; }
        public string USERID { get; set; }
        public string UPLOADFILE1 { get; set; }
        public  string UPLOADFILE2 { get; set; }
        public string UPLOADFILE3 { get; set; }
        public string EMAIL { get; set; }
        public string HOSP_ZONE_OTHERS { get; set; }
        public string PATIENT_ZONE_OTHERS { get; set; }
        public Int64 WORKSTATION_NO { get; set; }
        public string GRIEVANCE_BY { get; set; }
        public string GRIEVANCE_AGAINST { get; set; }
        public string GENDER { get; set; }
        public DateTime? DOB { get; set; }
        public string STATE { get; set; }
        public string DISTRICT { get; set; }
        public string BENEFICIARY_NAME { get; set; }
        public string NATUE_OF_COMP { get; set; }
        public string MUCHS_PMJAY { get; set; }
        public string SGNOACTIONTACKAN { get; set; }
        public string SAAACTIONTAKEN { get; set; }
    }
    public class Grievance_Complaint_Response
    {
        public string Refno { get; set; }
        public string Status { get; set; }       
    }
    public class Grievance_Request_OTP
    {      
        public string MobileNumber { get; set; }       
    }
    public class Grievance_Response
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string IsExist { get; set; }
        public int? BeneficiaryType { get; set; }
    }
    public class GrievanceFiles_Request
    {
        public string REFNO { get; set; }
        public string UPLOADFILE1 { get; set; }
        public string UPLOADFILE2 { get; set; }
        public string UPLOADFILE3 { get; set; }
    }
    public class Grievance_OtpMatch_Request
    {      
        public string MobileNumber { get; set; }
        public string OTPType { get; set; }
        public string OTP { get; set; }       
        public string IpAddress { get; set; }
        public string SystemInfo { get; set; }
    }
    public class FeedbackModel
    {
        public string UGN_Number { get; set; }      
        public string Mobile_Number { get; set; }
        public string Name { get; set; }
        public string HOSPCODE { get; set; }
        public string District { get; set; }      
        public string Email { get; set; }
        public int Treatment_Quality { get; set; }
        public int Healthcare_Rating { get; set; }
        public int Muchs_Rating { get; set; }
        public int Staff_Courteous { get; set; }
        public int Access_Ease { get; set; }
        public string Additional_Comments { get; set; }
    }
}
