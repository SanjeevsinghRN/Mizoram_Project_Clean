using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HospitalEmpanelmentDataBO
/// </summary>
public class HospitalEmpanelmentDataBO_v1
{
    #region CONSTRUCTOR
    public HospitalEmpanelmentDataBO_v1()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _PROVIDER_STATUS = string.Empty;
    private string _PROVIDER_SUBMIT_TIME = string.Empty;

    private string _VALIDATOR_STATUS = string.Empty;
    private string _VALIDATOR_REMARKS = string.Empty;
    private string _VALIDATOR_TIME = string.Empty;
    private string _VALIDATOR_BY = string.Empty;

    private string _APPROVE_STATUS = string.Empty;
    private string _APPROVE_REMARKS = string.Empty;
    private string _APPROVE_TIME = string.Empty;
    private string _APPROVE_BY = string.Empty;

    private string _PAYER_CODE = string.Empty;
    private string _PAYER_SCHEME = string.Empty;
    private string _PROVIDER_ENTITY_NAME = string.Empty;
    private string _PROVIDER_OWNERSHIP = string.Empty;

    private Boolean _IS_PROVIDER_NEW;
    private string _PROVIDER_TYPE = string.Empty;
    private string _ADDRESS = string.Empty;
    private string _CITY = string.Empty;

    private string _PINCODE = string.Empty;
    private string _DISTRICT = string.Empty;
    private string _LANDMARK = string.Empty;
    private string _STATE = string.Empty;

    private string _COUNTRY = string.Empty;
    private string _TELEPHONE = string.Empty;
    private string _MOBILE = string.Empty;
    private string _FAX = string.Empty;

    private string _EMAIL = string.Empty;
    private string _ALTERNATE_CONTACT_NO = string.Empty;
    private string _ALTERNATE_EMAIL = string.Empty;
    private string _ALTERNATE_COM_ADDRESS = string.Empty;

    private string _WEB_ADDRESS = string.Empty;
    private string _MD_NAME = string.Empty;
    private string _MD_MOBILE = string.Empty;
    private string _MD_EMAIL = string.Empty;

    private string _MD_FAX = string.Empty;
    private string _REGISTRATION_NO = string.Empty;
    private string _REGISTRATION_DATE = string.Empty;
    private string _EXPIRY_DATE = string.Empty;

    private string _REGISTRATION_DOC = string.Empty;
    private string _DECLERATION_FORM = string.Empty;
    private string _HOSPITAL_PHOTO = string.Empty;
    private string _PAN_TYPE = string.Empty;

    private string _PAN_NO = string.Empty;
    private string _TAN_NO = string.Empty;
    private string _SERVICE_TAX_REG_NO = string.Empty;
    private string _NAME_ON_PAN_CARD = string.Empty;

    private string _FATHER_PROMOTER_NAME = string.Empty;
    private string _DATE_OF_INCORPORATION = string.Empty;
    private string _SCANNED_FILE = string.Empty;
    private string _TAX_EXEMPT = string.Empty;

    private Decimal _TDS_PERCENT = 0;
    private string _EXEMPT_FROM_DATE = string.Empty;
    private string _EXEMPT_TO_DATE = string.Empty;
    private string _TAX_EXEMPT_REASON = string.Empty;

    private string _SERVICE_TAX_REG_FROM = string.Empty;
    private string _SERVICE_TAX_REG_TO = string.Empty;
    private string _TAX_EXEMPT_CERT = string.Empty;
    private string _TAN_CERTIFICATE = string.Empty;

    private string _SERVICE_TAX_CERT = string.Empty;
    private string _PROVIDER_BANK = string.Empty;
    private string _PROVIDER_BANK_BRANCH = string.Empty;
    private string _PROVIDER_IFSC_CODE = string.Empty;

    private string _PROVIDER_ACCOUNT_TYPE = string.Empty;
    private string _PROVIDER_ACCOUNT_NO = string.Empty;
    private string _PROVIDER_BEN_NAME = string.Empty;
    private int _PROVIDER_BED_STRENGTH = 0;

    private int _GENERAL_WARD_BEDS = 0;
    private int _NO_OF_BEDS_MALE = 0;
    private int _NO_OF_BEDS_FEMALE = 0;
    private int _GENERAL_WARD_THEATRES_NO = 0;
    private Boolean _ISAPPROVALREQUESTED;

    private int  _ICU_FACILITY_NO_BEDS =0;
    private int _POST_OP_FACILITY_NO_BEDS = 0;
    private int _STEP_DOWN_FACILITY_NO_BEDS = 0;
    private string _BASIC_DIAGNOSTIC_DETAILS = string.Empty;

    private string _PATHOLOGY_BIOCHEMISTRY = string.Empty;
    private string _ECG = string.Empty;
    private string _XRAY = string.Empty;
    private string _ADVANCED_DIAG_FACILITY_AVAIL = string.Empty;

    private string _ADVANCED_DIAG_FACILITY_DETAIL = string.Empty;
    private string _ADVANCED_DIAG_FACILITY_DOC = string.Empty;
    private string _TIEDUP_FACILITY = string.Empty;
    private long _DIST_OF_TIEDUP_FACILITY = 0;

    private string _MOU_DOCUMENT = string.Empty;
    private Boolean _ROUND_CLOCK_ANES_FAC_AVAIL;
    private string _ANESTHETIST = string.Empty;
    private string _ANESTH_MOBILE = string.Empty;

    private string _ANESTH_EMAIL = string.Empty;
    private string _ANESTH_REGISTRATION_NO = string.Empty;
    private string _ANESTH_QUALIFICATION = string.Empty;
    private string _ANESTH_COLLEGE_UNIVERSITY = string.Empty;

    private int _ANESTH_YEARS_OF_EXP = 0;
    private long _OUT_PATIENTS_CASES_CURR_YEAR = 0;
    private long _OUT_PATIENTS_CASES_PREV_YEAR = 0;
    private long _OUT_PATIENTS_CASES_TWO_YEARS_PAST = 0;

    private long _IN_PATIENTS_CASES_CURR_YEAR = 0;
    private long _IN_PATIENTS_CASES_PREV_YEAR = 0;
    private long _IN_PATIENTS_CASES_TWO_YEARS_PAST = 0;
    private string _DETAILS_FACULTY_FULL_TIME = string.Empty;

    private string _FUTURE_EXPANSION_PLANS = string.Empty;
    private string _APPLICANT_DEPARTMENT = string.Empty;
    private string _APPLICANT_NAME = string.Empty;
    private string _APPLICANT_JOB_ROLE = string.Empty;

    private string _APPLICANT_EMAIL_ID = string.Empty;
    private string _APPLICANT_TELEPHONE_NO = string.Empty;
    private string _APPLICANT_FAX_NO = string.Empty;
    private string _APPLICANT_MOBILE_NO = string.Empty;

    private string _SIGNED_SEALED_APP_FORM = string.Empty;
    private string _SIGNED_SELALED_PACK_RATE_LIST = string.Empty;
    private string _SIGNED_SEALED_APP_FORM_REMARKS = string.Empty;
    private string _SIGNED_SELALED_PACK_RATE_LIST_REMARKS = string.Empty;

    private string _CREATED_BY = string.Empty;
    private string _CREATED_ON = string.Empty;
    private string _CURRENT_STATUS = string.Empty;

    private string _NABH_GOI_STANDARD = string.Empty;
    private string _NABH_GOI_STANDARD_FILE = string.Empty;
    private string _NABH_GOI_STANDARD_REMARKS = string.Empty;

    private string _HOSP_SPECIALITY = string.Empty;
    private string _HOSP_TYPE = string.Empty;
    private string _MD_DEPARTMENT = string.Empty;
    private string _MD_CEO = string.Empty;

    private string _DOCUEMNT1_TEXT = string.Empty;
    private string _DOCUEMNT1= string.Empty;
    private string _DOCUEMNT1_REMARKS = string.Empty;

    private string _DOCUEMNT2_TEXT = string.Empty;
    private string _DOCUEMNT2 = string.Empty;
    private string _DOCUEMNT2_REMARKS = string.Empty;

    private string _DOCUEMNT3_TEXT = string.Empty;
    private string _DOCUEMNT3 = string.Empty;
    private string _DOCUEMNT3_REMARKS = string.Empty;

    private string _DOCUEMNT4_TEXT = string.Empty;
    private string _DOCUEMNT4 = string.Empty;
    private string _DOCUEMNT4_REMARKS = string.Empty;

    private string _DOCUEMNT5_TEXT = string.Empty;
    private string _DOCUEMNT5 = string.Empty;
    private string _DOCUEMNT5_REMARKS = string.Empty;

    private string _SPECIALITY = string.Empty;
    private long _SPECIALIST_ID = 0;
    private string _SPECIALIST_NAME = string.Empty;
    private string _SPECIALIST_CERTIFICATE = string.Empty;
    private string _SPECIALIST_REMARKS = string.Empty;
    private string _SPECIALIST_OTHER_PRACTICING_HOSPITALS = string.Empty;

    private string _MOBILE_NO = string.Empty;
    private double _NO_CASES_HANDLED = 0;
    private string _QUALIFICATION = string.Empty;
    private int _EXPERIENCE = 0;
    private string _CONTRACT_TYPE = string.Empty;

    private string _ICU = string.Empty;
    private string _PROVIDER_REMARKS = string.Empty;

    #endregion

    #region PROPERTIES
    public bool ISAPPROVALREQUESTED
    {
        get { return _ISAPPROVALREQUESTED; }
        set { _ISAPPROVALREQUESTED = value; }
    }
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public long HID
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public string PROVIDER_STATUS
    {
        get { return _PROVIDER_STATUS; }
        set { _PROVIDER_STATUS = value; }
    }
    public string PROVIDER_SUBMIT_TIME
    {
        get { return _PROVIDER_SUBMIT_TIME; }
        set { _PROVIDER_SUBMIT_TIME = value; }
    }

    public string VALIDATOR_STATUS
    {
        get { return _VALIDATOR_STATUS; }
        set { _VALIDATOR_STATUS = value; }
    }
    public string VALIDATOR_REMARKS
    {
        get { return _VALIDATOR_REMARKS; }
        set { _VALIDATOR_REMARKS = value; }
    }
    public string VALIDATOR_TIME
    {
        get { return _VALIDATOR_TIME; }
        set { _VALIDATOR_TIME = value; }
    }
    public string VALIDATOR_BY
    {
        get { return _VALIDATOR_BY; }
        set { _VALIDATOR_BY = value; }
    }

    public string APPROVE_STATUS
    {
        get { return _APPROVE_STATUS; }
        set { _APPROVE_STATUS = value; }
    }
    public string APPROVE_REMARKS
    {
        get { return _APPROVE_REMARKS; }
        set { _APPROVE_REMARKS = value; }
    }
    public string APPROVE_TIME
    {
        get { return _APPROVE_TIME; }
        set { _APPROVE_TIME = value; }
    }
    public string APPROVE_BY
    {
        get { return _APPROVE_BY; }
        set { _APPROVE_BY = value; }
    }

    public string PAYER_CODE
    {
        get { return _PAYER_CODE; }
        set { _PAYER_CODE = value; }
    }
    public string PAYER_SCHEME
    {
        get { return _PAYER_SCHEME; }
        set { _PAYER_SCHEME = value; }
    }
    public string PROVIDER_ENTITY_NAME
    {
        get { return _PROVIDER_ENTITY_NAME; }
        set { _PROVIDER_ENTITY_NAME = value; }
    }
    public string PROVIDER_OWNERSHIP
    {
        get { return _PROVIDER_OWNERSHIP; }
        set { _PROVIDER_OWNERSHIP = value; }
    }

    public Boolean IS_PROVIDER_NEW
    {
        get { return _IS_PROVIDER_NEW; }
        set { _IS_PROVIDER_NEW = value; }
    }
    public string PROVIDER_TYPE
    {
        get { return _PROVIDER_TYPE; }
        set { _PROVIDER_TYPE = value; }
    }
    public string ADDRESS
    {
        get { return _ADDRESS; }
        set { _ADDRESS = value; }
    }
    public string CITY
    {
        get { return _CITY; }
        set { _CITY = value; }
    }

    public string PINCODE
    {
        get { return _PINCODE; }
        set { _PINCODE = value; }
    }
    public string DISTRICT
    {
        get { return _DISTRICT; }
        set { _DISTRICT = value; }
    }
    public string LANDMARK
    {
        get { return _LANDMARK; }
        set { _LANDMARK = value; }
    }
    public string STATE
    {
        get { return _STATE; }
        set { _STATE = value; }
    }

    public string COUNTRY
    {
        get { return _COUNTRY; }
        set { _COUNTRY = value; }
    }
    public string TELEPHONE
    {
        get { return _TELEPHONE; }
        set { _TELEPHONE = value; }
    }
    public string MOBILE
    {
        get { return _MOBILE; }
        set { _MOBILE = value; }
    }
    public string FAX
    {
        get { return _FAX; }
        set { _FAX = value; }
    }

    public string EMAIL
    {
        get { return _EMAIL; }
        set { _EMAIL = value; }
    }
    public string ALTERNATE_CONTACT_NO
    {
        get { return _ALTERNATE_CONTACT_NO; }
        set { _ALTERNATE_CONTACT_NO = value; }
    }
    public string ALTERNATE_EMAIL
    {
        get { return _ALTERNATE_EMAIL; }
        set { _ALTERNATE_EMAIL = value; }
    }
    public string ALTERNATE_COM_ADDRESS
    {
        get { return _ALTERNATE_COM_ADDRESS; }
        set { _ALTERNATE_COM_ADDRESS = value; }
    }

    public string WEB_ADDRESS 
    {
        get { return _WEB_ADDRESS; }
        set { _WEB_ADDRESS = value; }
    }
    public string MD_NAME
    {
        get { return _MD_NAME; }
        set { _MD_NAME = value; }
    }
    public string MD_MOBILE
    {
        get { return _MD_MOBILE; }
        set { _MD_MOBILE = value; }
    }
    public string MD_EMAIL
    {
        get { return _MD_EMAIL; }
        set { _MD_EMAIL = value; }
    }

    public string MD_FAX
    {
        get { return _MD_FAX; }
        set { _MD_FAX = value; }
    }
    public string REGISTRATION_NO
    {
        get { return _REGISTRATION_NO; }
        set { _REGISTRATION_NO = value; }
    }
    public string REGISTRATION_DATE
    {
        get { return _REGISTRATION_DATE; }
        set { _REGISTRATION_DATE = value; }
    }
    public string EXPIRY_DATE
    {
        get { return _EXPIRY_DATE; }
        set { _EXPIRY_DATE = value; }
    }

    public string REGISTRATION_DOC 
    {
        get { return _REGISTRATION_DOC; }
        set { _REGISTRATION_DOC = value; }
    }
    public string DECLERATION_FORM
    {
        get { return _DECLERATION_FORM; }
        set { _DECLERATION_FORM = value; }
    }
    public string HOSPITAL_PHOTO
    {
        get { return _HOSPITAL_PHOTO; }
        set { _HOSPITAL_PHOTO = value; }
    }
    public string PAN_TYPE
    {
        get { return _PAN_TYPE; }
        set { _PAN_TYPE = value; }
    }

    public string PAN_NO
    {
        get { return _PAN_NO; }
        set { _PAN_NO = value; }
    }
    public string TAN_NO
    {
        get { return _TAN_NO; }
        set { _TAN_NO = value; }
    }
    public string SERVICE_TAX_REG_NO
    {
        get { return _SERVICE_TAX_REG_NO; }
        set { _SERVICE_TAX_REG_NO = value; }
    }
    public string NAME_ON_PAN_CARD
    {
        get { return _NAME_ON_PAN_CARD; }
        set { _NAME_ON_PAN_CARD = value; }
    }

    public string FATHER_PROMOTER_NAME
    {
        get { return _FATHER_PROMOTER_NAME; }
        set { _FATHER_PROMOTER_NAME = value; }
    }
    public string DATE_OF_INCORPORATION
    {
        get { return _DATE_OF_INCORPORATION; }
        set { _DATE_OF_INCORPORATION = value; }
    }
    public string SCANNED_FILE
    {
        get { return _SCANNED_FILE; }
        set { _SCANNED_FILE = value; }
    }
    public string TAX_EXEMPT
    {
        get { return _TAX_EXEMPT; }
        set { _TAX_EXEMPT = value; }
    }

    public decimal TDS_PERCENT
    {
        get { return _TDS_PERCENT; }
        set { _TDS_PERCENT = value; }
    }
    public string EXEMPT_FROM_DATE 
    {
        get { return _EXEMPT_FROM_DATE; }
        set { _EXEMPT_FROM_DATE = value; }
    }
    public string EXEMPT_TO_DATE 
    {
        get { return _EXEMPT_TO_DATE; }
        set { _EXEMPT_TO_DATE = value; }
    }
    public string TAX_EXEMPT_REASON
    {
        get { return _TAX_EXEMPT_REASON; }
        set { _TAX_EXEMPT_REASON = value; }
    }

    public string SERVICE_TAX_REG_FROM
    {
        get { return _SERVICE_TAX_REG_FROM; }
        set { _SERVICE_TAX_REG_FROM = value; }
    }
    public string SERVICE_TAX_REG_TO
    {
        get { return _SERVICE_TAX_REG_TO; }
        set { _SERVICE_TAX_REG_TO = value; }
    }
    public string TAX_EXEMPT_CERT
    {
        get { return _TAX_EXEMPT_CERT; }
        set { _TAX_EXEMPT_CERT = value; }
    }
    public string TAN_CERTIFICATE
    {
        get { return _TAN_CERTIFICATE; }
        set { _TAN_CERTIFICATE = value; }
    }

    public string SERVICE_TAX_CERT
    {
        get { return _SERVICE_TAX_CERT; }
        set { _SERVICE_TAX_CERT = value; }
    }
    public string PROVIDER_BANK
    {
        get { return _PROVIDER_BANK; }
        set { _PROVIDER_BANK = value; }
    }
    public string PROVIDER_BANK_BRANCH
    {
        get { return _PROVIDER_BANK_BRANCH; }
        set { _PROVIDER_BANK_BRANCH = value; }
    }
    public string PROVIDER_IFSC_CODE
    {
        get { return _PROVIDER_IFSC_CODE; }
        set { _PROVIDER_IFSC_CODE = value; }
    }

    public string PROVIDER_ACCOUNT_TYPE
    {
        get { return _PROVIDER_ACCOUNT_TYPE; }
        set { _PROVIDER_ACCOUNT_TYPE = value; }
    }
    public string PROVIDER_ACCOUNT_NO
    {
        get { return _PROVIDER_ACCOUNT_NO; }
        set { _PROVIDER_ACCOUNT_NO = value; }
    }
    public string PROVIDER_BEN_NAME
    {
        get { return _PROVIDER_BEN_NAME; }
        set { _PROVIDER_BEN_NAME = value; }
    }
    public int PROVIDER_BED_STRENGTH
    {
        get { return _PROVIDER_BED_STRENGTH; }
        set { _PROVIDER_BED_STRENGTH = value; }
    }

    public int GENERAL_WARD_BEDS 
    {
        get { return _GENERAL_WARD_BEDS; }
        set { _GENERAL_WARD_BEDS = value; }
    }
    public int NO_OF_BEDS_MALE
    {
        get { return _NO_OF_BEDS_MALE; }
        set { _NO_OF_BEDS_MALE = value; }
    }
    public int NO_OF_BEDS_FEMALE
    {
        get { return _NO_OF_BEDS_FEMALE; }
        set { _NO_OF_BEDS_FEMALE = value; }
    }
    public int GENERAL_WARD_THEATRES_NO
    {
        get { return _GENERAL_WARD_THEATRES_NO; }
        set { _GENERAL_WARD_THEATRES_NO = value; }
    }

    public int ICU_FACILITY_NO_BEDS 
    {
        get { return _ICU_FACILITY_NO_BEDS; }
        set { _ICU_FACILITY_NO_BEDS = value; }
    }
    public int POST_OP_FACILITY_NO_BEDS 
    {
        get { return _POST_OP_FACILITY_NO_BEDS; }
        set { _POST_OP_FACILITY_NO_BEDS = value; }
    }
    public int STEP_DOWN_FACILITY_NO_BEDS
    {
        get { return _STEP_DOWN_FACILITY_NO_BEDS; }
        set { _STEP_DOWN_FACILITY_NO_BEDS = value; }
    }
    public string BASIC_DIAGNOSTIC_DETAILS
    {
        get { return _BASIC_DIAGNOSTIC_DETAILS; }
        set { _BASIC_DIAGNOSTIC_DETAILS = value; }
    }

    public string PATHOLOGY_BIOCHEMISTRY
    {
        get { return _PATHOLOGY_BIOCHEMISTRY; }
        set { _PATHOLOGY_BIOCHEMISTRY = value; }
    }
    public string ECG 
    {
        get { return _ECG; }
        set { _ECG = value; }
    }
    public string XRAY
    {
        get { return _XRAY; }
        set { _XRAY = value; }
    }
    public string ADVANCED_DIAG_FACILITY_AVAIL
    {
        get { return _ADVANCED_DIAG_FACILITY_AVAIL; }
        set { _ADVANCED_DIAG_FACILITY_AVAIL = value; }
    }

    public string ADVANCED_DIAG_FACILITY_DETAIL
    {
        get { return _ADVANCED_DIAG_FACILITY_DETAIL; }
        set { _ADVANCED_DIAG_FACILITY_DETAIL = value; }
    }
    public string ADVANCED_DIAG_FACILITY_DOC
    {
        get { return _ADVANCED_DIAG_FACILITY_DOC; }
        set { _ADVANCED_DIAG_FACILITY_DOC = value; }
    }
    public string TIEDUP_FACILITY
    {
        get { return _TIEDUP_FACILITY; }
        set { _TIEDUP_FACILITY = value; }
    }
    public long DIST_OF_TIEDUP_FACILITY
    {
        get { return _DIST_OF_TIEDUP_FACILITY; }
        set { _DIST_OF_TIEDUP_FACILITY = value; }
    }

    public string MOU_DOCUMENT
    {
        get { return _MOU_DOCUMENT; }
        set { _MOU_DOCUMENT = value; }
    }
    public Boolean ROUND_CLOCK_ANES_FAC_AVAIL
    {
        get { return _ROUND_CLOCK_ANES_FAC_AVAIL; }
        set { _ROUND_CLOCK_ANES_FAC_AVAIL = value; }
    }
    public string ANESTHETIST
    {
        get { return _ANESTHETIST; }
        set { _ANESTHETIST = value; }
    }
    public string ANESTH_MOBILE
    {
        get { return _ANESTH_MOBILE; }
        set { _ANESTH_MOBILE = value; }
    }

    public string ANESTH_EMAIL
    {
        get { return _ANESTH_EMAIL; }
        set { _ANESTH_EMAIL = value; }
    }
    public string ANESTH_REGISTRATION_NO
    {
        get { return _ANESTH_REGISTRATION_NO; }
        set { _ANESTH_REGISTRATION_NO = value; }
    }
    public string ANESTH_QUALIFICATION
    {
        get { return _ANESTH_QUALIFICATION; }
        set { _ANESTH_QUALIFICATION = value; }
    }
    public string ANESTH_COLLEGE_UNIVERSITY
    {
        get { return _ANESTH_COLLEGE_UNIVERSITY; }
        set { _ANESTH_COLLEGE_UNIVERSITY = value; }
    }

    public int ANESTH_YEARS_OF_EXP
    {
        get { return _ANESTH_YEARS_OF_EXP; }
        set { _ANESTH_YEARS_OF_EXP = value; }
    }
    public long OUT_PATIENTS_CASES_CURR_YEAR
    {
        get { return _OUT_PATIENTS_CASES_CURR_YEAR; }
        set { _OUT_PATIENTS_CASES_CURR_YEAR = value; }
    }
    public long OUT_PATIENTS_CASES_PREV_YEAR
    {
        get { return _OUT_PATIENTS_CASES_PREV_YEAR; }
        set { _OUT_PATIENTS_CASES_PREV_YEAR = value; }
    }
    public long OUT_PATIENTS_CASES_TWO_YEARS_PAST
    {
        get { return _OUT_PATIENTS_CASES_TWO_YEARS_PAST; }
        set { _OUT_PATIENTS_CASES_TWO_YEARS_PAST = value; }
    }

    public long IN_PATIENTS_CASES_CURR_YEAR
    {
        get { return _IN_PATIENTS_CASES_CURR_YEAR; }
        set { _IN_PATIENTS_CASES_CURR_YEAR = value; }
    }
    public long IN_PATIENTS_CASES_PREV_YEAR
    {
        get { return _IN_PATIENTS_CASES_PREV_YEAR; }
        set { _IN_PATIENTS_CASES_PREV_YEAR = value; }
    }
    public long IN_PATIENTS_CASES_TWO_YEARS_PAST
    {
        get { return _IN_PATIENTS_CASES_TWO_YEARS_PAST; }
        set { _IN_PATIENTS_CASES_TWO_YEARS_PAST = value; }
    }
    public string DETAILS_FACULTY_FULL_TIME
    {
        get { return _DETAILS_FACULTY_FULL_TIME; }
        set { _DETAILS_FACULTY_FULL_TIME = value; }
    }

    public string FUTURE_EXPANSION_PLANS
    {
        get { return _FUTURE_EXPANSION_PLANS; }
        set { _FUTURE_EXPANSION_PLANS = value; }
    }
    public string APPLICANT_DEPARTMENT
    {
        get { return _APPLICANT_DEPARTMENT; }
        set { _APPLICANT_DEPARTMENT = value; }
    }
    public string APPLICANT_NAME
    {
        get { return _APPLICANT_NAME; }
        set { _APPLICANT_NAME = value; }
    }
    public string APPLICANT_JOB_ROLE
    {
        get { return _APPLICANT_JOB_ROLE; }
        set { _APPLICANT_JOB_ROLE = value; }
    }

    public string APPLICANT_EMAIL_ID
    {
        get { return _APPLICANT_EMAIL_ID; }
        set { _APPLICANT_EMAIL_ID = value; }
    }
    public string APPLICANT_TELEPHONE_NO
    {
        get { return _APPLICANT_TELEPHONE_NO; }
        set { _APPLICANT_TELEPHONE_NO = value; }
    }
    public string APPLICANT_FAX_NO
    {
        get { return _APPLICANT_FAX_NO; }
        set { _APPLICANT_FAX_NO = value; }
    }
    public string APPLICANT_MOBILE_NO
    {
        get { return _APPLICANT_MOBILE_NO; }
        set { _APPLICANT_MOBILE_NO = value; }
    }

    public string SIGNED_SEALED_APP_FORM
    {
        get { return _SIGNED_SEALED_APP_FORM; }
        set { _SIGNED_SEALED_APP_FORM = value; }
    }
    public string SIGNED_SELALED_PACK_RATE_LIST
    {
        get { return _SIGNED_SELALED_PACK_RATE_LIST; }
        set { _SIGNED_SELALED_PACK_RATE_LIST = value; }
    }
    public string SIGNED_SEALED_APP_FORM_REMARKS
    {
        get { return _SIGNED_SEALED_APP_FORM_REMARKS; }
        set { _SIGNED_SEALED_APP_FORM_REMARKS = value; }
    }
    public string SIGNED_SELALED_PACK_RATE_LIST_REMARKS
    {
        get { return _SIGNED_SELALED_PACK_RATE_LIST_REMARKS; }
        set { _SIGNED_SELALED_PACK_RATE_LIST_REMARKS = value; }
    }


    public string CREATED_BY
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }
    public string CREATED_ON
    {
        get { return _CREATED_ON; }
        set { _CREATED_ON = value; }
    }
    public string CURRENT_STATUS
    {
        get { return _CURRENT_STATUS; }
        set { _CURRENT_STATUS = value; }
    }

    public string NABH_GOI_STANDARD
    {
        get { return _NABH_GOI_STANDARD; }
        set { _NABH_GOI_STANDARD = value; }
    }

    public string NABH_GOI_STANDARD_FILE
    {
        get { return _NABH_GOI_STANDARD_FILE; }
        set { _NABH_GOI_STANDARD_FILE = value; }
    }

    public string NABH_GOI_STANDARD_REMARKS
    {
        get { return _NABH_GOI_STANDARD_REMARKS; }
        set { _NABH_GOI_STANDARD_REMARKS = value; }
    }

    public string HOSP_SPECIALITY
    {
        get { return _HOSP_SPECIALITY; }
        set { _HOSP_SPECIALITY = value; }
    }

    public string HOSP_TYPE
    {
        get { return _HOSP_TYPE; }
        set { _HOSP_TYPE = value; }
    }

    public string MD_DEPARTMENT
    {
        get { return _MD_DEPARTMENT; }
        set { _MD_DEPARTMENT = value; }
    }

    public string MD_CEO
    {
        get { return _MD_CEO; }
        set { _MD_CEO = value; }
    }

    public string DOCUEMNT1_TEXT
    {
        get { return _DOCUEMNT1_TEXT; }
        set { _DOCUEMNT1_TEXT = value; }
    }
    public string DOCUEMNT1
    {
        get { return _DOCUEMNT1; }
        set { _DOCUEMNT1 = value; }
    }

    public string DOCUEMNT1_REMARKS
    {
        get { return _DOCUEMNT1_REMARKS; }
        set { _DOCUEMNT1_REMARKS = value; }
    }

    public string DOCUEMNT2_TEXT
    {
        get { return _DOCUEMNT2_TEXT; }
        set { _DOCUEMNT2_TEXT = value; }
    }
    public string DOCUEMNT2
    {
        get { return _DOCUEMNT2; }
        set { _DOCUEMNT2 = value; }
    }

    public string DOCUEMNT2_REMARKS
    {
        get { return _DOCUEMNT2_REMARKS; }
        set { _DOCUEMNT2_REMARKS = value; }
    }

    public string DOCUEMNT3_TEXT
    {
        get { return _DOCUEMNT3_TEXT; }
        set { _DOCUEMNT3_TEXT = value; }
    }
    public string DOCUEMNT3
    {
        get { return _DOCUEMNT3; }
        set { _DOCUEMNT3 = value; }
    }

    public string DOCUEMNT3_REMARKS
    {
        get { return _DOCUEMNT3_REMARKS; }
        set { _DOCUEMNT3_REMARKS = value; }
    }

    public string DOCUEMNT4_TEXT
    {
        get { return _DOCUEMNT4_TEXT; }
        set { _DOCUEMNT4_TEXT = value; }
    }
    public string DOCUEMNT4
    {
        get { return _DOCUEMNT4; }
        set { _DOCUEMNT4 = value; }
    }

    public string DOCUEMNT4_REMARKS
    {
        get { return _DOCUEMNT4_REMARKS; }
        set { _DOCUEMNT4_REMARKS = value; }
    }

    public string DOCUEMNT5_TEXT
    {
        get { return _DOCUEMNT5_TEXT; }
        set { _DOCUEMNT5_TEXT = value; }
    }
    public string DOCUEMNT5
    {
        get { return _DOCUEMNT5; }
        set { _DOCUEMNT5 = value; }
    }

    public string DOCUEMNT5_REMARKS
    {
        get { return _DOCUEMNT5_REMARKS; }
        set { _DOCUEMNT5_REMARKS = value; }
    }

    public string SPECIALITY
    {
        get { return _SPECIALITY; }
        set { _SPECIALITY = value; }
    }
    public long SPECIALIST_ID
    {
        get { return _SPECIALIST_ID; }
        set { _SPECIALIST_ID = value; }
    }
    public string SPECIALIST_NAME
    {
        get { return _SPECIALIST_NAME; }
        set { _SPECIALIST_NAME = value; }
    }
    public string MOBILE_NO
    {
        get { return _MOBILE_NO; }
        set { _MOBILE_NO = value; }
    }
    public double NO_CASES_HANDLED
    {
        get { return _NO_CASES_HANDLED; }
        set { _NO_CASES_HANDLED = value; }
    }
    public string QUALIFICATION
    {
        get { return _QUALIFICATION; }
        set { _QUALIFICATION = value; }
    }
    public int EXPERIENCE
    {
        get { return _EXPERIENCE; }
        set { _EXPERIENCE = value; }
    }
    public string CONTRACT_TYPE
    {
        get { return _CONTRACT_TYPE; }
        set { _CONTRACT_TYPE = value; }
    }
    public string SPECIALIST_CERTIFICATE
    {
        get { return _SPECIALIST_CERTIFICATE; }
        set { _SPECIALIST_CERTIFICATE = value; }
    }
    public string SPECIALIST_REMARKS
    {
        get { return _SPECIALIST_REMARKS; }
        set { _SPECIALIST_REMARKS = value; }
    }
    public string SPECIALIST_OTHER_PRACTICING_HOSPITALS
    {
        get { return _SPECIALIST_OTHER_PRACTICING_HOSPITALS; }
        set { _SPECIALIST_OTHER_PRACTICING_HOSPITALS = value; }
    }
    public string ICU
    {
        get { return _ICU; }
        set { _ICU = value; }
    }

    public string PROVIDER_REMARKS
    {
        get { return _PROVIDER_REMARKS; }
        set { _PROVIDER_REMARKS = value; }
    }
    //here 
    //public List<Employee> Employeelst { get; set; }
    public List<Employee> Employeelst { get; set; } = new List<Employee>();

    #endregion
}


public class HospitalEmpanelEmployeeRequest
{
    public List<Employee> Employeelst { get; set; }
    public string RefNo { get; set; }
    public string Hid { get; set; }
}
public class ApiResponse_dt
{
    public DataTable Data { get; set; }
    public string Message { get; set; }
}
public class HospitalEmpanelRequestDetai
{
    public string Entity_Name { get; set; }
    public string HidPayerCode { get; set; }
    //public
}
//Hospital Employee Details
public class Employee
{
    public string Name { get; set; }
    public string Designation { get; set; }
    public string Department { get; set; }
    public string Email { get; set; }
    public string Fax { get; set; }
    public string Mobile { get; set; }
}
public class HospEmpanelSpecialistsDetailBO
{
    #region CONSTRUCTOR
    public HospEmpanelSpecialistsDetailBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private string _HID = string.Empty;
    private string _SPECIALITY = string.Empty;
    private long _SPECIALIST_ID = 0;

    private string _SPECIALIST_NAME = string.Empty;
    private string _REGISTRATION_NO = string.Empty;
    private string _QUALIFICATION = string.Empty;
    private int _EXPERIENCE = 0;

    private double _NO_CASES_HANDLED = 0;
    private string _CONTRACT_TYPE = string.Empty;
    private string _MOBILE_NO = string.Empty;
    private string _CREATED_BY = string.Empty;

    private string _CREATED_ON = string.Empty;

    private string _SPECIALIST_CERTIFICATE = string.Empty;
    private string _SPECIALIST_REMARKS = string.Empty;
    private string _SPECIALIST_OTHER_PRACTICING_HOSPITALS = string.Empty;

    private string _ICU = string.Empty;

    private string _DOCUEMNT1_TEXT = string.Empty;
    private string _DOCUEMNT1 = string.Empty;
    private string _DOCUEMNT1_REMARKS = string.Empty;

    private string _DOCUEMNT2_TEXT = string.Empty;
    private string _DOCUEMNT2 = string.Empty;
    private string _DOCUEMNT2_REMARKS = string.Empty;

    private string _DOCUEMNT3_TEXT = string.Empty;
    private string _DOCUEMNT3 = string.Empty;
    private string _DOCUEMNT3_REMARKS = string.Empty;

    private string _DOCUEMNT4_TEXT = string.Empty;
    private string _DOCUEMNT4 = string.Empty;
    private string _DOCUEMNT4_REMARKS = string.Empty;

    private string _DOCUEMNT5_TEXT = string.Empty;
    private string _DOCUEMNT5 = string.Empty;
    private string _DOCUEMNT5_REMARKS = string.Empty;
    #endregion

    #region PUBLIC PROPERTIES
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string HID
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public string SPECIALITY
    {
        get { return _SPECIALITY; }
        set { _SPECIALITY = value; }
    }
    public long SPECIALIST_ID
    {
        get { return _SPECIALIST_ID; }
        set { _SPECIALIST_ID = value; }
    }

    public string SPECIALIST_NAME
    {
        get { return _SPECIALIST_NAME; }
        set { _SPECIALIST_NAME = value; }
    }
    public string REGISTRATION_NO
    {
        get { return _REGISTRATION_NO; }
        set { _REGISTRATION_NO = value; }
    }
    public string QUALIFICATION
    {
        get { return _QUALIFICATION; }
        set { _QUALIFICATION = value; }
    }
    public int EXPERIENCE
    {
        get { return _EXPERIENCE; }
        set { _EXPERIENCE = value; }
    }

    public double NO_CASES_HANDLED
    {
        get { return _NO_CASES_HANDLED; }
        set { _NO_CASES_HANDLED = value; }
    }
    public string CONTRACT_TYPE
    {
        get { return _CONTRACT_TYPE; }
        set { _CONTRACT_TYPE = value; }
    }
    public string MOBILE_NO
    {
        get { return _MOBILE_NO; }
        set { _MOBILE_NO = value; }
    }
    public string CREATED_BY
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }

    public string CREATED_ON
    {
        get { return _CREATED_ON; }
        set { _CREATED_ON = value; }
    }

    public string SPECIALIST_CERTIFICATE
    {
        get { return _SPECIALIST_CERTIFICATE; }
        set { _SPECIALIST_CERTIFICATE = value; }
    }

    public string SPECIALIST_REMARKS
    {
        get { return _SPECIALIST_REMARKS; }
        set { _SPECIALIST_REMARKS = value; }
    }

    public string SPECIALIST_OTHER_PRACTICING_HOSPITALS
    {
        get { return _SPECIALIST_OTHER_PRACTICING_HOSPITALS; }
        set { _SPECIALIST_OTHER_PRACTICING_HOSPITALS = value; }
    }

    public string ICU
    {
        get { return _ICU; }
        set { _ICU = value; }
    }

    public string DOCUEMNT1_TEXT
    {
        get { return _DOCUEMNT1_TEXT; }
        set { _DOCUEMNT1_TEXT = value; }
    }
    public string DOCUEMNT1
    {
        get { return _DOCUEMNT1; }
        set { _DOCUEMNT1 = value; }
    }

    public string DOCUEMNT1_REMARKS
    {
        get { return _DOCUEMNT1_REMARKS; }
        set { _DOCUEMNT1_REMARKS = value; }
    }
    public string DOCUEMNT2_TEXT
    {
        get { return _DOCUEMNT2_TEXT; }
        set { _DOCUEMNT2_TEXT = value; }
    }
    public string DOCUEMNT2
    {
        get { return _DOCUEMNT2; }
        set { _DOCUEMNT2 = value; }
    }

    public string DOCUEMNT2_REMARKS
    {
        get { return _DOCUEMNT2_REMARKS; }
        set { _DOCUEMNT2_REMARKS = value; }
    }
    public string DOCUEMNT3_TEXT
    {
        get { return _DOCUEMNT3_TEXT; }
        set { _DOCUEMNT3_TEXT = value; }
    }
    public string DOCUEMNT3
    {
        get { return _DOCUEMNT3; }
        set { _DOCUEMNT3 = value; }
    }

    public string DOCUEMNT3_REMARKS
    {
        get { return _DOCUEMNT3_REMARKS; }
        set { _DOCUEMNT3_REMARKS = value; }
    }

    public string DOCUEMNT4_TEXT
    {
        get { return _DOCUEMNT4_TEXT; }
        set { _DOCUEMNT4_TEXT = value; }
    }
    public string DOCUEMNT4
    {
        get { return _DOCUEMNT4; }
        set { _DOCUEMNT4 = value; }
    }

    public string DOCUEMNT4_REMARKS
    {
        get { return _DOCUEMNT4_REMARKS; }
        set { _DOCUEMNT4_REMARKS = value; }
    }

    public string DOCUEMNT5_TEXT
    {
        get { return _DOCUEMNT5_TEXT; }
        set { _DOCUEMNT5_TEXT = value; }
    }
    public string DOCUEMNT5
    {
        get { return _DOCUEMNT5; }
        set { _DOCUEMNT5 = value; }
    }

    public string DOCUEMNT5_REMARKS
    {
        get { return _DOCUEMNT5_REMARKS; }
        set { _DOCUEMNT5_REMARKS = value; }
    }

    #endregion
}
public class CriteriaAndProcedure
{
    public string CriteriaId { get; set; }
    public string Available { get; set; }
    public string Remark { get; set; }
}
public class UnitsAndIcu
{
    public string Unit { get; set; }
    public string Designation { get; set; }
    public string Name { get; set; }
    public string RegNo { get; set; }
    public string Qualification { get; set; }
    public string Other_practicing_hospitals { get; set; }
    public string Document { get; set; }
}
public class Categories
{
    public string Categoryid { get; set; }
    public string Available { get; set; }
    public string Total_Beds { get; set; }
    public Decimal Cost_per_Bed { get; set; }
    public string No_Beds_Female { get; set; }
    public string No_Beds_Male { get; set; }
    public string Equipments { get; set; }
    public string Equipments_Photo_File { get; set; }
}
public class Critical_Facilities_Details
{
    public string CRITICAL_FACILITIESID { get; set;  }
    public string Available { get; set; }
    public string Working_Hours_From { get; set; }
    public string Working_Hours_To { get; set; }
    public string Is_Inhouse { get; set; }
    public string Upload_Affidavit_File { get; set; }
}
public class Equipment_Details
{
    public string Equipment_Typeid { get; set; }
    public string No_Equipments { get; set; }
    public string Equipment_Models { get; set; }
    public string Upload_File { get; set; }
}
public class Criterion
{
    public string CriterionType { get; set; }
    public string CriterionTypeId { get; set; }
    public string Available { get; set; }
    public string Remark { get; set; }
    public string Documnet { get; set; }
}

public class EmpanelCriterion
{
    public String RefNo { get; set; }
    public string HID { get; set; }
    public List<Criterion> listCritera { get; set; }
}
public class HospitalSpecialistInfo
{
    public List<CriteriaAndProcedure> lstCriteria { get; set; }
    public List<CriteriaAndProcedure> lstProc { get; set; }
    public List<UnitsAndIcu> lstUnits { get; set; }
    public List<UnitsAndIcu> lstICU { get; set; }
    public HospEmpanelSpecialistsDetailBO hospEmpanelSpecialistsDetailBO { get; set; } 
    public string HidFlag { get; set; }
}
public class GeneralInfrastructureInfo
{
   public List<Categories> lstCategories { get; set; }
   public  List<Critical_Facilities_Details> lstCritical_Facilities_Details { get; set; }
   public List<Equipment_Details> lstEquipment_Details { get; set; } 
   public List<UnitsAndIcu> lstDesigns { get; set; }
   public HospitalEmpanelmentDataBO_v1 hospitalEmpanelmentDataBO { get; set; }
}
public class PowerEntityViewBO
{
    #region CONSTRUCTOR
    public PowerEntityViewBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string _ENTITYCODE = string.Empty;
    string _ENTITYTYPE = string.Empty;
    string _SUBENTITYTYPE = string.Empty;
    string _ENTITYNAME = string.Empty;
    string _ADDRESS = string.Empty;
    string _LOC = string.Empty;
    float _PINCODE;
    string _STATE = string.Empty;
    string _COUNTRY = string.Empty;
    string _PHONE1 = string.Empty;
    string _PHONE2 = string.Empty;
    string _MOBILE = string.Empty;
    string _FAX = string.Empty;
    string _EMAIL = string.Empty;
    string _WEBADDRESS = string.Empty;
    string _ENTITYCREATEDBY = string.Empty;
    string _ISSMS = string.Empty;
    string _Industry = string.Empty;
    string _SubIndustry = string.Empty;
    string _Userid = string.Empty;
    string _username = string.Empty;
    string _Password = string.Empty;
    string _userrole = string.Empty;
    string _Createdby = string.Empty;
    string _Creatorrole = string.Empty;
    string _SecQuestion = string.Empty;
    string _SecAnswer = string.Empty;
    string _userPhone = string.Empty;
    string _usermobile = string.Empty;
    string _userFax = string.Empty;
    string _userEmail = string.Empty;
    string _PANNO = string.Empty;
    string _TANNO = string.Empty;
    string _TAXREGNO = string.Empty;
    string _ALTCONTACTNO = string.Empty;
    string _ALTEMAILID = string.Empty;
    string _ALTADDRESS = string.Empty;
    string _CREATORID = string.Empty;
    DateTime _DOB;
    string _CITY = string.Empty;
    string _OWNERTYPE = string.Empty;
    string _ENTITYSTATUS = string.Empty;
    string _ServiceType = string.Empty;
    string _Department = string.Empty;
    string _Block = string.Empty;
    string _District = string.Empty;
    string _groupId = string.Empty;
    string _ninId = string.Empty;

    string _Latitude = string.Empty;
    string _Longitude = string.Empty;
    string _hospDistrictCode = string.Empty;
    string _hospStatus = string.Empty;
    string _hospEmpnlDate = string.Empty;
    string _hospStatusUpdtDate = string.Empty;
    string _hospBlockUlbCode = string.Empty;
    string _hospVillageCode = string.Empty;
    string _hospSpecialityType = string.Empty;
    string _hospEstablishmentYear = string.Empty;
    string _hospSubType = string.Empty;
    string _pancardHolderName = string.Empty;
    string _hospLegalEntityName = string.Empty;
    string _hospLegalEntityRegNo = string.Empty;
    string _hospLegalEntityRegDate = string.Empty;
    string _hospHeadName = string.Empty;
    string _hospHeadIdProofNo = string.Empty;
    string _hospHeadContactNo = string.Empty;
    string _hospHeadEmail = string.Empty;
    string _hospSpocName = string.Empty;
    string _hospSpocIdProofNo = string.Empty;
    string _hospSpocContactNo = string.Empty;
    string _hospSpocEmail = string.Empty;
    string _nabhAccrediationNo = string.Empty;
    string _nabhAccrediationValidUpto = string.Empty;
    string _rsbyRegNo = string.Empty;
    string _esicRegNo = string.Empty;
    string _cghsRegNo = string.Empty;
    string _totalBedStrength = string.Empty;
    string _inPatientBeds = string.Empty;
    string _generalWardBeds = string.Empty;

    string _hospEmpanelReason = string.Empty;
    string _hospEmpanelRemarks = string.Empty;
    string _hospEmpanelDocument = string.Empty;

    string _empanelRefNo = string.Empty;

    #endregion

    #region PROPERTIES
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string ENTITYTYPE
    {
        get { return _ENTITYTYPE; }
        set { _ENTITYTYPE = value; }
    }
    public string SUBENTITYTYPE
    {
        get { return _SUBENTITYTYPE; }
        set { _SUBENTITYTYPE = value; }
    }
    public string ENTITYNAME
    {
        get { return _ENTITYNAME; }
        set { _ENTITYNAME = value; }
    }
    public string ADDRESS
    {
        get { return _ADDRESS; }
        set { _ADDRESS = value; }
    }
    public string LOC
    {
        get { return _LOC; }
        set { _LOC = value; }
    }
    public float PINCODE
    {
        get { return _PINCODE; }
        set { _PINCODE = value; }
    }
    public string STATE
    {
        get { return _STATE; }
        set { _STATE = value; }
    }
    public string COUNTRY
    {
        get { return _COUNTRY; }
        set { _COUNTRY = value; }
    }
    public string PHONE1
    {
        get { return _PHONE1; }
        set { _PHONE1 = value; }
    }
    public string PHONE2
    {
        get { return _PHONE2; }
        set { _PHONE2 = value; }
    }
    public string MOBILE
    {
        get { return _MOBILE; }
        set { _MOBILE = value; }
    }
    public string FAX
    {
        get { return _FAX; }
        set { _FAX = value; }
    }
    public string EMAIL
    {
        get { return _EMAIL; }
        set { _EMAIL = value; }
    }
    public string WEBADDRESS
    {
        get { return _WEBADDRESS; }
        set { _WEBADDRESS = value; }
    }
    public string ENTITYCREATEDBY
    {
        get { return _ENTITYCREATEDBY; }
        set { _ENTITYCREATEDBY = value; }
    }
    public string ISSMS
    {
        get { return _ISSMS; }
        set { _ISSMS = value; }
    }
    public string Industry
    {
        get { return _Industry; }
        set { _Industry = value; }
    }
    public string SubIndustry
    {
        get { return _SubIndustry; }
        set { _SubIndustry = value; }
    }
    public string Userid
    {
        get { return _Userid; }
        set { _Userid = value; }
    }
    public string username
    {
        get { return _username; }
        set { _username = value; }
    }
    public string Password
    {
        get { return _Password; }
        set { _Password = value; }
    }
    public string userrole
    {
        get { return _userrole; }
        set { _userrole = value; }
    }
    public string Createdby
    {
        get { return _Createdby; }
        set { _Createdby = value; }
    }
    public string Creatorrole
    {
        get { return _Creatorrole; }
        set { _Creatorrole = value; }
    }
    public string SecQuestion
    {
        get { return _SecQuestion; }
        set { _SecQuestion = value; }
    }
    public string SecAnswer
    {
        get { return _SecAnswer; }
        set { _SecAnswer = value; }
    }
    public string userPhone
    {
        get { return _userPhone; }
        set { _userPhone = value; }
    }
    public string usermobile
    {
        get { return _usermobile; }
        set { _usermobile = value; }
    }
    public string userFax
    {
        get { return _userFax; }
        set { _userFax = value; }
    }
    public string userEmail
    {
        get { return _userEmail; }
        set { _userEmail = value; }
    }
    public string PANNO
    {
        get { return _PANNO; }
        set { _PANNO = value; }
    }
    public string TANNO
    {
        get { return _TANNO; }
        set { _TANNO = value; }
    }
    public string TAXREGNO
    {
        get { return _TAXREGNO; }
        set { _TAXREGNO = value; }
    }
    public string ALTCONTACTNO
    {
        get { return _ALTCONTACTNO; }
        set { _ALTCONTACTNO = value; }
    }
    public string ALTEMAILID
    {
        get { return _ALTEMAILID; }
        set { _ALTEMAILID = value; }
    }
    public string ALTADDRESS
    {
        get { return _ALTADDRESS; }
        set { _ALTADDRESS = value; }
    }
    public string CREATORID
    {
        get { return _CREATORID; }
        set { _CREATORID = value; }
    }
    public DateTime DOB
    {
        get { return _DOB; }
        set { _DOB = value; }
    }
    public string CITY
    {
        get { return _CITY; }
        set { _CITY = value; }
    }

    public string OWNERTYPE
    {
        get { return _OWNERTYPE; }
        set { _OWNERTYPE = value; }
    }

    public string ENTITYSTATUS
    {
        get { return _ENTITYSTATUS; }
        set { _ENTITYSTATUS = value; }
    }
    public string SERVICETYPE
    {
        get { return _ServiceType; }
        set { _ServiceType = value; }
    }
    public string DEPARTMENT
    {
        get { return _Department; }
        set { _Department = value; }
    }
    public string BLOCK
    {
        get { return _Block; }
        set { _Block = value; }
    }
    public string DISTRICT
    {
        get { return _District; }
        set { _District = value; }
    }
    public string GROUPID
    {
        get { return _groupId; }
        set { _groupId = value; }
    }
    public string ninID
    {
        get { return _ninId; }
        set { _ninId = value; }
    }

    public string Latitude
    {
        get { return _Latitude; }
        set { _Latitude = value; }
    }

    public string Longitude
    {
        get { return _Longitude; }
        set { _Longitude = value; }
    }

    public string hospDistrictCode
    {
        get { return _hospDistrictCode; }
        set { _hospDistrictCode = value; }
    }

    public string hospStatus
    {
        get { return _hospStatus; }
        set { _hospStatus = value; }
    }

    public string hospEmpnlDate
    {
        get { return _hospEmpnlDate; }
        set { _hospEmpnlDate = value; }
    }

    public string hospStatusUpdtDate
    {
        get { return _hospStatusUpdtDate; }
        set { _hospStatusUpdtDate = value; }
    }

    public string hospBlockUlbCode
    {
        get { return _hospBlockUlbCode; }
        set { _hospBlockUlbCode = value; }
    }

    public string hospVillageCode
    {
        get { return _hospVillageCode; }
        set { _hospVillageCode = value; }
    }

    public string hospSpecialityType
    {
        get { return _hospSpecialityType; }
        set { _hospSpecialityType = value; }
    }

    public string hospEstablishmentYear
    {
        get { return _hospEstablishmentYear; }
        set { _hospEstablishmentYear = value; }
    }

    public string hospSubType
    {
        get { return _hospSubType; }
        set { _hospSubType = value; }
    }

    public string pancardHolderName
    {
        get { return _pancardHolderName; }
        set { _pancardHolderName = value; }
    }

    public string hospLegalEntityName
    {
        get { return _hospLegalEntityName; }
        set { _hospLegalEntityName = value; }
    }

    public string hospLegalEntityRegNo
    {
        get { return _hospLegalEntityRegNo; }
        set { _hospLegalEntityRegNo = value; }
    }

    public string hospLegalEntityRegDate
    {
        get { return _hospLegalEntityRegDate; }
        set { _hospLegalEntityRegDate = value; }
    }

    public string hospHeadName
    {
        get { return _hospHeadName; }
        set { _hospHeadName = value; }
    }

    public string hospHeadIdProofNo
    {
        get { return _hospHeadIdProofNo; }
        set { _hospHeadIdProofNo = value; }
    }

    public string hospHeadContactNo
    {
        get { return _hospHeadContactNo; }
        set { _hospHeadContactNo = value; }
    }

    public string hospHeadEmail
    {
        get { return _hospHeadEmail; }
        set { _hospHeadEmail = value; }
    }

    public string hospSpocName
    {
        get { return _hospSpocName; }
        set { _hospSpocName = value; }
    }

    public string hospSpocIdProofNo
    {
        get { return _hospSpocIdProofNo; }
        set { _hospSpocIdProofNo = value; }
    }

    public string hospSpocContactNo
    {
        get { return _hospSpocContactNo; }
        set { _hospSpocContactNo = value; }
    }

    public string hospSpocEmail
    {
        get { return _hospSpocEmail; }
        set { _hospSpocEmail = value; }
    }

    public string nabhAccrediationNo
    {
        get { return _nabhAccrediationNo; }
        set { _nabhAccrediationNo = value; }
    }

    public string nabhAccrediationValidUpto
    {
        get { return _nabhAccrediationValidUpto; }
        set { _nabhAccrediationValidUpto = value; }
    }

    public string rsbyRegNo
    {
        get { return _rsbyRegNo; }
        set { _rsbyRegNo = value; }
    }

    public string esicRegNo
    {
        get { return _esicRegNo; }
        set { _esicRegNo = value; }
    }

    public string cghsRegNo
    {
        get { return _cghsRegNo; }
        set { _cghsRegNo = value; }
    }

    public string totalBedStrength
    {
        get { return _totalBedStrength; }
        set { _totalBedStrength = value; }
    }

    public string inPatientBeds
    {
        get { return _inPatientBeds; }
        set { _inPatientBeds = value; }
    }

    public string generalWardBeds
    {
        get { return _generalWardBeds; }
        set { _generalWardBeds = value; }
    }
    public string hospEmpanelReason
    {
        get { return _hospEmpanelReason; }
        set { _hospEmpanelReason = value; }
    }
    public string hospEmpanelRemarks
    {
        get { return _hospEmpanelRemarks; }
        set { _hospEmpanelRemarks = value; }
    }
    public string hospEmpanelDocument
    {
        get { return _hospEmpanelDocument; }
        set { _hospEmpanelDocument = value; }
    }

    public string EmpanelRefNo
    {
        get { return _empanelRefNo; }
        set { _empanelRefNo = value; }
    }
    #endregion Properties
}

public class ValidationTypeDetails
{
    public string REFNO { get; set; }
    public int HID { get; set; }
    public string Remarks_Provider { get; set; }
    public string Remarks_Payer { get; set; }
    public int validationcode{get;set;}
}
public class HospitalEmpRequest
{
    public ValidationTypeDetails validationTypeDetails { get; set; }
    public string ReffNo { get; set; }
    public string strHid { get; set; }
    public string Status { get; set; }
    public string Remark { get; set; }
    public string UpdatedBy { get; set; }
    public string FileName { get; set; }
}
public class EmpanelSpecialityDetails
{
    public string REFNO { get; set; }
    public int HID{ get; set; }
    public int SPECIALITY_ID { get; set; } 
    public int AVAILABLE { get; set; }
    public int AVAILABE_CAMP { get; set; }
    public int ANESTHETIST_24BY7 { get; set; } 
    public int OT { get; set; } 
    public int STERILLITY { get; set; }
    public int  TOTAL_BEDS { get; set; }
    public int ICU_BEDS { get; set; }
    public int NO_BEDS_POST_OP_FACILITY { get; set; }
    public int NO_BEDS_STEP_DOWN_FACILITY { get; set; }
    public string EQUIPMENT_IN_THEATRES { get; set; }
}

public class SpecialityDetails
{
    public EmpanelSpecialityDetails empanelSpecialityDetails { get; set; }
    public string ReffNo { get; set; }
    public string strHid { get; set; }
}

public class EmpanelProviderFunctioneries
{
    public string RefNo { get; set; }
    public string HID { get; set; }
    public string Functionery_Type_id { get; set; }
    public string Functionary { get; set; }
    public string Mobile { get; set; }
    public string Email { get; set; }
    public string Fax { get; set; }
    public string CreatedBy { get; set; }
}
public class ProviderFunctionaries
{
    public EmpanelProviderFunctioneries empanelProvider { get; set; }
    public string RefNo { get; set; }
    public string HID { get; set; }
}
public class EmpanelAccountCertificate
{
    public string RefNo { get; set; }
    public string HID { get; set; }
    public string AccCerTypeId { get; set; }
    public string EffectiveDate { get; set; }
    public string UploadFile { get; set; }
    public string CreatedBy { get; set; }
    public string CreatedOn { get; set; }
}
public class MedicalCareEstablishmentRegistrationDetails
{
    public HospitalEmpanelmentDataBO_v1 hospitalEmpanelmentDataBO { get; set; }
    //public EmpanelAccountCertificate empanelAccount { get; set; }
    public List<EmpanelAccountCertificate> empanelAccountList { get; set; } 

}
public class EmpanelPastPerformance
{
    public int SpecialityId { get; set; }
    public int NoCasesCurrentYear { get; set; }
    public int NoCasesPreviousYear { get; set; }
    public int NoCases2YearInPast { get; set; }
    public int OverallPerBedOccupSpecWise { get; set; }
}
public class ProviderPastPerformance
{
    public HospitalEmpanelmentDataBO_v1 hospitalEmpanelmentDataBO { get; set; }
    public EmpanelPastPerformance pastPerformance { get; set; }
}
public class HospEmpanelOtherStaffDetailsBO
{
    #region CONSTRUCOR
    public HospEmpanelOtherStaffDetailsBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _DEPARTMENTID = string.Empty;
    private double _STAFFID = 0;

    private string _STAFF_NAME = string.Empty;
    private string _JOB_ROLE = string.Empty;
    private string _QUALIFICATION = string.Empty;
    private int _EXPERIENCE = 0;

    private string _CONTRACT_TYPE = string.Empty;
    private string _MOBILE_NO = string.Empty;
    private string _REMARKS = string.Empty;
    private string _CREATED_BY = string.Empty;

    private string _CREATED_ON = string.Empty;

    #endregion

    #region PUBLIC PROPERTIES
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public long HID
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public string DEPARTMENTID
    {
        get { return _DEPARTMENTID; }
        set { _DEPARTMENTID = value; }
    }
    public double STAFFID
    {
        get { return _STAFFID; }
        set { _STAFFID = value; }
    }

    public string STAFF_NAME
    {
        get { return _STAFF_NAME; }
        set { _STAFF_NAME = value; }
    }
    public string JOB_ROLE
    {
        get { return _JOB_ROLE; }
        set { _JOB_ROLE = value; }
    }
    public string QUALIFICATION
    {
        get { return _QUALIFICATION; }
        set { _QUALIFICATION = value; }
    }
    public int EXPERIENCE
    {
        get { return _EXPERIENCE; }
        set { _EXPERIENCE = value; }
    }

    public string CONTRACT_TYPE
    {
        get { return _CONTRACT_TYPE; }
        set { _CONTRACT_TYPE = value; }
    }
    public string MOBILE_NO
    {
        get { return _MOBILE_NO; }
        set { _MOBILE_NO = value; }
    }
    public string REMARKS
    {
        get { return _REMARKS; }
        set { _REMARKS = value; }
    }
    public string CREATED_BY
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }

    public string CREATED_ON
    {
        get { return _CREATED_ON; }
        set { _CREATED_ON = value; }
    }
    public string HidFlag { get; set; }
    #endregion
}
public class SpecilistDetails
{
    public int Specilaity_ID { get; set; }
    public string Specilist_Name { get; set;}
    public string Registration_No { get; set; }
    public string Qualification { get; set; }
    public int Experience { get; set; }
    public int NoOfCaseHandled { get; set; }
    public string ContractType { get; set; }
    public string MobileNo { get; set; }
}
public class NewHistoryDetails
{
    public EmpanelAccountCertificate empanelAccountCertificate { get; set; }
    public EmpanelProviderFunctioneries providerFunctionaries { get; set; }
    public EmpanelSpecialityDetails specialityDetails { get; set; }
    public Categories categories { get; set; }
    public Critical_Facilities_Details critical_Facilities_ { get; set; }
    public Equipment_Details equipment_Details { get; set; }
    public EmpanelPastPerformance providerPastPerformance { get; set; }
    public SpecilistDetails specilistDetails { get; set; }
    public HospEmpanelOtherStaffDetailsBO OtherStaffDetails { get; set; }
    public HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO { get; set; }
    public HospitalSpecialistInfo specialistInfo { get; set; }
    public HospEmpanelRehabBO RehabBO { get; set; }
    public HospEmpanelRehab1BO Rehab1BO { get; set; }
    public HospEmpanelRehab2BO Rehab2BO { get; set; }
    public HospEmpanelRehab3BO Rehab3BO { get; set; }
    public GeneralInfrastructureInfo objGeneralInfrastructureData { get; set; }
    public EmpanelCriterion objEmpanelCriterionData { get; set; }
    public DataTable DtTableMed { get; set; }
    public DataTable DtTableFunct { get; set; }
    public DataTable DtTableSpec { get; set; }
    public DataTable DtCategories { get; set; }
    public DataTable DtCritical { get; set; }
    public DataTable DtEquipment { get; set; }
    public DataTable DtTablePast { get; set; }
    public DataTable DtSpecialists { get; set; }
    public DataTable DtOtStaff { get; set; }
}
public class UpdateRegistrationStatus
{
    public string Refno { get; set; }
    public string Action { get; set; }
    public string Remarks { get; set; }
    public string UserId { get; set; }
}

public class UpdateVerificationStatus
{
    public string Refno { get; set; }
    public string isVerified { get; set; }
    public string Status { get; set; }
    public string Remarks { get; set; }
    public string userRole { get; set; }
    public string userid { get; set; }
}

public class UpdateTDS_Percent
{
    public string Refno { get; set; }
    public decimal TDS_Percent { get; set; }
}
public class CreateHospitalEmpanelmentHistory
{
    public string Refno { get; set; }
    public string hid { get; set; }
}

public class UpdateIncentiveScoring
{
    public string Refno { get; set; }
    public string Categoryname { get; set; }
    public decimal IncentivePercentage { get; set; }
    public int Revovling_Fund { get; set; }
    public string Hospital_Type { get; set; }
    public string Userid { get; set; }
}

public class UpdateMOUDetails
{
    public string Refno { get; set; }
    public int Hid { get; set; }
    public string Mou_Start_Date { get; set; }
    public string Mou_End_Date { get; set; }
    public string Mou_Certificate_File { get; set; }
    public string Mou_Remarks { get; set; }
    public string Mou_PayerCode { get; set; }
    public string Mou_ProviderCode { get; set; }

}

public class SpecialistCriteriaInfo
{
    public List<CriteriaAndProcedure> lstCriteria { get; set; }
    public string RefNo { get; set; }
    public string HID { get; set; }
    public string SpecialityID { get; set; }
}
public class SpecialistUnitInfo
{
    public List<UnitsAndIcu> lstUnits { get; set; }
    public string RefNo { get; set; }
    public string HID { get; set; }
    public string SpecialityID { get; set; }
}
public class SpecialistProcedureInfo
{
    public List<CriteriaAndProcedure> lstProc { get; set; }
    public string RefNo { get; set; }
    public string HID { get; set; }
    public string SpecialityID { get; set; }
}
public class SpecialistICUInfo
{
    public List<UnitsAndIcu> lstICU { get; set; }
    public string RefNo { get; set; }
    public string HID { get; set; }
    public string SpecialityID { get; set; }
}