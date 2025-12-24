using System;
using System.Collections.Generic;
using System.Text;

namespace RN.CLAIM_COMMON
{
    public class Constants
    {
        public const string ConfigItemKey_ClaimSearch = "CLAIM_SEARCH";
        public const string DataEntryRole = "Data Entry";
        #region Common Fields

        // Audit Fields
        public const string ColumnCreatedBy = "created_by";
        public const string ColumnCreatedDate = "created_date";
        public const string ColumnModifiedBy = "modified_by";
        public const string ColumnModifiedDate = "modified_date";

        // LookupData Model
        public const string ColumnValueID = "value_id";
        public const string ColumnValueDescription = "value_description";
        public const string ColumnTypeId = "type_id";
        public const string ColumnDisplayOrder = "display_order";

        // Constants for messages - not to be removed
        public const string FieldReplacePattern = "~";
        public const string FieldReplacePattern2 = "#";
        public const string FieldReplacePattern3 = "$";
        public const char FieldSeperator = ',';

        //Constants for UserActivity Action
        public const string UserActivityView = "VIEWED";
        public const string UserActivitySave = "SAVED";
        public const string UserActivityActive = "ACTIVATED";
        public const string UserActivityInActive = "INACTIVATED";
        public const string UserActivityModify = "MODIFIED";
        public const string UserActivityApproved = "APPROVED";

        //Constants For Menus
        public const string BillItemMenu = "BILL ITEM";
        public const string BillGroupMenu = "BILL GROUP";
        public const string DocumentMenu = "DOCUMENT";
        public const string ZoneMenu = "ZONE";
        public const string RoomTypeMenu = "ROOM TYPE";
        public const string GlobalExclusionMenu = "GLOBAL EXCLUSION";
        public const string ProcedureCategoryMenu = "PROCEDURE CATEGORY";
        public const string ProviderCategoryMenu = "PROVIDER CATEGORY";
        public const string InsuranceMenu = "INSURANCE";
        public const string BillItemMappingMenu = "BILL ITEM MAPPING";
        public const string PayerTPAMenu = "PAYER TPA";
        public const string CorporateMenu = "CORPORATE";
        public const string PhysicianMenu = "PHYSICIAN";
        public const string ProviderMenu = "PROVIDER";
        public const string TariffMenu = "TARIFF";
        public const string TariffMappingMenu = "TARIFF MAPPING";
        public const string ProviderRateSheetMenu = "PROVIDER RATE SHEET";
        public const string PayerInsuranceMappingMenu = "PAYER INSURANCE MAPPING";
        public const string ProviderMapping = "PROVIDER MAPPING";
        public const string InsuranceProviderMappingMenu = "INSURANCE PROVIDER MAPPING";
        public const string RoomTypeMappingMenu = "ROOM TYPE MAPPING";
        public const string PolicyMenu = "POLICY";
        public const int PharmacyItemNameLength = 250;
        public const int BillItemNameLength = 250;
        public const string TariffNameMappingMenu = "TARIFF NAME MAPPING";
        public const string DiseaseGroupMenu = "DISEASE GROUP";
        public const string ProcedureGroupMenu = "PROCEDURE GROUP";
        #endregion Common Fields


        #region URL
        //Login
        public const string UrlLogin = "~/hConnect/LoginPPN_BIS.aspx";


        //Document
        public const string UrlDocumentSummary = "DocumentSummary.aspx";
        public const string UrlDocument = "Documents.aspx";

        //Corporate
        public const string UrlCorporateSummary = "CorpSummary.aspx";
        public const string UrlCorporate = "CorpCategory.aspx";

        //Insurance
        public const string UrlInsuranceSummary = "InsuranceSummary.aspx";
        public const string UrlInsurance = "Insurance.aspx";

        //Ratesheet 
        public const string UrlRatesheetSummary = "RateSheetSummary.aspx";
        public const string UrlRatesheet = "RateSheet.aspx";

        //CGH Rate sheet
        public const string Url_CGHS_RatesheetSummary = "../CoreConfig/CGHSRateSheetSummary.aspx";
        public const string Url_CGHS_Ratesheet = "../CoreConfig/CGHSRateSheet.aspx";

        //Bill Item 

        public const string UrlBillItemSummary = "../BasicConfig/BillItemSummary.aspx";
        public const string UrlBillItem = "../BasicConfig/BillItem.aspx";

        //Bill Group
        public const string UrlBillGroup = "BillGroupDetail.aspx";

        //Zone Detail
        public const string UrlZoneDetail = "ZoneDetail.aspx";

        //Procedure Category 
        public const string UrlProcCatDetail = "ProcedureCategoryDetail.aspx";
        public const string UrlProcCatDetailSummary = "ProcedureCategorySummary.aspx";

        //Provider Category
        public const string UrlProvCatDetail = "ProviderCategory.aspx";
        public const string UrlProvCatDetailSummary = "ProviderCategorySummary.aspx";

        //Provider Category
        public const string UrlPrvCatSummary = "ProviderCategorySummary.aspx";
        public const string UrlPrvCat = "ProviderCategory.aspx";
        //Provider

        public const string UrlPrvSummary = "ProviderSummary.aspx";
        public const string UrlPrvMaster = "ProviderMaster.aspx";

        //Payer/Insurance/Provider Mapping
        public const string UrlPIPrSummary = "PayerInsuranceProviderMappingSummary.aspx";
        public const string UrlPIPrView = "PayerInsuranceProviderMapping.aspx";

        //Payer/Provider Mapping
        public const string UrlPayerProviderMapping = "PayerProviderMapping.aspx";


        //Payer
        public const string UrlPayerSummary = "PayerSummary.aspx";
        public const string UrlPayer = "Payer.aspx";

        //Room Type
        public const string UrlRoomTypeSummary = "RoomTypeSummary.aspx";
        public const string UrlRoomType = "RoomType.aspx";


        //Physician
        public const string UrlPhysicianCategory = "../CoreConfig/PhysicianCategory.aspx";
        public const string UrlPhysicianSummary = "../CoreConfig/PhysicianSummary.aspx";

        //Room Type Mapping
        public const string UrlRoomTypeMappingCategory = "../CoreConfig/RoomTypeMapping.aspx";
        public const string UrlRoomTypeMappingSummary = "../CoreConfig/RoomTypeMappingSummary.aspx";


        //Policy
        public const string UrlPolicyView = "../CoreConfig/PolicyView.aspx";
        public const string UrlPolicySummary = "../CoreConfig/PolicySummary.aspx";

        //Bill Item Mapping
        public const string UrlBillItemMapping = "BillItemMapping.aspx";
        public const string UrlBillItemMappingSummary = "BillItemMappingSummary.aspx";


        // PRODUCT VIEW
        public const string UrlProductView = "ProductView.aspx";
        public const string UrlProductSummary = "ProductSummary.aspx";

        //ClaimsPayment
        public const string UrlClaimPaymentDetails = "ClaimPaymentDetails.aspx";
        public const string UrlClaimPaymentSummary = "ClaimPaymentSummary_1.aspx";
        public const string UrlClaimPaymentSummary_V3 = "ClaimPaymentSummary_V3.aspx";

        //TARIFFSUMMARYVIEW
        public const string UrlTariff = "Tariff.aspx";
        public const string UrlTariffView = "../Coreconfig/TariffView.aspx";
        public const string UrlTariffSummary = "../Coreconfig/Tariffsumaryview.aspx";
        public const string UrlTariffMappingSummary = "../Coreconfig/mappingsummary.aspx";
        //TARIFFMAPPING
        public const string UrlTariffMapping = "TariffMapping.aspx";
        //DownLoad
        public const string UrlDownLoad = "../DownLoad/DownLoad.aspx";
        public const string UrlClaimStatusUpdate = "../Claims/Claims_Status_Update.aspx";

        //Claim search
        public const string UrlClaimSearch = "../Claims/ClaimSearch.aspx";

        public const string Save = "Save";
        public const string Close = "Cancel";
        public const string Cancel = "Cancel";

        //Tariff Name Mapping
        public const string UrlTariffNameSummary = "../CoreConfig/TariffNameMappingSummary.aspx";
        public const string UrlTariffNameDetail = "../CoreConfig/TariffNameMapping.aspx";


        //Disease Group
        public const string UrlDiseaseGroupSummary = "../BasicConfig/DiseaseGroupSummary.aspx";
        public const string UrlDiseaseGroupDetail = "../BasicConfig/DiseaseGroupDetail.aspx";

        //Disease Group
        public const string UrlProcedureGroupSummary = "../BasicConfig/ProcedureGroupSummary.aspx";
        public const string UrlProcedureGroupDetail = "../BasicConfig/ProcedureGroupDetail.aspx";

        //RCM Dash Board
        public const string UrlRCMDashBoard = "../Claims/RCM_DashBoard.aspx";
        
        //Claims Submission
        public const string UrlClaimsSubmission = "../Claims/ClaimSubmit_V2_1.aspx";
        public const string UrlRCMUserMappingSummary = "RCMUserMappingSummary.aspx";
        public const string UrlRCMUserMapping ="RCMUserMapping.aspx";

        //Preauth Submission
        public const string UrlPreauthSubmission = "PreAuthReqY_New_V3.aspx";

        //provider rate sheet

        public const string urlprate = "ProviderRateSheetv3.aspx";
        #endregion


        #region Session Variables

        //Adjustments
        public const string SessionAdjustments = "Adjustments";

        //Data Entities
        public const string SessionErrorList = "ErrorList";
        public const string SessionErrorMessage = "ErrorMessage";
        public const string SessionSearchData = "SearchData";

        #endregion

        //Courier
        public const string UrlCourierDetails = "../Claims/CourierDetail.aspx";

        public static string ErrorlogPath = System.Configuration.ConfigurationManager.AppSettings["ErrorLogPath"];

        public string ValidateMessage(string name, string message)
        {
            string strScript = string.Empty;
            strScript = "<script>";
            strScript = strScript + "window.showModalDialog('../Common/ValidationMessages.aspx','Error Page','dialogWidth:550px;dialogHeight:300px;left:150px;top:200px;status:no;titlebar=yes|no|1|0');";
            strScript = strScript + "</script>";
            return strScript;
        }
        public const string PrivateWardEligibility = "Private ward eligibility: 15% more.";
        public const string GeneralWardEligibility = "General ward eligibility: 10% less.";

    }
}
