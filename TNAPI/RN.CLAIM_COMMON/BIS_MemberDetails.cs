using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
    class BIS_MemberDetails
    {
    }  
    public class BIS_MemberRegistrationDetails
    {
        public string Member_Seq_ID { get; set; }
        public string Enrollment_Id { get; set; }
        public string Offline_Enrollment_Id { get; set; }
        public string Member_Registration_no { get; set; }
        public string Member_Name { get; set; }
        public string FatherSpouse_Name { get; set; }
        public int Gender { get; set; }
        public int? Relation { get; set; }
        public string Mother_Name { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Age { get; set; }
        public string Mobile_no { get; set; }
        public string Aadhar_no { get; set; }
        public string Family_ID { get; set; }
        public string Ration_Card_Type { get; set; }
        public int? Beneficiary_Type { get; set; }
        public string Source_Type { get; set; }
        public string Source_ID { get; set; }
        public int? State_ID { get; set; }
        public int? District_ID { get; set; }
        public int? SubDistrict { get; set; }
        public int? Block_ID { get; set; }
        public int? Village_ID { get; set; }
        public string Member_Address { get; set; }
        public string Member_Address1 { get; set; }
        public string Member_Address2 { get; set; }
        public string PinCode { get; set; }
        public DateTime? Verification_Date { get; set; }
        public DateTime? Expiry_Dates { get; set; }
        public int? Verification_Mode { get; set; }

        public string PMJAY_ID { get; set; }
        public string ABHA_ID { get; set; }
        public string MUHCS_ID { get; set; }
        public decimal? Premium_Paid { get; set; }
        public int? Designation { get; set; }
        public DateTime? Date_of_Appointment { get; set; }
        public int? Pay_Level { get; set; }
        public string Payment_RefId { get; set; }
        public decimal? Insurance_wallet { get; set; }
        public string Approved_By_Self { get; set; }
        public DateTime? Approved_Date_Self { get; set; }
        public string Approved_By_ISA { get; set; }
        public DateTime? Approved_Date_ISA { get; set; }
        public string Approved_By_SHA { get; set; }
        public DateTime? Approved_Date_SHA { get; set; }
        public string IPNO { get; set; }
        public string Enrollment_Status { get; set; }
        public string Is_Blocklist { get; set; }
        public string Enrollment_From { get; set; }
        public string Enrollment_To { get; set; }
        public string Created_by { get; set; }
        public DateTime? Created_Date { get; set; }
        public int? IsVarifyied { get; set; }
        public string Verified_by { get; set; }
        public DateTime? Verified_Date { get; set; }
        public string actiontype { get; set; }
        public string Scheme_ID { get; set; }
        public string Policy_Code { get; set; }
        public string Enrollment_Type { get; set; }
        public string Reference_MUHCS_ID { get; set; }
        public string Ration_Card_Number { get; set; }
        public string Old_Family_ID { get; set; }
        public List<BIS_MemberAttachmentDetails> Attachments { get; set; }

    }
    public class BIS_MemberAttachmentDetails
    {
        public string Category_Type { get; set; }
        public string Member_Filename { get; set; }
        public string Member_FileType { get; set; }
        public string Member_FilePath { get; set; }
        public string Member_FileStatus { get; set; }
        public string Member_Comments { get; set; }
    }
    public class BIS_MemberAttachmentDetails_eKYC
    {
        public string Member_Registration_No { get; set; }
        public List<BIS_MemberAttachmentDetails> MemberAttachmentDetails { get; set; }
    }
    public class BIS_MemberRationCardDetails
    {
        public string DeptID { get; set; }
        public string BenID { get; set; }
        public string RC_Number { get; set; }
        public string Aadhar_No { get; set; }
        public string ClientCode { get; set; }
        public string HashedMac { get; set; }
        public string APIVersion { get; set; }
        public string IsPhotoRequired { get; set; }
        public string Member_ID { get; set; }
        public string Mobile_No { get; set; }
        public string Request_ID { get; set; }
        public string UIDType { get; set; }

    }

    public class BIS_MemberRationCardDetails_Response
    {
        public int StatusCode { get; set; }
        public string StatusText { get; set; }
        public string EncResultData { get; set; }

    }
    public class BIS_MemberAadhaarDetails
    {
        public string Member_Seq_ID { get; set; }
        public string Member_Registration_no { get; set; }
        public string Member_Name { get; set; }
        public string FatherSpouse_Name { get; set; }
        public int Gender { get; set; }
        public int? Relation { get; set; }
        public string Mother_Name { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Age { get; set; }
        public string Mobile_no { get; set; }
        public string Aadhar_no { get; set; }
        public string Family_ID { get; set; }
        public int? Ration_Card_Type { get; set; }
        public int? Beneficiary_Type { get; set; }
        public int? Source_Type { get; set; }
        public string Source_ID { get; set; }
        public int? State_ID { get; set; }
        public int? District_ID { get; set; }
        public int? Block_ID { get; set; }
        public int? Village_ID { get; set; }
        public string Member_Address { get; set; }
        public string Member_Address1 { get; set; }
        public string Member_Address2 { get; set; }
        public string PinCode { get; set; }
        public string Transaction_No { get; set; }
        public string Transaction_Date_RefNo { get; set; }
        public string Vault_Reference_No { get; set; }
        public string Created_by { get; set; }
        public string actiontype { get; set; }
    }
    public class InsertDataToMemberDetails
    {
        public string Member_Registration_no { get; set; }
        public string VerifiedBy { get; set; }
        public string VerifiedStatus { get; set; }
        public string VerifiedLevel { get; set; }
        public decimal? Weightage { get; set; }
    }
    public class BIS_Member_Enrollment_Response
    {
        public string Member_EnrollmentID { get; set; }
        public string Member_Registration_no { get; set; }
        public string Member_Name { get; set; }
        public string ResourceId { get; set; }
        public string ResourceType { get; set; }
        public string Relation { get; set; }

    }
    public class BIS_MemberApprovalDetails
    {
        public string Member_Seq_ID { get; set; }
        public string Offline_Enrollment_Id { get; set; }
        public string Member_EnrollmentID { get; set; }
        public string Member_Registration_no { get; set; }
        public string Member_Name { get; set; }
        public string FatherSpouse_Name { get; set; }
        public int Gender { get; set; }
        public int? Relation { get; set; }
        public string Mother_Name { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? Age { get; set; }
        public string Mobile_no { get; set; }
        public string Aadhar_no { get; set; }
        public string Family_ID { get; set; }
        public int? Ration_Card_Type { get; set; }
        public int? Beneficiary_Type { get; set; }
        public int? Source_Type { get; set; }
        public int? State_ID { get; set; }
        public int? District_ID { get; set; }
        public int? Block_ID { get; set; }
        public int? Village_ID { get; set; }
        public string Member_Address { get; set; }
        public string Member_Address1 { get; set; }
        public string Member_Address2 { get; set; }
        public string PinCode { get; set; }
        public byte[] Photo { get; set; }
        public string Enrollment_Status { get; set; }
        public string Is_Blocklist { get; set; }
        public string Created_by { get; set; }
        public int? Approver_Level { get; set; }
        public string Approver_Status { get; set; }
        public string Approver_Remarks { get; set; }
        public decimal? Weightage { get; set; }
        //public string actiontype { get; set; }
        //public string ISA_ChkAadharName { get; set; }
        //public string ISA_ChkFname { get; set; }
        //public string ISA_ChkGender { get; set; }
        //public string ISA_ChkDOB { get; set; }
        //public string ISA_ChkAddress { get; set; }
    }
    public class BIS_Attachment_Category
    {
        public string Category_type_Code { get; set; }
        public string Category_type_Name { get; set; }
        public char Category_Status { get; set; }
        public string Created_By { get; set; }
        public string Actiontype { get; set; }
    }
    public class BIS_Member_Attachment_Master
    {
        public string Category_type_Name { get; set; }
        public string Attachment_Code { get; set; }
        public char IsMandatory { get; set; }
        public string Attchment_Name { get; set; }
        public string Attchment_filetype { get; set; }
        public string Attchment_Status { get; set; }
        public string Created_By { get; set; }
        public string Actiontype { get; set; }
    }

    public class MemberAttachmentDetails
    {
        public string FamilyID { get; set; }
        public string MemberID { get; set; }
        public string CategoryType { get; set; }
        public string FileType { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public long FileSize { get; set; }
        public string FileStatus { get; set; }
        public string FileComments { get; set; }
    }
    public class BIS_MEMBER_PAYMENT_DETAILS
    {
        public string Userid { get; set; }
        public string AadharNumber { get; set; }
        public string FamilyId { get; set; }
        public string PaymentReferenceNumber { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentType { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PlanType { get; set; }
        public string PlanDescription { get; set; }
        public string PolicyCode { get; set; }
        public string PlanYear { get; set; }
        public string PremiumYear { get; set; }
        public string IpAddress { get; set; }
        public string EnrollmentStatus { get; set; }
        public string EnrollmentId { get; set; }
        public string Comments { get; set; }
        public string CreatedBy { get; set; }
    }
    public class BISMembersStatus
    {
        public string EnrollmentId { get; set; }
        public string BISMembersId { get; set; }
        public string Status { get; set; }
        public string MUHCSId { get; set; }
        public string Reason { get; set; }
        public string CreatedBy { get; set; }
    }

    public class MemberPhotoUpload
    {
        public string MemberID { get; set; }
        public string FileName { get; set; }
      //  public byte[] BaseImage { get; set; }
    }
    public class PolicyMaster
    {
        public string PolicyCode { get; set; }
        public string PolicyName { get; set; }
        public string PolicyYear { get; set; }
        public DateTime PolicyStartDate { get; set; }
        public DateTime PolicyEndDate { get; set; }
        public short PolicyStatus { get; set; }
        public DateTime EnrollmentStartDate { get; set; }
        public DateTime EnrollmentEndDate { get; set; }
        public List<PolicyPricing> PolicyPricing { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
    }
    public class PolicyPricing
    {
        public int? PricingId { get; set; }
        public string PolicyCode { get; set; }
        public string PeriodYears { get; set; }
        public string PolicyCategoryType { get; set; } // Private / Semi Pvt / General
        public decimal MainPrice { get; set; }
        public decimal? BeneficiaryPrice { get; set; }
        public decimal? RenewalPrice { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class AffiliatedEntityDto
    {
        public string HOSPCODE { get; set; }
        public string TPACODE { get; set; }
        public string USERID { get; set; }
        public string Deaff_Reason { get; set; }
    }
    public class UpdateAffiliationRequest
    {
        public string EntityType { get; set; }
        public string EntityCode { get; set; }
        public List<AffiliatedEntityDto> Entities { get; set; }
    }


    public class Validation_Response
    {
        public bool AadhaarExists { get; set; }
        public string AadhaarMessage { get; set; }

        public bool EnrollmentExists { get; set; }
        public string EnrollmentMessage { get; set; }
    }

    public class ValidationRequest
    {
        public string AadhaarNo { get; set; }
        public string EnrollmentId { get; set; }
    }
}
