using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{

    public class PreauthDraft
    {
        #region PRIVATE VARIABLE
        string _Refno = string.Empty;
        string _HospCode = string.Empty;
        string _TpaCode = string.Empty;
        string _CurrentStatus = string.Empty;
        string _PatientName = string.Empty;
        Int64 _Age = 0;
        string _AgeTime = string.Empty;
        string _DOB = string.Empty;
        string _Gender = string.Empty;
        string _FamilyHeadName = string.Empty;
        string _PayerZone = string.Empty;
        string _FamilyType = string.Empty;
        string _FamilyCardType = string.Empty;
        string _FamilyCardNo = string.Empty;
        string _Caste = string.Empty;
        string _RelationWithHead = string.Empty;
        string _CardIssueDate = string.Empty;
        string _DateReportingNwh = string.Empty;
        string _MaritalStatus = string.Empty;
        bool _IsChild = false;
        string _Mobile = string.Empty;
        string _Email = string.Empty;
        string _PrTpaId = string.Empty;
        string _PatientIpNo = string.Empty;
        string _Address = string.Empty;
        string _PatientVillage = string.Empty;
        string _PatientDistrict = string.Empty;
        string _PatientState = string.Empty;
        string _PatientCountry = string.Empty;
        string _PatientTaluk = string.Empty;
        string _Pincode = string.Empty;
        string _InsuranceCompCode = string.Empty;
        string _ReferalType = string.Empty;
        string _DateOfReferal = string.Empty;
        string _ReferalId = string.Empty;
        string _ReferrerRemarks = string.Empty;
        string _UPloadfile1 = string.Empty;
        string _UPloadfile2 = string.Empty;
        string _UPloadfile1Remarks = string.Empty;
        string _UPloadfile2Remarks = string.Empty;
        string _submitDate = string.Empty;
        string _createdBy = string.Empty;

        //Added By Nithya on 22-04-2014: Health camp
        string _AttendeeName = string.Empty;
        string _AttendeeVilage = string.Empty;
        string _AttendeeHosp = string.Empty;
        int _AttendeeID;
        int _EnrolmentType = 0; //Added by Nithya on 19/11/2014 - enrolment type
                                //Added by Karthick Aadhar Card No on 19/01/2015
        string _AadharCardNo = string.Empty;
        int _IsAadharValidated = 0;
        string _AadharSeeding = string.Empty;
        int _PmjayFlag = 0; //Added by Nithya on 27/12/2018
                            //End
        string _Refnoprefix = string.Empty;
        string _Babyname = string.Empty;
        double _Babyage = 0;
        string _Babyagetype = string.Empty;
        bool _Isdaycare = false;
        bool _Isoffline = false;
        #endregion

        #region PROPERTIES
        public string REFNO
        {
            get { return _Refno; }
            set { _Refno = value; }
        }
        public string HOSPCODE
        {
            get { return _HospCode; }
            set { _HospCode = value; }
        }
        public string TPACODE
        {
            get { return _TpaCode; }
            set { _TpaCode = value; }
        }
        public string CURRENTSTATUS
        {
            get { return _CurrentStatus; }
            set { _CurrentStatus = value; }
        }
        public string PATIENTNAME
        {
            get { return _PatientName; }
            set { _PatientName = value; }
        }
        public Int64 AGE
        {
            get { return _Age; }
            set { _Age = value; }
        }
        public string AGETIME
        {
            get { return _AgeTime; }
            set { _AgeTime = value; }
        }
        public string DOB
        {
            get { return _DOB; }
            set { _DOB = value; }
        }
        public string GENDER
        {
            get { return _Gender; }
            set { _Gender = value; }
        }
        public string FAMILYHEADNAME
        {
            get { return _FamilyHeadName; }
            set { _FamilyHeadName = value; }
        }
        public string PAYERZONE
        {
            get { return _PayerZone; }
            set { _PayerZone = value; }
        }
        public string FAMILYTYPE
        {
            get { return _FamilyType; }
            set { _FamilyType = value; }
        }
        public string FAMILYCARDTYPE
        {
            get { return _FamilyCardType; }
            set { _FamilyCardType = value; }
        }
        public string FAMILYCARDNO
        {
            get { return _FamilyCardNo; }
            set { _FamilyCardNo = value; }
        }
        public string CASTE
        {
            get { return _Caste; }
            set { _Caste = value; }
        }
        public string RELATIONWITHHEAD
        {
            get { return _RelationWithHead; }
            set { _RelationWithHead = value; }
        }
        public string CARDISSUEDATE
        {
            get { return _CardIssueDate; }
            set { _CardIssueDate = value; }
        }
        public string DATEREPORTINGNWH
        {
            get { return _DateReportingNwh; }
            set { _DateReportingNwh = value; }
        }
        public string MARITALSTATUS
        {
            get { return _MaritalStatus; }
            set { _MaritalStatus = value; }
        }
        public bool ISCHILD
        {
            get { return _IsChild; }
            set { _IsChild = value; }
        }
        public string MOBILE
        {
            get { return _Mobile; }
            set { _Mobile = value; }
        }
        public string EMAIL
        {
            get { return _Email; }
            set { _Email = value; }
        }
        public string PRTPAID
        {
            get { return _PrTpaId; }
            set { _PrTpaId = value; }
        }
        public string PATIENTIPNO
        {
            get { return _PatientIpNo; }
            set { _PatientIpNo = value; }
        }
        public string ADDRESS
        {
            get { return _Address; }
            set { _Address = value; }
        }
        public string PATIENTVILLAGE
        {
            get { return _PatientVillage; }
            set { _PatientVillage = value; }
        }
        public string PATIENTTALUK
        {
            get { return _PatientTaluk; }
            set { _PatientTaluk = value; }
        }
        public string PATIENTDISTRICT
        {
            get { return _PatientDistrict; }
            set { _PatientDistrict = value; }
        }
        public string PATIENTSTATE
        {
            get { return _PatientState; }
            set { _PatientState = value; }
        }
        public string PATIENTCOUNTRY
        {
            get { return _PatientCountry; }
            set { _PatientCountry = value; }
        }
        public string PINCODE
        {
            get { return _Pincode; }
            set { _Pincode = value; }
        }
        public string INSURANCECOMPCODE
        {
            get { return _InsuranceCompCode; }
            set { _InsuranceCompCode = value; }
        }
        public string REFERALTYPE
        {
            get { return _ReferalType; }
            set { _ReferalType = value; }
        }
        public string DATEOFREFERAL
        {
            get { return _DateOfReferal; }
            set { _DateOfReferal = value; }
        }
        public string REFERALID
        {
            get { return _ReferalId; }
            set { _ReferalId = value; }
        }
        public string REFERRERREMARKS
        {
            get { return _ReferrerRemarks; }
            set { _ReferrerRemarks = value; }
        }
        public string UPLOADFILE1
        {
            get { return _UPloadfile1; }
            set { _UPloadfile1 = value; }
        }
        public string UPLOADFILE2
        {
            get { return _UPloadfile2; }
            set { _UPloadfile2 = value; }
        }
        public string UPLOADFILE1REMARKS
        {
            get { return _UPloadfile1Remarks; }
            set { _UPloadfile1Remarks = value; }
        }
        public string UPLOADFILE2REMARKS
        {
            get { return _UPloadfile2Remarks; }
            set { _UPloadfile2Remarks = value; }
        }
        public string SUBMITDATE
        {
            get { return _submitDate; }
            set { _submitDate = value; }
        }
        public string CREATEDBY
        {
            get { return _createdBy; }
            set { _createdBy = value; }
        }

        //Added by Karthick Aadhar Card No on 19/01/2015
        public string AADHARCARDNO
        {
            get { return _AadharCardNo; }
            set { _AadharCardNo = value; }
        }
        //Added By Nithya on 22-04-2014: Health camp
        public string ATTENDEENAME
        {
            get { return _AttendeeName; }
            set { _AttendeeName = value; }
        }

        public string ATTENDEEVILAGE
        {
            get { return _AttendeeVilage; }
            set { _AttendeeVilage = value; }
        }

        public int ATTENDEEID
        {
            get { return _AttendeeID; }
            set { _AttendeeID = value; }
        }

        public string ATTENDEEHOSP
        {
            get { return _AttendeeHosp; }
            set { _AttendeeHosp = value; }
        }

        public int ENROLMENTTYPE
        {
            get { return _EnrolmentType; }
            set { _EnrolmentType = value; }
        }

        public int IsAadharValidated
        {
            get { return _IsAadharValidated; }
            set { _IsAadharValidated = value; }
        }
        public string AADHAARSEEDING
        {
            get { return _AadharSeeding; }
            set { _AadharSeeding = value; }
        }
        public int PMJAYFLAG
        {
            get { return _PmjayFlag; }
            set { _PmjayFlag = value; }
        }

        public string RefnoPrefix
        {
            get { return _Refnoprefix; }
            set { _Refnoprefix = value; }
        }

        public string BABYNAME
        {
            get { return _Babyname; }
            set { _Babyname = value; }
        }
        public double BABYAGE
        {
            get { return _Babyage; }
            set { _Babyage = value; }
        }
        public string BABYAGETYPE
        {
            get { return _Babyagetype; }
            set { _Babyagetype = value; }
        }
        public bool ISDAYCARE
        {
            get { return _Isdaycare; }
            set { _Isdaycare = value; }
        }
        public bool ISOFFLINE
        {
            get { return _Isoffline; }
            set { _Isoffline = value; }
        }
        //End
        #endregion
    }
    public class BrowserInfo
    {
        #region CONSTRUCTOR
        public BrowserInfo()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region PRIVATE VARIABLE
        String _REFNO = String.Empty;
        String _FILE1 = String.Empty;
        String _FILE2 = String.Empty;
        String _FILE3 = String.Empty;
        String _FILE4 = String.Empty;
        String _FILE5 = String.Empty;
        String _FILE6 = String.Empty;
        String _FILE7 = String.Empty;
        String _FILE8 = String.Empty;
        String _FILE9 = String.Empty;
        String _FILE10 = String.Empty;
        String _FILE11 = String.Empty;
        String _FILE12 = String.Empty;
        String _FILE13 = String.Empty;
        String _FILE14 = String.Empty;
        String _FILE15 = String.Empty;
        String _FILE16 = String.Empty;
        String _FILE17 = String.Empty;
        String _FILE18 = String.Empty;
        String _FILE19 = String.Empty;
        String _FILE20 = String.Empty;

        String _FILE21 = String.Empty;
        String _FILE22 = String.Empty;
        String _FILE23 = String.Empty;
        String _FILE24 = String.Empty;
        String _FILE25 = String.Empty; //Added by Nithya on 28/3/2014 - upload video files

        String _REMARKS1 = String.Empty;
        String _REMARKS2 = String.Empty;
        String _REMARKS3 = String.Empty;
        String _REMARKS4 = String.Empty;
        String _REMARKS5 = String.Empty;
        String _REMARKS6 = String.Empty;
        String _REMARKS7 = String.Empty;
        String _REMARKS8 = String.Empty;
        String _REMARKS9 = String.Empty;
        String _REMARKS10 = String.Empty;
        String _REMARKS11 = String.Empty;
        String _REMARKS12 = String.Empty;
        String _REMARKS13 = String.Empty;
        String _REMARKS14 = String.Empty;
        String _REMARKS15 = String.Empty;
        String _REMARKS16 = String.Empty;
        String _REMARKS17 = String.Empty;
        String _REMARKS18 = String.Empty;
        String _REMARKS19 = String.Empty;
        String _REMARKS20 = String.Empty;

        String _REMARKS21 = String.Empty;
        String _REMARKS22 = String.Empty;
        String _REMARKS23 = String.Empty;
        String _REMARKS24 = String.Empty;
        String _REMARKS25 = String.Empty; //Added by Nithya on 28/3/2014 - upload video files
        string _HISTORYID = string.Empty;
        #endregion

        #region PROPERTY
        public string REFNO
        {
            get { return _REFNO; }
            set { _REFNO = value; }
        }

        public string FILE1
        {
            get { return _FILE1; }
            set { _FILE1 = value; }
        }

        public string FILE2
        {
            get { return _FILE2; }
            set { _FILE2 = value; }
        }

        public string FILE3
        {
            get { return _FILE3; }
            set { _FILE3 = value; }
        }

        public string FILE4
        {
            get { return _FILE4; }
            set { _FILE4 = value; }
        }

        public string FILE5
        {
            get { return _FILE5; }
            set { _FILE5 = value; }
        }

        public string FILE6
        {
            get { return _FILE6; }
            set { _FILE6 = value; }
        }

        public string FILE7
        {
            get { return _FILE7; }
            set { _FILE7 = value; }
        }

        public string FILE8
        {
            get { return _FILE8; }
            set { _FILE8 = value; }
        }

        public string FILE9
        {
            get { return _FILE9; }
            set { _FILE9 = value; }
        }

        public string FILE10
        {
            get { return _FILE10; }
            set { _FILE10 = value; }
        }

        public string FILE11
        {
            get { return _FILE11; }
            set { _FILE11 = value; }
        }

        public string FILE12
        {
            get { return _FILE12; }
            set { _FILE12 = value; }
        }

        public string FILE13
        {
            get { return _FILE13; }
            set { _FILE13 = value; }
        }

        public string FILE14
        {
            get { return _FILE14; }
            set { _FILE14 = value; }
        }

        public string FILE15
        {
            get { return _FILE15; }
            set { _FILE15 = value; }
        }

        public string FILE16
        {
            get { return _FILE16; }
            set { _FILE16 = value; }
        }

        public string FILE17
        {
            get { return _FILE17; }
            set { _FILE17 = value; }
        }

        public string FILE18
        {
            get { return _FILE18; }
            set { _FILE18 = value; }
        }

        public string FILE19
        {
            get { return _FILE19; }
            set { _FILE19 = value; }
        }

        public string FILE20
        {
            get { return _FILE20; }
            set { _FILE20 = value; }
        }
        public string FILE21
        {
            get { return _FILE21; }
            set { _FILE21 = value; }
        }
        public string FILE22
        {
            get { return _FILE22; }
            set { _FILE22 = value; }
        }
        public string FILE23
        {
            get { return _FILE23; }
            set { _FILE23 = value; }
        }
        public string FILE24
        {
            get { return _FILE24; }
            set { _FILE24 = value; }
        }
        public string FILE25
        {
            get { return _FILE25; }
            set { _FILE25 = value; }
        }

        public string REMARKS1
        {
            get { return _REMARKS1; }
            set { _REMARKS1 = value; }
        }

        public string REMARKS2
        {
            get { return _REMARKS2; }
            set { _REMARKS2 = value; }
        }

        public string REMARKS3
        {
            get { return _REMARKS3; }
            set { _REMARKS3 = value; }
        }

        public string REMARKS4
        {
            get { return _REMARKS4; }
            set { _REMARKS4 = value; }
        }

        public string REMARKS5
        {
            get { return _REMARKS5; }
            set { _REMARKS5 = value; }
        }

        public string REMARKS6
        {
            get { return _REMARKS6; }
            set { _REMARKS6 = value; }
        }

        public string REMARKS7
        {
            get { return _REMARKS7; }
            set { _REMARKS7 = value; }
        }

        public string REMARKS8
        {
            get { return _REMARKS8; }
            set { _REMARKS8 = value; }
        }

        public string REMARKS9
        {
            get { return _REMARKS9; }
            set { _REMARKS9 = value; }
        }

        public string REMARKS10
        {
            get { return _REMARKS10; }
            set { _REMARKS10 = value; }
        }

        public string REMARKS11
        {
            get { return _REMARKS11; }
            set { _REMARKS11 = value; }
        }

        public string REMARKS12
        {
            get { return _REMARKS12; }
            set { _REMARKS12 = value; }
        }

        public string REMARKS13
        {
            get { return _REMARKS13; }
            set { _REMARKS13 = value; }
        }

        public string REMARKS14
        {
            get { return _REMARKS14; }
            set { _REMARKS14 = value; }
        }

        public string REMARKS15
        {
            get { return _REMARKS15; }
            set { _REMARKS15 = value; }
        }

        public string REMARKS16
        {
            get { return _REMARKS16; }
            set { _REMARKS16 = value; }
        }

        public string REMARKS17
        {
            get { return _REMARKS17; }
            set { _REMARKS17 = value; }
        }

        public string REMARKS18
        {
            get { return _REMARKS18; }
            set { _REMARKS18 = value; }
        }

        public string REMARKS19
        {
            get { return _REMARKS19; }
            set { _REMARKS19 = value; }
        }

        public string REMARKS20
        {
            get { return _REMARKS20; }
            set { _REMARKS20 = value; }
        }

        public string REMARKS21
        {
            get { return _REMARKS21; }
            set { _REMARKS21 = value; }
        }
        public string REMARKS22
        {
            get { return _REMARKS22; }
            set { _REMARKS22 = value; }
        }
        public string REMARKS23
        {
            get { return _REMARKS23; }
            set { _REMARKS23 = value; }
        }
        public string REMARKS24
        {
            get { return _REMARKS24; }
            set { _REMARKS24 = value; }
        }
        public string REMARKS25
        {
            get { return _REMARKS25; }
            set { _REMARKS25 = value; }
        }
        public string HistoryId
        {
            get { return _HISTORYID; }
            set { _HISTORYID = value; }
        }

        #endregion
    }
    public class PatientInfoDetails
    {
        #region CONSTRUCTOR
        public PatientInfoDetails()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region PRIVATE VARIABLE
        String _NK48BeneficiaryRefNo = String.Empty;
        String _REFNO = String.Empty;
        String _PR_NAME = String.Empty;
        String _PR_SEX = String.Empty;
        String _PR_CORP = String.Empty;
        String _PR_CORPID = String.Empty;
        String _PR_TPA = String.Empty;
        String _PR_TPAID = String.Empty;
        String _PR_MOBILE = String.Empty;
        String _PR_POLTYPE = String.Empty;
        String _PR_POLNO = String.Empty;
        String _USERID = String.Empty;
        String _DATETIME1 = String.Empty;
        String _PR_ADD = String.Empty;
        String _PR_MAILID = String.Empty;
        String _EMPLOYEENAME = String.Empty;
        String _RELATION = String.Empty;
        String _TPACODE = String.Empty;
        String _PR_AGE = String.Empty;
        String _CITY = String.Empty;
        String _COUNTRY = String.Empty;
        String _POSTCODE = String.Empty;
        String _MAILSTATUS = String.Empty;
        String _LASTPOSTEDBY = String.Empty;
        String _TPAZONE = String.Empty;
        String _PR_INSCOMP = String.Empty;
        String _TOKEN_VAL = String.Empty;
        String _DATETIME_NEW = String.Empty;
        String _DATE_REPORTING_NWH = String.Empty;
        String _MARITAL_STATUS = String.Empty;
        String _IS_CHILD = String.Empty;
        String _DATE_OF_BIRTH = String.Empty;
        String _REFERAL_TYPE = String.Empty;
        String _DATE_OF_REFERAL = String.Empty;
        String _REFERRER_REMARKS = String.Empty;
        String _REFERRER_ID = String.Empty;
        int _EnrolmentType = 0; //Added by Nithya on 19/11/2014 - enrolment type
                                //Added by Karthick Aadhar Card No on 19/01/2015
        string _AadharCardNo = string.Empty;
        string _AadharSeeding = string.Empty;
        int _PmjayFlag = 0; //Added by Nithya on 27/12/2018
        String _trnEventDate = String.Empty;
        String _PREAUTHSTATUS = String.Empty;
        String _HOSPCODE = String.Empty;
        String _CLAIMSTATUS = String.Empty;
        float _APPAMOUNT = 0;
        float _TOTALAPPAMOUNT = 0;

        #endregion

        #region PROPERTY
        public string NK48BeneficiaryRefNo
        {
            get { return _NK48BeneficiaryRefNo; }
            set { _NK48BeneficiaryRefNo = value; }
        }

        public string REFNO
        {
            get { return _REFNO; }
            set { _REFNO = value; }
        }

        public string PR_NAME
        {
            get { return _PR_NAME; }
            set { _PR_NAME = value; }
        }

        public string PR_SEX
        {
            get { return _PR_SEX; }
            set { _PR_SEX = value; }
        }

        public string PR_CORP
        {
            get { return _PR_CORP; }
            set { _PR_CORP = value; }
        }

        public string PR_CORPID
        {
            get { return _PR_CORPID; }
            set { _PR_CORPID = value; }
        }

        public string PR_TPA
        {
            get { return _PR_TPA; }
            set { _PR_TPA = value; }
        }

        public string PR_TPAID
        {
            get { return _PR_TPAID; }
            set { _PR_TPAID = value; }
        }

        public string PR_MOBILE
        {
            get { return _PR_MOBILE; }
            set { _PR_MOBILE = value; }
        }

        public string PR_POLTYPE
        {
            get { return _PR_POLTYPE; }
            set { _PR_POLTYPE = value; }
        }

        public string PR_POLNO
        {
            get { return _PR_POLNO; }
            set { _PR_POLNO = value; }
        }

        public string USERID
        {
            get { return _USERID; }
            set { _USERID = value; }
        }

        public string DATETIME1
        {
            get { return _DATETIME1; }
            set { _DATETIME1 = value; }
        }

        public string PR_ADD
        {
            get { return _PR_ADD; }
            set { _PR_ADD = value; }
        }

        public string PR_MAILID
        {
            get { return _PR_MAILID; }
            set { _PR_MAILID = value; }
        }

        public string EMPLOYEENAME
        {
            get { return _EMPLOYEENAME; }
            set { _EMPLOYEENAME = value; }
        }

        public string RELATION
        {
            get { return _RELATION; }
            set { _RELATION = value; }
        }

        public string TPACODE
        {
            get { return _TPACODE; }
            set { _TPACODE = value; }
        }

        public string PR_AGE
        {
            get { return _PR_AGE; }
            set { _PR_AGE = value; }
        }

        public string CITY
        {
            get { return _CITY; }
            set { _CITY = value; }
        }

        public string COUNTRY
        {
            get { return _COUNTRY; }
            set { _COUNTRY = value; }
        }

        public string POSTCODE
        {
            get { return _POSTCODE; }
            set { _POSTCODE = value; }
        }

        public string MAILSTATUS
        {
            get { return _MAILSTATUS; }
            set { _MAILSTATUS = value; }
        }

        public string LASTPOSTEDBY
        {
            get { return _LASTPOSTEDBY; }
            set { _LASTPOSTEDBY = value; }
        }

        public string TPAZONE
        {
            get { return _TPAZONE; }
            set { _TPAZONE = value; }
        }

        public string PR_INSCOMP
        {
            get { return _PR_INSCOMP; }
            set { _PR_INSCOMP = value; }
        }

        public string TOKEN_VAL
        {
            get { return _TOKEN_VAL; }
            set { _TOKEN_VAL = value; }
        }

        public string DATETIME_NEW
        {
            get { return _DATETIME_NEW; }
            set { _DATETIME_NEW = value; }
        }

        public string DATE_REPORTING_NWH
        {
            get { return _DATE_REPORTING_NWH; }
            set { _DATE_REPORTING_NWH = value; }
        }

        public string MARITAL_STATUS
        {
            get { return _MARITAL_STATUS; }
            set { _MARITAL_STATUS = value; }
        }

        public string IS_CHILD
        {
            get { return _IS_CHILD; }
            set { _IS_CHILD = value; }
        }

        public string DATE_OF_BIRTH
        {
            get { return _DATE_OF_BIRTH; }
            set { _DATE_OF_BIRTH = value; }
        }

        public string REFERAL_TYPE
        {
            get { return _REFERAL_TYPE; }
            set { _REFERAL_TYPE = value; }
        }

        public string DATE_OF_REFERAL
        {
            get { return _DATE_OF_REFERAL; }
            set { _DATE_OF_REFERAL = value; }
        }

        public string REFERRER_REMARKS
        {
            get { return _REFERRER_REMARKS; }
            set { _REFERRER_REMARKS = value; }
        }

        public string REFERRER_ID
        {
            get { return _REFERRER_ID; }
            set { _REFERRER_ID = value; }
        }

        public int ENROLMENTTYPE
        {
            get { return _EnrolmentType; }
            set { _EnrolmentType = value; }
        }
        //Added by Karthick Aadhar Card No on 19/01/2015
        public string AADHARCARDNO
        {
            get { return _AadharCardNo; }
            set { _AadharCardNo = value; }
        }
        public string AADHAARSEEDING
        {
            get { return _AadharSeeding; }
            set { _AadharSeeding = value; }
        }
        public int PMJAYFLAG
        {
            get { return _PmjayFlag; }
            set { _PmjayFlag = value; }
        }

        public string trnEventDate
        {
            get { return _trnEventDate; }
            set { _trnEventDate = value; }
        }

        public string PREAUTHSTATUS
        {
            get { return _PREAUTHSTATUS; }
            set { _PREAUTHSTATUS = value; }
        }
        public string HOSPCODE
        {
            get { return _HOSPCODE; }
            set { _HOSPCODE = value; }
        }
        public string CLAIMSTATUS
        {
            get { return _CLAIMSTATUS; }
            set { _CLAIMSTATUS = value; }
        }
        public float APPAMOUNT
        {
            get { return _APPAMOUNT; }
            set { _APPAMOUNT = value; }
        }
        public float TOTALAPPAMOUNT
        {
            get { return _TOTALAPPAMOUNT; }
            set { _TOTALAPPAMOUNT = value; }
        }
        #endregion
    }
    public class HospitalDetails
    {
        #region CONSTRUCTOR
        public HospitalDetails()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region PRIVATE VARIABLE
        String _ADATE = String.Empty;
        String _DDATE = String.Empty;
        String _DURSTAY = String.Empty;
        String _ROOMTYPE = String.Empty;
        String _ROOMRENT = String.Empty;
        String _MEDICINE = String.Empty;
        String _SEREXPENCIES = String.Empty;
        String _TREATDOCTOR = String.Empty;
        String _DOCPHNNO = String.Empty;
        String _HOSPREQUEST = String.Empty;
        String _DOCFEES = String.Empty;
        String _INVCHARGES = String.Empty;
        String _OTHERS = String.Empty;
        String _TREATMENTCOST = String.Empty;
        String _TCINWORDS = String.Empty;
        String _HOSPNAME = String.Empty;
        String _CASESHEET = String.Empty;
        String _REFNO = String.Empty;
        String _PATIENTID = String.Empty;
        String _CLAIMSUBTIME = String.Empty;
        String _HOSPCLAIMREQ = String.Empty;
        String _HIST_TABLE_SIZE = String.Empty;
        String _CLAIM_HIST_TABLE_SZ = String.Empty;
        String _PACKAGE_PRO = String.Empty;
        String _PACKAGE_RATE = String.Empty;
        String _IMPLANTNAME = String.Empty;
        String _EXPECTED_DATE_SURGERY = String.Empty;
        String _COUNSELING_DOCTOR_REMARKS = String.Empty;
        int _DURATION_STAY_ICU;
        int _DURATION_STAY_ROOM;
        String _PKG_CATEGORY1 = String.Empty;
        String _DOCT_QUALIFICATION = String.Empty;
        String _CommiteAppFile = String.Empty;
        String _TREATDOCTOR_DESIGN = String.Empty;
        String _FOLLOWUPDATE = String.Empty;
        String _TREATDOCTOR2 = String.Empty;
        String _TREATDOCTOR_DESIGN2 = String.Empty;
        String _DOCREGNO2 = String.Empty;
        String _DOCPHNNO2 = String.Empty;
        String _TREATDOCTOR3 = String.Empty;
        String _TREATDOCTOR_DESIGN3 = String.Empty;
        String _DOCREGNO3 = String.Empty;
        String _DOCPHNNO3 = String.Empty;

        String _PACKAGE_PRO_NOOFSTAY = String.Empty;
        String _PACKAGE_PRO_SUB_TOTAL = String.Empty;
        String _PACKAGE_PRO_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PRO_NOOFSTAY_COUNT = String.Empty;

        #endregion

        #region PROPERTY
        public string ADATE
        {
            get { return _ADATE; }
            set { _ADATE = value; }
        }

        public string DDATE
        {
            get { return _DDATE; }
            set { _DDATE = value; }
        }

        public string DURSTAY
        {
            get { return _DURSTAY; }
            set { _DURSTAY = value; }
        }

        public string ROOMTYPE
        {
            get { return _ROOMTYPE; }
            set { _ROOMTYPE = value; }
        }

        public string ROOMRENT
        {
            get { return _ROOMRENT; }
            set { _ROOMRENT = value; }
        }

        public string MEDICINE
        {
            get { return _MEDICINE; }
            set { _MEDICINE = value; }
        }

        public string SEREXPENCIES
        {
            get { return _SEREXPENCIES; }
            set { _SEREXPENCIES = value; }
        }

        public string TREATDOCTOR
        {
            get { return _TREATDOCTOR; }
            set { _TREATDOCTOR = value; }
        }

        public string DOCPHNNO
        {
            get { return _DOCPHNNO; }
            set { _DOCPHNNO = value; }
        }

        public string HOSPREQUEST
        {
            get { return _HOSPREQUEST; }
            set { _HOSPREQUEST = value; }
        }

        public string DOCFEES
        {
            get { return _DOCFEES; }
            set { _DOCFEES = value; }
        }

        public string INVCHARGES
        {
            get { return _INVCHARGES; }
            set { _INVCHARGES = value; }
        }

        public string OTHERS
        {
            get { return _OTHERS; }
            set { _OTHERS = value; }
        }

        public string TREATMENTCOST
        {
            get { return _TREATMENTCOST; }
            set { _TREATMENTCOST = value; }
        }

        public string TCINWORDS
        {
            get { return _TCINWORDS; }
            set { _TCINWORDS = value; }
        }

        public string HOSPNAME
        {
            get { return _HOSPNAME; }
            set { _HOSPNAME = value; }
        }

        public string CASESHEET
        {
            get { return _CASESHEET; }
            set { _CASESHEET = value; }
        }

        public string REFNO
        {
            get { return _REFNO; }
            set { _REFNO = value; }
        }
        //[Key]
        public string PATIENTID
        {
            get { return _PATIENTID; }
            set { _PATIENTID = value; }
        }

        public string CLAIMSUBTIME
        {
            get { return _CLAIMSUBTIME; }
            set { _CLAIMSUBTIME = value; }
        }

        public string HOSPCLAIMREQ
        {
            get { return _HOSPCLAIMREQ; }
            set { _HOSPCLAIMREQ = value; }
        }

        public string HIST_TABLE_SIZE
        {
            get { return _HIST_TABLE_SIZE; }
            set { _HIST_TABLE_SIZE = value; }
        }

        public string CLAIM_HIST_TABLE_SZ
        {
            get { return _CLAIM_HIST_TABLE_SZ; }
            set { _CLAIM_HIST_TABLE_SZ = value; }
        }

        public string PACKAGE_PRO
        {
            get { return _PACKAGE_PRO; }
            set { _PACKAGE_PRO = value; }
        }

        public string PACKAGE_RATE
        {
            get { return _PACKAGE_RATE; }
            set { _PACKAGE_RATE = value; }
        }

        public string IMPLANTNAME
        {
            get { return _IMPLANTNAME; }
            set { _IMPLANTNAME = value; }
        }

        public string EXPECTED_DATE_SURGERY
        {
            get { return _EXPECTED_DATE_SURGERY; }
            set { _EXPECTED_DATE_SURGERY = value; }
        }

        public string COUNSELING_DOCTOR_REMARKS
        {
            get { return _COUNSELING_DOCTOR_REMARKS; }
            set { _COUNSELING_DOCTOR_REMARKS = value; }
        }

        public int DURATION_STAY_ICU
        {
            get { return _DURATION_STAY_ICU; }
            set { _DURATION_STAY_ICU = value; }
        }

        public int DURATION_STAY_ROOM
        {
            get { return _DURATION_STAY_ROOM; }
            set { _DURATION_STAY_ROOM = value; }
        }

        public string PKG_CATEGORY1
        {
            get { return _PKG_CATEGORY1; }
            set { _PKG_CATEGORY1 = value; }
        }

        public string DOCT_QUALIFICATION
        {
            get { return _DOCT_QUALIFICATION; }
            set { _DOCT_QUALIFICATION = value; }
        }

        public string CommiteAppFile
        {
            get { return _CommiteAppFile; }
            set { _CommiteAppFile = value; }
        }

        public string TREATDOCTOR_DESIGN
        {
            get { return _TREATDOCTOR_DESIGN; }
            set { _TREATDOCTOR_DESIGN = value; }
        }
        public string FOLLOWUPDATE
        {
            get { return _FOLLOWUPDATE; }
            set { _FOLLOWUPDATE = value; }
        }
        public string TREATDOCTOR2
        {
            get { return _TREATDOCTOR2; }
            set { _TREATDOCTOR2 = value; }
        }
        public string TREATDOCTOR_DESIGN2
        {
            get { return _TREATDOCTOR_DESIGN2; }
            set { _TREATDOCTOR_DESIGN2 = value; }
        }
        public string DOCREGNO2
        {
            get { return _DOCREGNO2; }
            set { _DOCREGNO2 = value; }
        }
        public string DOCPHNNO2
        {
            get { return _DOCPHNNO2; }
            set { _DOCPHNNO2 = value; }
        }

        public string TREATDOCTOR3
        {
            get { return _TREATDOCTOR3; }
            set { _TREATDOCTOR3 = value; }
        }
        public string TREATDOCTOR_DESIGN3
        {
            get { return _TREATDOCTOR_DESIGN3; }
            set { _TREATDOCTOR_DESIGN3 = value; }
        }
        public string DOCREGNO3
        {
            get { return _DOCREGNO3; }
            set { _DOCREGNO3 = value; }
        }
        public string DOCPHNNO3
        {
            get { return _DOCPHNNO3; }
            set { _DOCPHNNO3 = value; }
        }

        public string PACKAGE_PRO_NOOFSTAY
        {
            get { return _PACKAGE_PRO_NOOFSTAY; }
            set { _PACKAGE_PRO_NOOFSTAY = value; }
        }
        public string PACKAGE_PRO_SUB_TOTAL
        {
            get { return _PACKAGE_PRO_SUB_TOTAL; }
            set { _PACKAGE_PRO_SUB_TOTAL = value; }
        }

        public string PACKAGE_PRO_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PRO_NOOFSTAY_FLAG; }
            set { _PACKAGE_PRO_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PRO_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PRO_NOOFSTAY_COUNT; }
            set { _PACKAGE_PRO_NOOFSTAY_COUNT = value; }
        }
        #endregion
    }
    public class PatientMedicalDetail
    {
        #region CONSTRUCTOR
        public PatientMedicalDetail()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region PRIVATE VARIABLE    
        String _IP_OPNO = String.Empty;
        String _REFNO = String.Empty;
        String _ADAILMENT = String.Empty;
        String _DURADALIMENT = String.Empty;
        String _EARHISOFAILMENT = String.Empty;
        String _RELAVENTCLINFIND = String.Empty;
        String _ANYPREDIS = String.Empty;
        String _PDIAGNOSIS1 = String.Empty;
        String _ICD1 = String.Empty;
        String _PDIAGNOSIS2 = String.Empty;
        String _ICD2 = String.Empty;
        String _PDIAGNOSIS3 = String.Empty;
        String _ICD3 = String.Empty;
        String _PDIAGNOSIS4 = String.Empty;
        String _ICD4 = String.Empty;
        String _PDIAGNOSIS5 = String.Empty;
        String _ICD5 = String.Empty;
        String _INVESTIGATION = String.Empty;
        String _CPTCODE1 = String.Empty;
        String _INTENSIVECARE = String.Empty;
        String _CPTCODE2 = String.Empty;
        String _MEDICALMANGEMENT = String.Empty;
        String _CPTCODE3 = String.Empty;
        String _SURGICALMANAGEMENT = String.Empty;
        String _CPTCODE4 = String.Empty;
        String _PROPOSEDOTHERS = String.Empty;
        String _CPTCODE5 = String.Empty;
        String _BP = String.Empty;
        String _CSV = String.Empty;
        String _PA = String.Empty;
        String _RS = String.Empty;
        String _HYPERTENSION = String.Empty;
        String _DIABETICS = String.Empty;
        String _HEARTDISEASE = String.Empty;
        String _COPD = String.Empty;
        String _ASTHMA = String.Empty;
        String _STD = String.Empty;
        String _PREOTHERS = String.Empty;
        String _CAUSEOFINJURY = String.Empty;
        String _DATEOFINJURY = String.Empty;
        String _FIR = String.Empty;
        String _ALCOHOL_DRUGS = String.Empty;
        String _G = String.Empty;
        String _P = String.Empty;
        String _L = String.Empty;
        String _A = String.Empty;
        String _LMP = String.Empty;
        String _EDD = String.Empty;
        String _EXPECTED = String.Empty;
        String _TREATMENT_TYPE = String.Empty;
        String _TEMPERATURE = String.Empty;
        String _INJURYCATEGORY = String.Empty;
        #endregion

        #region PROPERTY
        public string IP_OPNO
        {
            get { return _IP_OPNO; }
            set { _IP_OPNO = value; }
        }

        public string REFNO
        {
            get { return _REFNO; }
            set { _REFNO = value; }
        }

        public string ADAILMENT
        {
            get { return _ADAILMENT; }
            set { _ADAILMENT = value; }
        }

        public string DURADALIMENT
        {
            get { return _DURADALIMENT; }
            set { _DURADALIMENT = value; }
        }

        public string EARHISOFAILMENT
        {
            get { return _EARHISOFAILMENT; }
            set { _EARHISOFAILMENT = value; }
        }

        public string RELAVENTCLINFIND
        {
            get { return _RELAVENTCLINFIND; }
            set { _RELAVENTCLINFIND = value; }
        }

        public string ANYPREDIS
        {
            get { return _ANYPREDIS; }
            set { _ANYPREDIS = value; }
        }

        public string PDIAGNOSIS1
        {
            get { return _PDIAGNOSIS1; }
            set { _PDIAGNOSIS1 = value; }
        }

        public string ICD1
        {
            get { return _ICD1; }
            set { _ICD1 = value; }
        }

        public string PDIAGNOSIS2
        {
            get { return _PDIAGNOSIS2; }
            set { _PDIAGNOSIS2 = value; }
        }

        public string ICD2
        {
            get { return _ICD2; }
            set { _ICD2 = value; }
        }

        public string PDIAGNOSIS3
        {
            get { return _PDIAGNOSIS3; }
            set { _PDIAGNOSIS3 = value; }
        }

        public string ICD3
        {
            get { return _ICD3; }
            set { _ICD3 = value; }
        }

        public string PDIAGNOSIS4
        {
            get { return _PDIAGNOSIS4; }
            set { _PDIAGNOSIS4 = value; }
        }

        public string ICD4
        {
            get { return _ICD4; }
            set { _ICD4 = value; }
        }

        public string PDIAGNOSIS5
        {
            get { return _PDIAGNOSIS5; }
            set { _PDIAGNOSIS5 = value; }
        }

        public string ICD5
        {
            get { return _ICD5; }
            set { _ICD5 = value; }
        }

        public string INVESTIGATION
        {
            get { return _INVESTIGATION; }
            set { _INVESTIGATION = value; }
        }

        public string CPTCODE1
        {
            get { return _CPTCODE1; }
            set { _CPTCODE1 = value; }
        }

        public string INTENSIVECARE
        {
            get { return _INTENSIVECARE; }
            set { _INTENSIVECARE = value; }
        }

        public string CPTCODE2
        {
            get { return _CPTCODE2; }
            set { _CPTCODE2 = value; }
        }

        public string MEDICALMANGEMENT
        {
            get { return _MEDICALMANGEMENT; }
            set { _MEDICALMANGEMENT = value; }
        }

        public string CPTCODE3
        {
            get { return _CPTCODE3; }
            set { _CPTCODE3 = value; }
        }

        public string SURGICALMANAGEMENT
        {
            get { return _SURGICALMANAGEMENT; }
            set { _SURGICALMANAGEMENT = value; }
        }

        public string CPTCODE4
        {
            get { return _CPTCODE4; }
            set { _CPTCODE4 = value; }
        }

        public string PROPOSEDOTHERS
        {
            get { return _PROPOSEDOTHERS; }
            set { _PROPOSEDOTHERS = value; }
        }

        public string CPTCODE5
        {
            get { return _CPTCODE5; }
            set { _CPTCODE5 = value; }
        }

        public string BP
        {
            get { return _BP; }
            set { _BP = value; }
        }

        public string CSV
        {
            get { return _CSV; }
            set { _CSV = value; }
        }

        public string PA
        {
            get { return _PA; }
            set { _PA = value; }
        }

        public string RS
        {
            get { return _RS; }
            set { _RS = value; }
        }

        public string HYPERTENSION
        {
            get { return _HYPERTENSION; }
            set { _HYPERTENSION = value; }
        }

        public string DIABETICS
        {
            get { return _DIABETICS; }
            set { _DIABETICS = value; }
        }

        public string HEARTDISEASE
        {
            get { return _HEARTDISEASE; }
            set { _HEARTDISEASE = value; }
        }

        public string COPD
        {
            get { return _COPD; }
            set { _COPD = value; }
        }

        public string ASTHMA
        {
            get { return _ASTHMA; }
            set { _ASTHMA = value; }
        }

        public string STD
        {
            get { return _STD; }
            set { _STD = value; }
        }

        public string PREOTHERS
        {
            get { return _PREOTHERS; }
            set { _PREOTHERS = value; }
        }

        public string CAUSEOFINJURY
        {
            get { return _CAUSEOFINJURY; }
            set { _CAUSEOFINJURY = value; }
        }

        public string DATEOFINJURY
        {
            get { return _DATEOFINJURY; }
            set { _DATEOFINJURY = value; }
        }

        public string FIR
        {
            get { return _FIR; }
            set { _FIR = value; }
        }

        public string ALCOHOL_DRUGS
        {
            get { return _ALCOHOL_DRUGS; }
            set { _ALCOHOL_DRUGS = value; }
        }

        public string G
        {
            get { return _G; }
            set { _G = value; }
        }

        public string P
        {
            get { return _P; }
            set { _P = value; }
        }

        public string L
        {
            get { return _L; }
            set { _L = value; }
        }

        public string A
        {
            get { return _A; }
            set { _A = value; }
        }

        public string LMP
        {
            get { return _LMP; }
            set { _LMP = value; }
        }

        public string EDD
        {
            get { return _EDD; }
            set { _EDD = value; }
        }

        public string EXPECTED
        {
            get { return _EXPECTED; }
            set { _EXPECTED = value; }
        }

        public string TREATMENT_TYPE
        {
            get { return _TREATMENT_TYPE; }
            set { _TREATMENT_TYPE = value; }
        }

        public string TEMPERATURE
        {
            get { return _TEMPERATURE; }
            set { _TEMPERATURE = value; }
        }

        public string INJURYCATEGORY
        {
            get { return _INJURYCATEGORY; }
            set { _INJURYCATEGORY = value; }
        }
        #endregion
    }
    public class TPADetails
    {
        #region CONSTRUCTOR
        public TPADetails()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region PRIVATE VARIABLE
        String _REFNO = String.Empty;
        String _PREAUTHSTATUS = String.Empty;
        String _AUTHRIZATIONNO = String.Empty;
        String _TPARESPONSE = String.Empty;
        String _APPAMOUNT = String.Empty;
        String _APPAMOUNTWORDS = String.Empty;
        String _APPROVEDBY = String.Empty;
        String _REMARKS = String.Empty;
        String _ROOMRENT = String.Empty;
        String _DOCTORFEE = String.Empty;
        String _OTHERS = String.Empty;
        String _UPLOADEDTIME = String.Empty;
        String _AUTHORIZEDTIME = String.Empty;
        String _TIMEDIFF = String.Empty;
        String _HOSPCODE = String.Empty;
        String _TPANAME = String.Empty;
        String _CLAIMPROTIME = String.Empty;
        String _CLAIMAPPAMOUNT = String.Empty;
        String _CLAIMRESPSTATUS = String.Empty;
        String _CLAIMSTATUS = String.Empty;
        String _TOTALAPPAMOUNT = String.Empty;
        String _CLAIMNUM = String.Empty;
        String _CLAIMAPPAMTINWORDS = String.Empty;
        String _CLAIM_ROOMRENT = String.Empty;
        String _CLAIM_CAPDOCFEE = String.Empty;
        String _CLAIMAPPROVER = String.Empty;
        String _CLAIM_OTHERS = String.Empty;
        String _CLAIM_REMARKS = String.Empty;
        String _DISP_CLINICS = String.Empty;
        String _ADVISEDBY = String.Empty;
        String _CLAIMNO = String.Empty;
        String _TPA_FILENO = String.Empty;
        String _ICUCAP = String.Empty;
        String _AUTHORIZEDTIME_NEW = String.Empty;
        #endregion

        #region PROPERTY
        public string REFNO
        {
            get { return _REFNO; }
            set { _REFNO = value; }
        }

        public string PREAUTHSTATUS
        {
            get { return _PREAUTHSTATUS; }
            set { _PREAUTHSTATUS = value; }
        }

        public string AUTHRIZATIONNO
        {
            get { return _AUTHRIZATIONNO; }
            set { _AUTHRIZATIONNO = value; }
        }

        public string TPARESPONSE
        {
            get { return _TPARESPONSE; }
            set { _TPARESPONSE = value; }
        }

        public string APPAMOUNT
        {
            get { return _APPAMOUNT; }
            set { _APPAMOUNT = value; }
        }

        public string APPAMOUNTWORDS
        {
            get { return _APPAMOUNTWORDS; }
            set { _APPAMOUNTWORDS = value; }
        }

        public string APPROVEDBY
        {
            get { return _APPROVEDBY; }
            set { _APPROVEDBY = value; }
        }

        public string REMARKS
        {
            get { return _REMARKS; }
            set { _REMARKS = value; }
        }

        public string ROOMRENT
        {
            get { return _ROOMRENT; }
            set { _ROOMRENT = value; }
        }

        public string DOCTORFEE
        {
            get { return _DOCTORFEE; }
            set { _DOCTORFEE = value; }
        }

        public string OTHERS
        {
            get { return _OTHERS; }
            set { _OTHERS = value; }
        }

        public string UPLOADEDTIME
        {
            get { return _UPLOADEDTIME; }
            set { _UPLOADEDTIME = value; }
        }

        public string AUTHORIZEDTIME
        {
            get { return _AUTHORIZEDTIME; }
            set { _AUTHORIZEDTIME = value; }
        }

        public string TIMEDIFF
        {
            get { return _TIMEDIFF; }
            set { _TIMEDIFF = value; }
        }

        public string HOSPCODE
        {
            get { return _HOSPCODE; }
            set { _HOSPCODE = value; }
        }

        public string TPANAME
        {
            get { return _TPANAME; }
            set { _TPANAME = value; }
        }

        public string CLAIMPROTIME
        {
            get { return _CLAIMPROTIME; }
            set { _CLAIMPROTIME = value; }
        }

        public string CLAIMAPPAMOUNT
        {
            get { return _CLAIMAPPAMOUNT; }
            set { _CLAIMAPPAMOUNT = value; }
        }

        public string CLAIMRESPSTATUS
        {
            get { return _CLAIMRESPSTATUS; }
            set { _CLAIMRESPSTATUS = value; }
        }

        public string CLAIMSTATUS
        {
            get { return _CLAIMSTATUS; }
            set { _CLAIMSTATUS = value; }
        }

        public string TOTALAPPAMOUNT
        {
            get { return _TOTALAPPAMOUNT; }
            set { _TOTALAPPAMOUNT = value; }
        }

        public string CLAIMNUM
        {
            get { return _CLAIMNUM; }
            set { _CLAIMNUM = value; }
        }

        public string CLAIMAPPAMTINWORDS
        {
            get { return _CLAIMAPPAMTINWORDS; }
            set { _CLAIMAPPAMTINWORDS = value; }
        }

        public string CLAIM_ROOMRENT
        {
            get { return _CLAIM_ROOMRENT; }
            set { _CLAIM_ROOMRENT = value; }
        }

        public string CLAIM_CAPDOCFEE
        {
            get { return _CLAIM_CAPDOCFEE; }
            set { _CLAIM_CAPDOCFEE = value; }
        }

        public string CLAIMAPPROVER
        {
            get { return _CLAIMAPPROVER; }
            set { _CLAIMAPPROVER = value; }
        }

        public string CLAIM_OTHERS
        {
            get { return _CLAIM_OTHERS; }
            set { _CLAIM_OTHERS = value; }
        }

        public string CLAIM_REMARKS
        {
            get { return _CLAIM_REMARKS; }
            set { _CLAIM_REMARKS = value; }
        }

        public string DISP_CLINICS
        {
            get { return _DISP_CLINICS; }
            set { _DISP_CLINICS = value; }
        }

        public string ADVISEDBY
        {
            get { return _ADVISEDBY; }
            set { _ADVISEDBY = value; }
        }

        public string CLAIMNO
        {
            get { return _CLAIMNO; }
            set { _CLAIMNO = value; }
        }

        public string TPA_FILENO
        {
            get { return _TPA_FILENO; }
            set { _TPA_FILENO = value; }
        }

        public string ICUCAP
        {
            get { return _ICUCAP; }
            set { _ICUCAP = value; }
        }

        public string AUTHORIZEDTIME_NEW
        {
            get { return _AUTHORIZEDTIME_NEW; }
            set { _AUTHORIZEDTIME_NEW = value; }
        }
        #endregion
    }
    public class PPNPatientAdditionalInfo
    {
        #region CONSTRUCTOR
        public PPNPatientAdditionalInfo()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        #endregion

        #region PRIVATE VARIABLE
        String _REFNO = String.Empty;
        String _MEMBCATEGORY = String.Empty;
        String _EMPCATEGORY = String.Empty;
        String _DISTRICT = String.Empty;
        String _STATE = String.Empty;
        String _DOCSPECIALITY = String.Empty;
        String _PACKAGE_PROC2 = String.Empty;
        String _PACKAGE_RATE2 = String.Empty;
        String _PACKAGE_PROC3 = String.Empty;
        String _PACKAGE_RATE3 = String.Empty;
        String _PACKAGE_PROC4 = String.Empty;
        String _PACKAGE_RATE4 = String.Empty;
        String _PACKAGE_PROC5 = String.Empty;
        String _PACKAGE_RATE5 = String.Empty;
        String _PACKAGE_PROC6 = String.Empty;
        String _PACKAGE_RATE6 = String.Empty;
        String _PACKAGE_PROC7 = String.Empty;
        String _PACKAGE_RATE7 = String.Empty;
        String _PACKAGE_PROC8 = String.Empty;
        String _PACKAGE_RATE8 = String.Empty;
        String _PACKAGE_PROC9 = String.Empty;
        String _PACKAGE_RATE9 = String.Empty;
        String _PACKAGE_PROC10 = String.Empty;
        String _PACKAGE_RATE10 = String.Empty;
        String _PACKAGE_PROC11 = String.Empty;
        String _PACKAGE_RATE11 = String.Empty;
        String _PACKAGE_PROC12 = String.Empty;
        String _PACKAGE_RATE12 = String.Empty;
        String _PACKAGE_PROC13 = String.Empty;
        String _PACKAGE_RATE13 = String.Empty;
        String _PACKAGE_PROC14 = String.Empty;
        String _PACKAGE_RATE14 = String.Empty;
        String _PACKAGE_PROC15 = String.Empty;
        String _PACKAGE_RATE15 = String.Empty;
        String _PACKAGE_PROC16 = String.Empty;
        String _PACKAGE_RATE16 = String.Empty;
        String _PACKAGE_PROC17 = String.Empty;
        String _PACKAGE_RATE17 = String.Empty;
        String _PACKAGE_PROC18 = String.Empty;
        String _PACKAGE_RATE18 = String.Empty;
        String _PACKAGE_PROC19 = String.Empty;
        String _PACKAGE_RATE19 = String.Empty;
        String _PACKAGE_PROC20 = String.Empty;
        String _PACKAGE_RATE20 = String.Empty;
        String _PULSE = String.Empty;
        String _FIELD_DOCTOR = String.Empty;
        String _FIELD_REMARKS = String.Empty;
        String _FIELD_REPORT = String.Empty;
        String _REPORTTIME = String.Empty;
        String _REPORTBY = String.Empty;
        String _REFERRER_TYPE = String.Empty;
        String _REFERRER_REM = String.Empty;
        String _ASSIGNED_DOCTOR = String.Empty;
        String _ASSIGNED_REMARKS = String.Empty;
        String _ASSIGNEDTIME = String.Empty;
        String _ASSIGNEDBY = String.Empty;
        String _FIELD_DOCTORID = String.Empty;
        String _ASSIGNED_DOCTORID = String.Empty;
        String _FVSTATUS = String.Empty;
        String _APVR_AMT = String.Empty;
        String _APVR_AMTWORDS = String.Empty;
        String _APVR_STATUS = String.Empty;
        String _APVR_REMARKS = String.Empty;
        String _APVR_BY = String.Empty;
        String _APVR_TIME = String.Empty;
        String _CMO_AMT = String.Empty;
        String _CMO_AMTWORDS = String.Empty;
        String _CMO_STATUS = String.Empty;
        String _CMO_REMARKS = String.Empty;
        String _CMO_BY = String.Empty;
        String _CMO_TIME = String.Empty;
        String _CNS = String.Empty;
        String _CONGENT_DISEASE = String.Empty;
        String _CONSANG_MARRIAGE = String.Empty;
        String _FAMILYTYPE = String.Empty;
        String _FAMILYCARDTYPE = String.Empty;
        String _PRESENTILLNESSDUETO = String.Empty;
        String _TYPEOFANESTHESIA = String.Empty;
        String _VILLAGE = String.Empty;
        String _SMOKING = String.Empty;
        String _EPILEPSY = String.Empty;
        String _CANCER = String.Empty;
        String _ARTHRITIS = String.Empty;
        String _DUTYDOC_CHARGES = String.Empty;
        String _NURSE_CHARGES = String.Empty;
        String _ICU_CHARGES = String.Empty;
        String _SURGEON_CHARGES = String.Empty;
        String _ASSTSURGEON_CHARGES = String.Empty;
        String _ANESTHESIA_CHARGES = String.Empty;
        String _IMPLANT_CHARGES = String.Empty;
        String _CONSUMABLES_CHARGES = String.Empty;
        String _DIET_CHARGES = String.Empty;
        String _BEDSIDE_CHARGES = String.Empty;
        String _NURSE_CAP = String.Empty;
        String _DUTYDOC_CAP = String.Empty;
        String _ASSTSURGEON_CAP = String.Empty;
        String _ANESTHESIA_CAP = String.Empty;
        String _OT_CAP = String.Empty;
        String _MEDICINE_CAP = String.Empty;
        String _INVESTIGATION_CAP = String.Empty;
        String _SURGEON_CAP = String.Empty;
        String _BEDSIDE_CAP = String.Empty;
        String _CONSUMABLES_CAP = String.Empty;
        String _DIET_CAP = String.Empty;
        String _COPAYMENT = String.Empty;
        String _COPAYMENT_TYPE = String.Empty;
        String _COPAYMENT_PERC = String.Empty;
        String _COPAYMENT_AMT = String.Empty;
        String _COPAYMENT_REMARKS = String.Empty;
        String _OT_PACKAGECAP = String.Empty;
        String _DUR_STAY_CAP = String.Empty;
        String _TREATMENT_PLAN = String.Empty;
        String _ROOMTYPE_TPA = String.Empty;
        String _ICD10_TPA = String.Empty;
        String _PREM_RECIEPTNO = String.Empty;
        String _PATIENT_OCCUPATION = String.Empty;
        String _EMP_OCCUPATION = String.Empty;
        String _EMP_ANNUALINCOME = String.Empty;
        String _EMPLOYER_VILLAGE = String.Empty;
        String _EMPLOYER_TALUK = String.Empty;
        String _EMPLOYER_DISTRICT = String.Empty;
        String _PATIENT_PHONE = String.Empty;
        String _MLC_NONMLC = String.Empty;
        //String _PKG_CATEGORY1 = String.Empty;
        String _PKG_CATEGORY2 = String.Empty;
        String _PKG_CATEGORY3 = String.Empty;
        String _PKG_CATEGORY4 = String.Empty;
        String _PKG_CATEGORY5 = String.Empty;
        String _INT_MSG_STATUS = String.Empty;
        String _INT_MSG_LASTPOSTEDBY = String.Empty;
        String _PKG_SPECIALITY1 = String.Empty;
        String _PKG_SPECIALITY2 = String.Empty;
        String _PKG_SPECIALITY3 = String.Empty;
        String _PKG_SPECIALITY4 = String.Empty;
        String _PKG_SPECIALITY5 = String.Empty;

        String _PACKAGE_PROC2_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC2_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC2_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC3_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC3_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC3_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC4_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC4_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC4_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC5_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC5_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC5_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC6_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC6_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC6_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC7_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC7_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC7_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC8_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC8_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC8_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC9_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC9_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC9_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC10_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC10_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC10_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC11_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC11_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC11_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC12_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC12_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC12_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC13_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC13_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC13_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC14_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC14_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC14_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC15_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC15_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC15_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC16_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC16_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC16_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC17_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC17_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC17_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC18_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC18_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC18_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC19_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC19_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC19_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC20_NOOFSTAY = String.Empty;
        String _PACKAGE_PROC20_SUB_TOTAL = String.Empty;
        String _PACKAGE_PROC20_NOOFSTAY_FLAG = String.Empty;

        String _PACKAGE_PROC2_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC3_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC4_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC5_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC6_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC7_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC8_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC9_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC10_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC11_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC12_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC13_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC14_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC15_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC16_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC17_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC18_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC19_NOOFSTAY_COUNT = String.Empty;
        String _PACKAGE_PROC20_NOOFSTAY_COUNT = String.Empty;

        String _HIGHEND_REFNO = String.Empty;

        #endregion

        #region PROPERTY
        public string REFNO
        {
            get { return _REFNO; }
            set { _REFNO = value; }
        }

        public string MEMBCATEGORY
        {
            get { return _MEMBCATEGORY; }
            set { _MEMBCATEGORY = value; }
        }

        public string EMPCATEGORY
        {
            get { return _EMPCATEGORY; }
            set { _EMPCATEGORY = value; }
        }

        public string DISTRICT
        {
            get { return _DISTRICT; }
            set { _DISTRICT = value; }
        }

        public string STATE
        {
            get { return _STATE; }
            set { _STATE = value; }
        }

        public string DOCSPECIALITY
        {
            get { return _DOCSPECIALITY; }
            set { _DOCSPECIALITY = value; }
        }

        public string PACKAGE_PROC2
        {
            get { return _PACKAGE_PROC2; }
            set { _PACKAGE_PROC2 = value; }
        }

        public string PACKAGE_RATE2
        {
            get { return _PACKAGE_RATE2; }
            set { _PACKAGE_RATE2 = value; }
        }

        public string PACKAGE_PROC3
        {
            get { return _PACKAGE_PROC3; }
            set { _PACKAGE_PROC3 = value; }
        }

        public string PACKAGE_RATE3
        {
            get { return _PACKAGE_RATE3; }
            set { _PACKAGE_RATE3 = value; }
        }

        public string PACKAGE_PROC4
        {
            get { return _PACKAGE_PROC4; }
            set { _PACKAGE_PROC4 = value; }
        }

        public string PACKAGE_RATE4
        {
            get { return _PACKAGE_RATE4; }
            set { _PACKAGE_RATE4 = value; }
        }

        public string PACKAGE_PROC5
        {
            get { return _PACKAGE_PROC5; }
            set { _PACKAGE_PROC5 = value; }
        }
        public string PACKAGE_PROC6
        {
            get { return _PACKAGE_PROC6; }
            set { _PACKAGE_PROC6 = value; }
        }
        public string PACKAGE_PROC7
        {
            get { return _PACKAGE_PROC7; }
            set { _PACKAGE_PROC7 = value; }
        }
        public string PACKAGE_PROC8
        {
            get { return _PACKAGE_PROC8; }
            set { _PACKAGE_PROC8 = value; }
        }
        public string PACKAGE_PROC9
        {
            get { return _PACKAGE_PROC9; }
            set { _PACKAGE_PROC9 = value; }
        }
        public string PACKAGE_PROC10
        {
            get { return _PACKAGE_PROC10; }
            set { _PACKAGE_PROC10 = value; }
        }
        public string PACKAGE_PROC11
        {
            get { return _PACKAGE_PROC11; }
            set { _PACKAGE_PROC11 = value; }
        }
        public string PACKAGE_PROC12
        {
            get { return _PACKAGE_PROC12; }
            set { _PACKAGE_PROC12 = value; }
        }
        public string PACKAGE_PROC13
        {
            get { return _PACKAGE_PROC13; }
            set { _PACKAGE_PROC13 = value; }
        }
        public string PACKAGE_PROC14
        {
            get { return _PACKAGE_PROC14; }
            set { _PACKAGE_PROC14 = value; }
        }
        public string PACKAGE_PROC15
        {
            get { return _PACKAGE_PROC15; }
            set { _PACKAGE_PROC15 = value; }
        }
        public string PACKAGE_PROC16
        {
            get { return _PACKAGE_PROC16; }
            set { _PACKAGE_PROC16 = value; }
        }
        public string PACKAGE_PROC17
        {
            get { return _PACKAGE_PROC17; }
            set { _PACKAGE_PROC17 = value; }
        }
        public string PACKAGE_PROC18
        {
            get { return _PACKAGE_PROC18; }
            set { _PACKAGE_PROC18 = value; }
        }
        public string PACKAGE_PROC19
        {
            get { return _PACKAGE_PROC19; }
            set { _PACKAGE_PROC19 = value; }
        }
        public string PACKAGE_PROC20
        {
            get { return _PACKAGE_PROC20; }
            set { _PACKAGE_PROC20 = value; }
        }

        public string PACKAGE_RATE5
        {
            get { return _PACKAGE_RATE5; }
            set { _PACKAGE_RATE5 = value; }
        }

        public string PACKAGE_RATE6
        {
            get { return _PACKAGE_RATE6; }
            set { _PACKAGE_RATE6 = value; }
        }

        public string PACKAGE_RATE7
        {
            get { return _PACKAGE_RATE7; }
            set { _PACKAGE_RATE7 = value; }
        }

        public string PACKAGE_RATE8
        {
            get { return _PACKAGE_RATE8; }
            set { _PACKAGE_RATE8 = value; }
        }

        public string PACKAGE_RATE9
        {
            get { return _PACKAGE_RATE9; }
            set { _PACKAGE_RATE9 = value; }
        }

        public string PACKAGE_RATE10
        {
            get { return _PACKAGE_RATE10; }
            set { _PACKAGE_RATE10 = value; }
        }

        public string PACKAGE_RATE11
        {
            get { return _PACKAGE_RATE11; }
            set { _PACKAGE_RATE11 = value; }
        }

        public string PACKAGE_RATE12
        {
            get { return _PACKAGE_RATE12; }
            set { _PACKAGE_RATE12 = value; }
        }

        public string PACKAGE_RATE13
        {
            get { return _PACKAGE_RATE13; }
            set { _PACKAGE_RATE13 = value; }
        }

        public string PACKAGE_RATE14
        {
            get { return _PACKAGE_RATE14; }
            set { _PACKAGE_RATE14 = value; }
        }

        public string PACKAGE_RATE15
        {
            get { return _PACKAGE_RATE15; }
            set { _PACKAGE_RATE15 = value; }
        }

        public string PACKAGE_RATE16
        {
            get { return _PACKAGE_RATE16; }
            set { _PACKAGE_RATE16 = value; }
        }

        public string PACKAGE_RATE17
        {
            get { return _PACKAGE_RATE17; }
            set { _PACKAGE_RATE17 = value; }
        }

        public string PACKAGE_RATE18
        {
            get { return _PACKAGE_RATE18; }
            set { _PACKAGE_RATE18 = value; }
        }

        public string PACKAGE_RATE19
        {
            get { return _PACKAGE_RATE19; }
            set { _PACKAGE_RATE19 = value; }
        }

        public string PACKAGE_RATE20
        {
            get { return _PACKAGE_RATE20; }
            set { _PACKAGE_RATE20 = value; }
        }


        public string PULSE
        {
            get { return _PULSE; }
            set { _PULSE = value; }
        }

        public string FIELD_DOCTOR
        {
            get { return _FIELD_DOCTOR; }
            set { _FIELD_DOCTOR = value; }
        }

        public string FIELD_REMARKS
        {
            get { return _FIELD_REMARKS; }
            set { _FIELD_REMARKS = value; }
        }

        public string FIELD_REPORT
        {
            get { return _FIELD_REPORT; }
            set { _FIELD_REPORT = value; }
        }

        public string REPORTTIME
        {
            get { return _REPORTTIME; }
            set { _REPORTTIME = value; }
        }

        public string REPORTBY
        {
            get { return _REPORTBY; }
            set { _REPORTBY = value; }
        }

        public string REFERRER_TYPE
        {
            get { return _REFERRER_TYPE; }
            set { _REFERRER_TYPE = value; }
        }

        public string REFERRER_REM
        {
            get { return _REFERRER_REM; }
            set { _REFERRER_REM = value; }
        }

        public string ASSIGNED_DOCTOR
        {
            get { return _ASSIGNED_DOCTOR; }
            set { _ASSIGNED_DOCTOR = value; }
        }

        public string ASSIGNED_REMARKS
        {
            get { return _ASSIGNED_REMARKS; }
            set { _ASSIGNED_REMARKS = value; }
        }

        public string ASSIGNEDTIME
        {
            get { return _ASSIGNEDTIME; }
            set { _ASSIGNEDTIME = value; }
        }

        public string ASSIGNEDBY
        {
            get { return _ASSIGNEDBY; }
            set { _ASSIGNEDBY = value; }
        }

        public string FIELD_DOCTORID
        {
            get { return _FIELD_DOCTORID; }
            set { _FIELD_DOCTORID = value; }
        }

        public string ASSIGNED_DOCTORID
        {
            get { return _ASSIGNED_DOCTORID; }
            set { _ASSIGNED_DOCTORID = value; }
        }

        public string FVSTATUS
        {
            get { return _FVSTATUS; }
            set { _FVSTATUS = value; }
        }

        public string APVR_AMT
        {
            get { return _APVR_AMT; }
            set { _APVR_AMT = value; }
        }

        public string APVR_AMTWORDS
        {
            get { return _APVR_AMTWORDS; }
            set { _APVR_AMTWORDS = value; }
        }

        public string APVR_STATUS
        {
            get { return _APVR_STATUS; }
            set { _APVR_STATUS = value; }
        }

        public string APVR_REMARKS
        {
            get { return _APVR_REMARKS; }
            set { _APVR_REMARKS = value; }
        }

        public string APVR_BY
        {
            get { return _APVR_BY; }
            set { _APVR_BY = value; }
        }

        public string APVR_TIME
        {
            get { return _APVR_TIME; }
            set { _APVR_TIME = value; }
        }

        public String CMO_AMT
        {
            get { return _CMO_AMT; }
            set { _CMO_AMT = value; }
        }

        public string CMO_AMTWORDS
        {
            get { return _CMO_AMTWORDS; }
            set { _CMO_AMTWORDS = value; }
        }

        public string CMO_STATUS
        {
            get { return _CMO_STATUS; }
            set { _CMO_STATUS = value; }
        }

        public string CMO_REMARKS
        {
            get { return _CMO_REMARKS; }
            set { _CMO_REMARKS = value; }
        }

        public string CMO_BY
        {
            get { return _CMO_BY; }
            set { _CMO_BY = value; }
        }

        public string CMO_TIME
        {
            get { return _CMO_TIME; }
            set { _CMO_TIME = value; }
        }

        public string CNS
        {
            get { return _CNS; }
            set { _CNS = value; }
        }

        public string CONGENT_DISEASE
        {
            get { return _CONGENT_DISEASE; }
            set { _CONGENT_DISEASE = value; }
        }

        public string CONSANG_MARRIAGE
        {
            get { return _CONSANG_MARRIAGE; }
            set { _CONSANG_MARRIAGE = value; }
        }

        public string FAMILYTYPE
        {
            get { return _FAMILYTYPE; }
            set { _FAMILYTYPE = value; }
        }

        public string FAMILYCARDTYPE
        {
            get { return _FAMILYCARDTYPE; }
            set { _FAMILYCARDTYPE = value; }
        }

        public string PRESENTILLNESSDUETO
        {
            get { return _PRESENTILLNESSDUETO; }
            set { _PRESENTILLNESSDUETO = value; }
        }

        public string TYPEOFANESTHESIA
        {
            get { return _TYPEOFANESTHESIA; }
            set { _TYPEOFANESTHESIA = value; }
        }

        public string VILLAGE
        {
            get { return _VILLAGE; }
            set { _VILLAGE = value; }
        }

        public string SMOKING
        {
            get { return _SMOKING; }
            set { _SMOKING = value; }
        }

        public string EPILEPSY
        {
            get { return _EPILEPSY; }
            set { _EPILEPSY = value; }
        }

        public string CANCER
        {
            get { return _CANCER; }
            set { _CANCER = value; }
        }

        public string ARTHRITIS
        {
            get { return _ARTHRITIS; }
            set { _ARTHRITIS = value; }
        }

        public String DUTYDOC_CHARGES
        {
            get { return _DUTYDOC_CHARGES; }
            set { _DUTYDOC_CHARGES = value; }
        }

        public String NURSE_CHARGES
        {
            get { return _NURSE_CHARGES; }
            set { _NURSE_CHARGES = value; }
        }

        public String ICU_CHARGES
        {
            get { return _ICU_CHARGES; }
            set { _ICU_CHARGES = value; }
        }

        public String SURGEON_CHARGES
        {
            get { return _SURGEON_CHARGES; }
            set { _SURGEON_CHARGES = value; }
        }

        public String ASSTSURGEON_CHARGES
        {
            get { return _ASSTSURGEON_CHARGES; }
            set { _ASSTSURGEON_CHARGES = value; }
        }

        public String ANESTHESIA_CHARGES
        {
            get { return _ANESTHESIA_CHARGES; }
            set { _ANESTHESIA_CHARGES = value; }
        }

        public String IMPLANT_CHARGES
        {
            get { return _IMPLANT_CHARGES; }
            set { _IMPLANT_CHARGES = value; }
        }

        public String CONSUMABLES_CHARGES
        {
            get { return _CONSUMABLES_CHARGES; }
            set { _CONSUMABLES_CHARGES = value; }
        }

        public String DIET_CHARGES
        {
            get { return _DIET_CHARGES; }
            set { _DIET_CHARGES = value; }
        }

        public String BEDSIDE_CHARGES
        {
            get { return _BEDSIDE_CHARGES; }
            set { _BEDSIDE_CHARGES = value; }
        }

        public String NURSE_CAP
        {
            get { return _NURSE_CAP; }
            set { _NURSE_CAP = value; }
        }

        public String DUTYDOC_CAP
        {
            get { return _DUTYDOC_CAP; }
            set { _DUTYDOC_CAP = value; }
        }

        public String ASSTSURGEON_CAP
        {
            get { return _ASSTSURGEON_CAP; }
            set { _ASSTSURGEON_CAP = value; }
        }

        public String ANESTHESIA_CAP
        {
            get { return _ANESTHESIA_CAP; }
            set { _ANESTHESIA_CAP = value; }
        }

        public String OT_CAP
        {
            get { return _OT_CAP; }
            set { _OT_CAP = value; }
        }

        public String MEDICINE_CAP
        {
            get { return _MEDICINE_CAP; }
            set { _MEDICINE_CAP = value; }
        }

        public String INVESTIGATION_CAP
        {
            get { return _INVESTIGATION_CAP; }
            set { _INVESTIGATION_CAP = value; }
        }

        public String SURGEON_CAP
        {
            get { return _SURGEON_CAP; }
            set { _SURGEON_CAP = value; }
        }

        public String BEDSIDE_CAP
        {
            get { return _BEDSIDE_CAP; }
            set { _BEDSIDE_CAP = value; }
        }

        public String CONSUMABLES_CAP
        {
            get { return _CONSUMABLES_CAP; }
            set { _CONSUMABLES_CAP = value; }
        }

        public String DIET_CAP
        {
            get { return _DIET_CAP; }
            set { _DIET_CAP = value; }
        }

        public string COPAYMENT
        {
            get { return _COPAYMENT; }
            set { _COPAYMENT = value; }
        }

        public string COPAYMENT_TYPE
        {
            get { return _COPAYMENT_TYPE; }
            set { _COPAYMENT_TYPE = value; }
        }

        public String COPAYMENT_PERC
        {
            get { return _COPAYMENT_PERC; }
            set { _COPAYMENT_PERC = value; }
        }

        public String COPAYMENT_AMT
        {
            get { return _COPAYMENT_AMT; }
            set { _COPAYMENT_AMT = value; }
        }

        public string COPAYMENT_REMARKS
        {
            get { return _COPAYMENT_REMARKS; }
            set { _COPAYMENT_REMARKS = value; }
        }

        public String OT_PACKAGECAP
        {
            get { return _OT_PACKAGECAP; }
            set { _OT_PACKAGECAP = value; }
        }

        public String DUR_STAY_CAP
        {
            get { return _DUR_STAY_CAP; }
            set { _DUR_STAY_CAP = value; }
        }

        public string TREATMENT_PLAN
        {
            get { return _TREATMENT_PLAN; }
            set { _TREATMENT_PLAN = value; }
        }

        public string ROOMTYPE_TPA
        {
            get { return _ROOMTYPE_TPA; }
            set { _ROOMTYPE_TPA = value; }
        }

        public string ICD10_TPA
        {
            get { return _ICD10_TPA; }
            set { _ICD10_TPA = value; }
        }

        public string PREM_RECIEPTNO
        {
            get { return _PREM_RECIEPTNO; }
            set { _PREM_RECIEPTNO = value; }
        }

        public string PATIENT_OCCUPATION
        {
            get { return _PATIENT_OCCUPATION; }
            set { _PATIENT_OCCUPATION = value; }
        }

        public string EMP_OCCUPATION
        {
            get { return _EMP_OCCUPATION; }
            set { _EMP_OCCUPATION = value; }
        }

        public String EMP_ANNUALINCOME
        {
            get { return _EMP_ANNUALINCOME; }
            set { _EMP_ANNUALINCOME = value; }
        }

        public string EMPLOYER_VILLAGE
        {
            get { return _EMPLOYER_VILLAGE; }
            set { _EMPLOYER_VILLAGE = value; }
        }

        public string EMPLOYER_TALUK
        {
            get { return _EMPLOYER_TALUK; }
            set { _EMPLOYER_TALUK = value; }
        }

        public string EMPLOYER_DISTRICT
        {
            get { return _EMPLOYER_DISTRICT; }
            set { _EMPLOYER_DISTRICT = value; }
        }

        public string PATIENT_PHONE
        {
            get { return _PATIENT_PHONE; }
            set { _PATIENT_PHONE = value; }
        }

        public string MLC_NONMLC
        {
            get { return _MLC_NONMLC; }
            set { _MLC_NONMLC = value; }
        }

        //public string PKG_CATEGORY1
        //{
        //    get { return _PKG_CATEGORY1; }
        //    set { _PKG_CATEGORY1 = value; }
        //}

        public string PKG_CATEGORY2
        {
            get { return _PKG_CATEGORY2; }
            set { _PKG_CATEGORY2 = value; }
        }

        public string PKG_CATEGORY3
        {
            get { return _PKG_CATEGORY3; }
            set { _PKG_CATEGORY3 = value; }
        }

        public string PKG_CATEGORY4
        {
            get { return _PKG_CATEGORY4; }
            set { _PKG_CATEGORY4 = value; }
        }

        public string PKG_CATEGORY5
        {
            get { return _PKG_CATEGORY5; }
            set { _PKG_CATEGORY5 = value; }
        }

        public string INT_MSG_STATUS
        {
            get { return _INT_MSG_STATUS; }
            set { _INT_MSG_STATUS = value; }
        }

        public string INT_MSG_LASTPOSTEDBY
        {
            get { return _INT_MSG_LASTPOSTEDBY; }
            set { _INT_MSG_LASTPOSTEDBY = value; }
        }

        public string PKG_SPECIALITY1
        {
            get { return _PKG_SPECIALITY1; }
            set { _PKG_SPECIALITY1 = value; }
        }

        public string PKG_SPECIALITY2
        {
            get { return _PKG_SPECIALITY2; }
            set { _PKG_SPECIALITY2 = value; }
        }

        public string PKG_SPECIALITY3
        {
            get { return _PKG_SPECIALITY3; }
            set { _PKG_SPECIALITY3 = value; }
        }

        public string PKG_SPECIALITY4
        {
            get { return _PKG_SPECIALITY4; }
            set { _PKG_SPECIALITY4 = value; }
        }

        public string PKG_SPECIALITY5
        {
            get { return _PKG_SPECIALITY5; }
            set { _PKG_SPECIALITY5 = value; }
        }

        public string PACKAGE_PROC2_NOOFSTAY
        {
            get { return _PACKAGE_PROC2_NOOFSTAY; }
            set { _PACKAGE_PROC2_NOOFSTAY = value; }
        }
        public string PACKAGE_PROC2_SUB_TOTAL
        {
            get { return _PACKAGE_PROC2_SUB_TOTAL; }
            set { _PACKAGE_PROC2_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC2_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC2_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC2_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC3_NOOFSTAY
        {
            get { return _PACKAGE_PROC3_NOOFSTAY; }
            set { _PACKAGE_PROC3_NOOFSTAY = value; }
        }
        public string PACKAGE_PROC3_SUB_TOTAL
        {
            get { return _PACKAGE_PROC3_SUB_TOTAL; }
            set { _PACKAGE_PROC3_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC3_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC3_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC3_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC4_NOOFSTAY
        {
            get { return _PACKAGE_PROC4_NOOFSTAY; }
            set { _PACKAGE_PROC4_NOOFSTAY = value; }
        }
        public string PACKAGE_PROC4_SUB_TOTAL
        {
            get { return _PACKAGE_PROC4_SUB_TOTAL; }
            set { _PACKAGE_PROC4_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC4_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC4_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC4_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC5_NOOFSTAY
        {
            get { return _PACKAGE_PROC5_NOOFSTAY; }
            set { _PACKAGE_PROC5_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC6_NOOFSTAY
        {
            get { return _PACKAGE_PROC6_NOOFSTAY; }
            set { _PACKAGE_PROC6_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC7_NOOFSTAY
        {
            get { return _PACKAGE_PROC7_NOOFSTAY; }
            set { _PACKAGE_PROC7_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC8_NOOFSTAY
        {
            get { return _PACKAGE_PROC8_NOOFSTAY; }
            set { _PACKAGE_PROC8_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC9_NOOFSTAY
        {
            get { return _PACKAGE_PROC9_NOOFSTAY; }
            set { _PACKAGE_PROC9_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC10_NOOFSTAY
        {
            get { return _PACKAGE_PROC10_NOOFSTAY; }
            set { _PACKAGE_PROC10_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC11_NOOFSTAY
        {
            get { return _PACKAGE_PROC11_NOOFSTAY; }
            set { _PACKAGE_PROC11_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC12_NOOFSTAY
        {
            get { return _PACKAGE_PROC12_NOOFSTAY; }
            set { _PACKAGE_PROC12_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC13_NOOFSTAY
        {
            get { return _PACKAGE_PROC13_NOOFSTAY; }
            set { _PACKAGE_PROC13_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC14_NOOFSTAY
        {
            get { return _PACKAGE_PROC14_NOOFSTAY; }
            set { _PACKAGE_PROC14_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC15_NOOFSTAY
        {
            get { return _PACKAGE_PROC15_NOOFSTAY; }
            set { _PACKAGE_PROC15_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC16_NOOFSTAY
        {
            get { return _PACKAGE_PROC16_NOOFSTAY; }
            set { _PACKAGE_PROC16_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC17_NOOFSTAY
        {
            get { return _PACKAGE_PROC17_NOOFSTAY; }
            set { _PACKAGE_PROC17_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC18_NOOFSTAY
        {
            get { return _PACKAGE_PROC18_NOOFSTAY; }
            set { _PACKAGE_PROC18_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC19_NOOFSTAY
        {
            get { return _PACKAGE_PROC19_NOOFSTAY; }
            set { _PACKAGE_PROC19_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC20_NOOFSTAY
        {
            get { return _PACKAGE_PROC20_NOOFSTAY; }
            set { _PACKAGE_PROC20_NOOFSTAY = value; }
        }

        public string PACKAGE_PROC5_SUB_TOTAL
        {
            get { return _PACKAGE_PROC5_SUB_TOTAL; }
            set { _PACKAGE_PROC5_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC5_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC5_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC5_NOOFSTAY_FLAG = value; }
        }


        public string PACKAGE_PROC2_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC2_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC2_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC3_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC3_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC3_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC4_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC4_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC4_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC5_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC5_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC5_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC6_SUB_TOTAL
        {
            get { return _PACKAGE_PROC6_SUB_TOTAL; }
            set { _PACKAGE_PROC6_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC6_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC6_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC6_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC6_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC6_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC6_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC7_SUB_TOTAL
        {
            get { return _PACKAGE_PROC7_SUB_TOTAL; }
            set { _PACKAGE_PROC7_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC7_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC7_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC7_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC7_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC7_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC7_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC8_SUB_TOTAL
        {
            get { return _PACKAGE_PROC8_SUB_TOTAL; }
            set { _PACKAGE_PROC8_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC8_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC8_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC8_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC8_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC8_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC8_NOOFSTAY_COUNT = value; }
        }
        public string PACKAGE_PROC9_SUB_TOTAL
        {
            get { return _PACKAGE_PROC9_SUB_TOTAL; }
            set { _PACKAGE_PROC9_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC9_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC9_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC9_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC9_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC9_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC9_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC10_SUB_TOTAL
        {
            get { return _PACKAGE_PROC10_SUB_TOTAL; }
            set { _PACKAGE_PROC10_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC10_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC10_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC10_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC10_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC10_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC10_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC11_SUB_TOTAL
        {
            get { return _PACKAGE_PROC11_SUB_TOTAL; }
            set { _PACKAGE_PROC11_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC11_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC11_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC11_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC11_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC11_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC11_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC12_SUB_TOTAL
        {
            get { return _PACKAGE_PROC12_SUB_TOTAL; }
            set { _PACKAGE_PROC12_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC12_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC12_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC12_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC12_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC12_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC12_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC13_SUB_TOTAL
        {
            get { return _PACKAGE_PROC13_SUB_TOTAL; }
            set { _PACKAGE_PROC13_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC13_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC13_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC13_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC13_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC13_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC13_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC14_SUB_TOTAL
        {
            get { return _PACKAGE_PROC14_SUB_TOTAL; }
            set { _PACKAGE_PROC14_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC14_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC14_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC14_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC14_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC14_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC14_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC15_SUB_TOTAL
        {
            get { return _PACKAGE_PROC15_SUB_TOTAL; }
            set { _PACKAGE_PROC15_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC15_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC15_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC15_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC15_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC15_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC15_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC16_SUB_TOTAL
        {
            get { return _PACKAGE_PROC16_SUB_TOTAL; }
            set { _PACKAGE_PROC16_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC16_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC16_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC16_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC16_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC16_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC16_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC17_SUB_TOTAL
        {
            get { return _PACKAGE_PROC17_SUB_TOTAL; }
            set { _PACKAGE_PROC17_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC17_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC17_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC17_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC17_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC17_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC17_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC18_SUB_TOTAL
        {
            get { return _PACKAGE_PROC18_SUB_TOTAL; }
            set { _PACKAGE_PROC18_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC18_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC18_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC18_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC18_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC18_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC18_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC19_SUB_TOTAL
        {
            get { return _PACKAGE_PROC19_SUB_TOTAL; }
            set { _PACKAGE_PROC19_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC19_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC19_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC19_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC19_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC19_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC19_NOOFSTAY_COUNT = value; }
        }

        public string PACKAGE_PROC20_SUB_TOTAL
        {
            get { return _PACKAGE_PROC20_SUB_TOTAL; }
            set { _PACKAGE_PROC20_SUB_TOTAL = value; }
        }
        public string PACKAGE_PROC20_NOOFSTAY_FLAG
        {
            get { return _PACKAGE_PROC20_NOOFSTAY_FLAG; }
            set { _PACKAGE_PROC20_NOOFSTAY_FLAG = value; }
        }

        public string PACKAGE_PROC20_NOOFSTAY_COUNT
        {
            get { return _PACKAGE_PROC20_NOOFSTAY_COUNT; }
            set { _PACKAGE_PROC20_NOOFSTAY_COUNT = value; }
        }

        public string HIGHEND_REFNO
        {
            get { return _HIGHEND_REFNO; }
            set { _HIGHEND_REFNO = value; }
        }

        #endregion
    }
    public class PmJayTransaction
    {
        public PmJayTransaction()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        #region PRIVATE VARIABLE    
        String _stateLgdCode = String.Empty;
        String _stateTrnId = String.Empty;
        String _hospitalId = String.Empty;
        String _nhpmBeneficiaryId = String.Empty;
        String _nhpmBeneficiarySrcId = String.Empty;
        String _nhpmSchemeRenewalId = String.Empty;
        String _nhpmBeneficiaryFamilyId = String.Empty;
        String _nhpmPatientName = String.Empty;
        String _nhpmPatientAge = String.Empty;
        String _nhpmPatientGender = String.Empty;
        String _nhpmDiagnosisCode = String.Empty;
        String _nhpmDiagnosisName = String.Empty;
        String _admissionDate = String.Empty;
        String _treatmentDate = String.Empty;
        String _dischargeDate = String.Empty;
        String _treatingDoctorRegNo = String.Empty;
        String _treatingDoctorName = String.Empty;
        String _treatingDoctorQualification = String.Empty;
        String _trnAmount = String.Empty;
        String _trnStatus = String.Empty;
        String _trnEventDate = String.Empty;
        String _trnDetails = String.Empty;
        String _aadharVerifiedYN = String.Empty;
        String _enhancementFlag = String.Empty;

        String _PACKAGE_PRO = String.Empty;
        String _PACKAGE_RATE = String.Empty;
        String _PACKAGE_PROC2 = String.Empty;
        String _PACKAGE_RATE2 = String.Empty;
        String _PACKAGE_PROC3 = String.Empty;
        String _PACKAGE_RATE3 = String.Empty;
        String _PACKAGE_PROC4 = String.Empty;
        String _PACKAGE_RATE4 = String.Empty;
        String _PACKAGE_PROC5 = String.Empty;
        String _PACKAGE_RATE5 = String.Empty;
        String _PACKAGE_PROC6 = String.Empty;
        String _PACKAGE_RATE6 = String.Empty;
        String _PACKAGE_PROC7 = String.Empty;
        String _PACKAGE_RATE7 = String.Empty;
        String _PACKAGE_PROC8 = String.Empty;
        String _PACKAGE_RATE8 = String.Empty;
        String _PACKAGE_PROC9 = String.Empty;
        String _PACKAGE_RATE9 = String.Empty;
        String _PACKAGE_PROC10 = String.Empty;
        String _PACKAGE_RATE10 = String.Empty;
        String _tpaCode = String.Empty;
        String _userId = String.Empty;
        String _cmchistnStatus = String.Empty;
        String _resetRefNo = String.Empty;
        String _historyId = String.Empty;
        #endregion

        #region PROPERTY
        public string tpaCode
        {
            get { return _tpaCode; }
            set { _tpaCode = value; }
        }

        public string userId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public string cmchistnStatus
        {
            get { return _cmchistnStatus; }
            set { _cmchistnStatus = value; }
        }

        public string stateLgdCode
        {
            get { return _stateLgdCode; }
            set { _stateLgdCode = value; }
        }

        public string stateTrnId
        {
            get { return _stateTrnId; }
            set { _stateTrnId = value; }
        }

        public string hospitalId
        {
            get { return _hospitalId; }
            set { _hospitalId = value; }
        }

        public string nhpmBeneficiaryId
        {
            get { return _nhpmBeneficiaryId; }
            set { _nhpmBeneficiaryId = value; }
        }

        public string nhpmBeneficiarySrcId
        {
            get { return _nhpmBeneficiarySrcId; }
            set { _nhpmBeneficiarySrcId = value; }
        }

        public string nhpmSchemeRenewalId
        {
            get { return _nhpmSchemeRenewalId; }
            set { _nhpmSchemeRenewalId = value; }
        }

        public string nhpmBeneficiaryFamilyId
        {
            get { return _nhpmBeneficiaryFamilyId; }
            set { _nhpmBeneficiaryFamilyId = value; }
        }

        public string nhpmPatientName
        {
            get { return _nhpmPatientName; }
            set { _nhpmPatientName = value; }
        }

        public string nhpmPatientAge
        {
            get { return _nhpmPatientAge; }
            set { _nhpmPatientAge = value; }
        }

        public string nhpmPatientGender
        {
            get { return _nhpmPatientGender; }
            set { _nhpmPatientGender = value; }
        }

        public string nhpmDiagnosisCode
        {
            get { return _nhpmDiagnosisCode; }
            set { _nhpmDiagnosisCode = value; }
        }

        public string nhpmDiagnosisName
        {
            get { return _nhpmDiagnosisName; }
            set { _nhpmDiagnosisName = value; }
        }

        public string admissionDate
        {
            get { return _admissionDate; }
            set { _admissionDate = value; }
        }

        public string treatmentDate
        {
            get { return _treatmentDate; }
            set { _treatmentDate = value; }
        }

        public string dischargeDate
        {
            get { return _dischargeDate; }
            set { _dischargeDate = value; }
        }

        public string treatingDoctorRegNo
        {
            get { return _treatingDoctorRegNo; }
            set { _treatingDoctorRegNo = value; }
        }

        public string treatingDoctorName
        {
            get { return _treatingDoctorName; }
            set { _treatingDoctorName = value; }
        }

        public string treatingDoctorQualification
        {
            get { return _treatingDoctorQualification; }
            set { _treatingDoctorQualification = value; }
        }

        public string trnAmount
        {
            get { return _trnAmount; }
            set { _trnAmount = value; }
        }

        public string trnStatus
        {
            get { return _trnStatus; }
            set { _trnStatus = value; }
        }

        public string trnEventDate
        {
            get { return _trnEventDate; }
            set { _trnEventDate = value; }
        }

        public string trnDetails
        {
            get { return _trnDetails; }
            set { _trnDetails = value; }
        }

        public string aadharVerifiedYN
        {
            get { return _aadharVerifiedYN; }
            set { _aadharVerifiedYN = value; }
        }

        public string enhancementFlag
        {
            get { return _enhancementFlag; }
            set { _enhancementFlag = value; }
        }

        public string PACKAGE_PRO
        {
            get { return _PACKAGE_PRO; }
            set { _PACKAGE_PRO = value; }
        }

        public string PACKAGE_RATE
        {
            get { return _PACKAGE_RATE; }
            set { _PACKAGE_RATE = value; }
        }

        public string PACKAGE_PROC2
        {
            get { return _PACKAGE_PROC2; }
            set { _PACKAGE_PROC2 = value; }
        }

        public string PACKAGE_RATE2
        {
            get { return _PACKAGE_RATE2; }
            set { _PACKAGE_RATE2 = value; }
        }

        public string PACKAGE_PROC3
        {
            get { return _PACKAGE_PROC3; }
            set { _PACKAGE_PROC3 = value; }
        }

        public string PACKAGE_RATE3
        {
            get { return _PACKAGE_RATE3; }
            set { _PACKAGE_RATE3 = value; }
        }

        public string PACKAGE_PROC4
        {
            get { return _PACKAGE_PROC4; }
            set { _PACKAGE_PROC4 = value; }
        }

        public string PACKAGE_RATE4
        {
            get { return _PACKAGE_RATE4; }
            set { _PACKAGE_RATE4 = value; }
        }

        public string PACKAGE_PROC5
        {
            get { return _PACKAGE_PROC5; }
            set { _PACKAGE_PROC5 = value; }
        }

        public string PACKAGE_RATE5
        {
            get { return _PACKAGE_RATE5; }
            set { _PACKAGE_RATE5 = value; }
        }

        public string PACKAGE_PROC6
        {
            get { return _PACKAGE_PROC6; }
            set { _PACKAGE_PROC6 = value; }
        }
        public string PACKAGE_PROC7
        {
            get { return _PACKAGE_PROC7; }
            set { _PACKAGE_PROC7 = value; }
        }
        public string PACKAGE_PROC8
        {
            get { return _PACKAGE_PROC8; }
            set { _PACKAGE_PROC8 = value; }
        }
        public string PACKAGE_PROC9
        {
            get { return _PACKAGE_PROC9; }
            set { _PACKAGE_PROC9 = value; }
        }
        public string PACKAGE_PROC10
        {
            get { return _PACKAGE_PROC10; }
            set { _PACKAGE_PROC10 = value; }
        }

        public string PACKAGE_RATE6
        {
            get { return _PACKAGE_RATE6; }
            set { _PACKAGE_RATE6 = value; }
        }

        public string PACKAGE_RATE7
        {
            get { return _PACKAGE_RATE7; }
            set { _PACKAGE_RATE7 = value; }
        }

        public string PACKAGE_RATE8
        {
            get { return _PACKAGE_RATE8; }
            set { _PACKAGE_RATE8 = value; }
        }

        public string PACKAGE_RATE9
        {
            get { return _PACKAGE_RATE9; }
            set { _PACKAGE_RATE9 = value; }
        }

        public string PACKAGE_RATE10
        {
            get { return _PACKAGE_RATE10; }
            set { _PACKAGE_RATE10 = value; }
        }

        public string RESET_REFNO
        {
            get { return _resetRefNo; }
            set { _resetRefNo = value; }
        }

        public string HISTORYID
        {
            get { return _historyId; }
            set { _historyId = value; }
        }

        #endregion
    }
    public class PatientMedicalAdditionalDetails
    {
        public PatientMedicalDetail patientMedicalDetail { get; set; }
        public PPNPatientAdditionalInfo patientAdditionalInfo { get; set; }
    }
    public class PatientHospAdditionalDetails
    {
        public HospitalDetails hospitalDetails { get; set; }
        public PPNPatientAdditionalInfo patientAdditionalInfo { get; set; }
    }
    public class PreAuthAllDetails
    {
        public PatientInfoDetails PatientInfoDetails { get; set; }
        public PatientMedicalDetail PatientMedicalDetail { get; set; }
        public HospitalDetails HospitalDetails { get; set; }
        public TPADetails TPADetails { get; set; }
        public PPNPatientAdditionalInfo PPNPatientAdditionalInfo { get; set; }
        public string refNo { get; set; }
        public string jsonPmjay { get; set; }
        public string jsonPmjayNew { get; set; }

    }
    public class PatientDetails
    {
        //[Key]
        public string PID { get; set; }  // Unique identifier for the patient

        public string PNAME { get; set; }
        public string PR_SEX { get; set; }
        public DateTime PR_DOB { get; set; }
        public string PR_CORP { get; set; }
        public string PR_CORPID { get; set; }
        public string PR_INSURANCE { get; set; }
        public string PR_TPA { get; set; }
        public string PR_TPAID { get; set; }
        public string PR_MOBILE { get; set; }
        public string PR_PHONE { get; set; }
        public string PR_PATIENTTYPE { get; set; }
        public string PR_BLOODGROUP { get; set; }
        public string PR_POLTYPE { get; set; }
        public string PR_POLNO { get; set; }
        public string USERID { get; set; }
        public DateTime DATETIME1 { get; set; }
        public string PR_ADD { get; set; }
        public string PR_MAILID { get; set; }
        public string EMPLOYEEID { get; set; }
        public string EMPLOYEENAME { get; set; }
        public string RELATION { get; set; }
        public string TPACODE { get; set; }
        public int PR_AGE { get; set; }
        public string CITY { get; set; }
        public string COUNTRY { get; set; }
        public string POSTCODE { get; set; }
        public string MARITALSTATUS { get; set; }
        public string LASTPOSTEDBY { get; set; }
        public string TPAZONE { get; set; }
        public string PHOTOIDCARD { get; set; }
        public string PAYMENTMETHOD { get; set; }
        public decimal REGFEE { get; set; }
        public string HOSPCODE { get; set; }
        public string PHOTO { get; set; }
        public string PR_AGE_IN { get; set; }
        public DateTime IMDATE { get; set; }
        public DateTime ECARDDATE { get; set; }
        public string SENDBY { get; set; }
        public DateTime CARDPRINTDATE { get; set; }
        public string PRINTBY { get; set; }
        public DateTime CARDSMSDATE { get; set; }
        public string SMSBY { get; set; }
        public string HISTORYID { get; set; }
        public string BEDID { get; set; }
        public string RID { get; set; }
        public string WID { get; set; }
        public string MDID { get; set; }
        public string SID { get; set; }
        public string PTYPE { get; set; }
        public DateTime PADMITDATE { get; set; }
        public DateTime EXPDISCHARGEDATE { get; set; }
        public decimal ADVPAYED { get; set; }
        public string REFERREDBY { get; set; }
        public string ADMISSIONAILMENT { get; set; }
        public string PRESENTAILMENTDURATION { get; set; }
        public string PRESENTAILMENTHISTORY { get; set; }
        public string CLINICALFINDINGS { get; set; }
        public string PRESENRAILMENTCOMPLICATION { get; set; }
        public string PDD1 { get; set; }
        public string PDD2 { get; set; }
        public string PDD3 { get; set; }
        public string PDD4 { get; set; }
        public string ICD1 { get; set; }
        public string ICD2 { get; set; }
        public string ICD3 { get; set; }
        public string ICD4 { get; set; }
        public string INVESTIGATIONS { get; set; }
        public string IC { get; set; }
        public string MEDICALMGM { get; set; }
        public string SURGICALMGM { get; set; }
        public string OTHERS { get; set; }
        public string CPT1 { get; set; }
        public string CPT2 { get; set; }
        public string CPT3 { get; set; }
        public string CPT4 { get; set; }
        public string CPT5 { get; set; }
        public string REFERRERNOTES { get; set; }
        public string DIAGNOSIS { get; set; }
        public string THERAPY { get; set; }
        public string BP { get; set; }
        public string CVS { get; set; }
        public string PA { get; set; }
        public string RS { get; set; }
        public string HT { get; set; }
        public DateTime HTDATE { get; set; }
        public string HTDESC { get; set; }
        public string DIABETIC { get; set; }
        public DateTime DIABETICDATE { get; set; }
        public string DIABETICDESC { get; set; }
        public string HEART { get; set; }
        public DateTime HEARTDATE { get; set; }
        public string HEARTDESC { get; set; }
        public string ASTHAMA { get; set; }
        public DateTime ASTHAMADATE { get; set; }
        public string ASTHAMADESC { get; set; }
        public string OTHDISEASES { get; set; }
        public DateTime OTHDISEASESDATE { get; set; }
        public string OTHDISEASESDESC { get; set; }
        public string G { get; set; }
        public string P { get; set; }
        public string L { get; set; }
        public DateTime LMP { get; set; }
        public DateTime EDD { get; set; }
        public string EXPECTED { get; set; }
        public string INJURYCAUSE { get; set; }
        public DateTime ACCIDENTDATE { get; set; }
        public string DOCCERTIFICATE { get; set; }
        public string DRUGSINTOXICATION { get; set; }
        public string STATUS { get; set; }
        public string REGNO { get; set; }
        public string consultant { get; set; }
        public string MOBILE { get; set; }
    }
    public class HISSbumittedInfo
    {
        public string RefNo { get; set; }
        public int History_Id { get; set; }
        public decimal App_Amt { get; set; }
        public string App_Amt_In_Words { get; set; }
        public string Remarks { get; set; }
        public string Validation_Severity { get; set; }
        public string Cancelletion_Type { get; set; }
        public string Validation_Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }
    }
    public class Insurance
    {
        public string EntityCode { get; set; }
        public string EntityName { get; set; }
        public string ISSMS { get; set; }
        public string HNO { get; set; }
        public string LOC { get; set; }
        public string Street { get; set; }
    }

    #region Discharge Classes
    public class FinalPreAuthDischargeDetails
    {
        public string Refno { get; set; }
        public string DischargeDate { get; set; }
        public string CreatedBy { get; set; }
        public string Userrole { get; set; }
        public string DischargeType { get; set; }
        public string DeathDate { get; set; }
        public string DischargeDoc { get; set; }
        public string DeathDoc { get; set; }
    }
    public class PreauthDischargeLAMADAMADetails
    {
        public string RefNo { get; set; }
        public string CaseType { get; set; }
        public string LamaDamaType { get; set; }
        public string Particulars { get; set; }
        public string CreatedBy { get; set; }
    }
    public class PreauthDischargeFollowUpDetails
    {
        public string Refno { get; set; }
        public string FollowupDate { get; set; }
        public string FollowupAdvise { get; set; }
        public string CreatedBy { get; set; }
    }
    public class PreauthDischargeTreatmentDetails
    {
        public string Refno { get; set; }
        public string TreatmentStatus { get; set; }
        public string PatientStatus { get; set; }
        public string AadhaarVerifies { get; set; }
        public string Treatement_photo { get; set; }
        public string CreatedBy { get; set; }
        public string AadhaarNo { get; set; }
    }
    public class DeletePreauthDraftRequest
    {
        public string RefNo { get; set; }
        public string DeletedBy { get; set; }
        public string IPAddress { get; set; }
    }
    //public class ApiResponse
    //{
    //    public string Message { get; set; }
    //}
    #endregion


    public class PreauthRequest
    {
        public string REFNO { get; set; }
        public string HOSPREQUEST { get; set; }
        public string PREAUTHSTATUS { get; set; }
        public string CLAIMSTATUS { get; set; }
    }
    [Serializable]
    public class PackageDescription
    {
        public string SpecialityId { get; set; }
        public string SpecialityName  { get; set; }
        public string Pkgcode { get; set; }
        public string ProcedureCode { get; set; }
        public string ProcedureDescription { get; set; }
        public string GovtProc { get; set; }
        public string Mapping { get; set; }
        public string PublicHospitalRates { get; set; }
        public string PrivateHospitalRates { get; set; }
        public string StratificationCriteria { get; set; }
        public string ImplantCriteria { get; set; }
        public string MultipleProcedures { get; set; }
        public string SpecialConditions { get; set; }
        public string ReservationPublicHospitals { get; set; }
        public string ReservationTertiaryHospitals { get; set; }
        public string LevelofCare { get; set; }
        public string Los { get; set; }
        public string AutoApproved { get; set; }
        public string ProcedureLabel { get; set; }
        public string SpecialConditionPopUp { get; set; }
        public string SpecialConditionsRule { get; set; }
        public string EnhancementApplicable { get; set; }
        public string MedicalOrSurgical { get; set; }
        public string DayCareProcedure { get; set; }
        public string ReservedProcedure { get; set; }
        public string IsIncentive { get; set; }
        public string PackageName { get; set; }
        public string AddOnCodes { get; set; }
    }
    public class PackageDetails
    {
        public string PrefixText { get; set; }
        public int Count { get; set; }
        public string SpecialityId { get; set; }
        public string PackageId { get; set; }
        public string PayerCode { get; set; }
        public string ProviderCode { get; set; }
        public string MedicalOrSurgical { get; set; }
        public string isGoveHosp { get; set; }
    }
}
