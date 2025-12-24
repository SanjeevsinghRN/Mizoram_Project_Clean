using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
    public class PreauthCommon
    {
    }
    public class preauthclass
    {


        #region PROPERTY
        public string NK48BeneficiaryRefNo { get; set; }       
        public string REFNO { get; set; }  

        public string PR_NAME { get; set; }
        
        public string PR_SEX { get; set; }
        
        public string PR_CORP { get; set; }
       

        public string PR_CORPID { get; set; }
        

        public string PR_TPA { get; set; }
       

        public string PR_TPAID { get; set; }
        

        public string PR_MOBILE { get; set; }
        

        public string PR_POLTYPE { get; set; }
        
        public string PR_POLNO { get; set; }
        

        public string USERID { get; set; }
       

        public string DATETIME1 { get; set; }
        

        public string PR_ADD { get; set; }
        

        public string PR_MAILID { get; set; }
        
        public string EMPLOYEENAME { get; set; }
        

        public string RELATION { get; set; }
        

        public string TPACODE { get; set; }
        
        public string PR_AGE { get; set; }
       

        public string CITY { get; set; }
       

        public string COUNTRY { get; set; }
        
        public string POSTCODE { get; set; }
        

        public string MAILSTATUS { get; set; }
        

        public string LASTPOSTEDBY { get; set; }
       

        public string TPAZONE { get; set; }
       

        public string PR_INSCOMP { get; set; }
        

        public string TOKEN_VAL { get; set; }
        

        public string DATETIME_NEW { get; set; }
        

        public string DATE_REPORTING_NWH { get; set; }
        

        public string MARITAL_STATUS { get; set; }
        
        public string IS_CHILD { get; set; }
       

        public string DATE_OF_BIRTH { get; set; }
        

        public string REFERAL_TYPE { get; set; }
        

        public string DATE_OF_REFERAL { get; set; }
        
        public string REFERRER_REMARKS { get; set; }
       
        public string REFERRER_ID { get; set; }
       

        public int ENROLMENTTYPE { get; set; }
        
        //Added by Karthick Aadhar Card No on 19/01/2015
        public string AADHARCARDNO { get; set; }
        
        public string AADHAARSEEDING { get; set; }
        
        public int PMJAYFLAG { get; set; }      

        public string trnEventDate { get; set; }
        
        #endregion
        

        #region PROPERTY
        public string IP_OPNO { get; set; }
        public string ADAILMENT { get; set; }
       
        public string DURADALIMENT { get; set; }       

        public string EARHISOFAILMENT { get; set; }     

        public string RELAVENTCLINFIND { get; set; }
       
        public string ANYPREDIS { get; set; }
        

        public string PDIAGNOSIS1 { get; set; }
       

        public string ICD1 { get; set; }
       

        public string PDIAGNOSIS2 { get; set; }
        

        public string ICD2 { get; set; }
        
        public string PDIAGNOSIS3 { get; set; }
        

        public string ICD3 { get; set; }
        

        public string PDIAGNOSIS4 { get; set; }
       
        public string ICD4 { get; set; }
        

        public string PDIAGNOSIS5 { get; set; }
        

        public string ICD5 { get; set; }
        

        public string INVESTIGATION { get; set; }
        

        public string CPTCODE1 { get; set; }
        
        public string INTENSIVECARE { get; set; }
        

        public string CPTCODE2 { get; set; }
        

        public string MEDICALMANGEMENT { get; set; }
        

        public string CPTCODE3 { get; set; }
       
        public string SURGICALMANAGEMENT { get; set; }
        
        public string CPTCODE4 { get; set; }
        
        public string PROPOSEDOTHERS { get; set; }
        

        public string CPTCODE5 { get; set; }
       

        public string BP { get; set; }
        

        public string CSV { get; set; }
       

        public string PA { get; set; }
        
        public string RS { get; set; }
       

        public string HYPERTENSION { get; set; }
        

        public string DIABETICS { get; set; }
       

        public string HEARTDISEASE { get; set; }
       

        public string COPD { get; set; }
       

        public string ASTHMA { get; set; }
       

        public string STD { get; set; }
        

        public string PREOTHERS { get; set; }
       

        public string CAUSEOFINJURY { get; set; }
        

        public string DATEOFINJURY { get; set; }
        

        public string FIR { get; set; }
       

        public string ALCOHOL_DRUGS { get; set; }
        

        public string G { get; set; }
        

        public string P { get; set; }
        

        public string L { get; set; }
        

        public string A { get; set; }
        

        public string LMP { get; set; }
       

        public string EDD { get; set; }
        

        public string EXPECTED { get; set; }
        

        public string TREATMENT_TYPE { get; set; }        

        public string TEMPERATURE { get; set; }      

        public string INJURYCATEGORY { get; set; }
        
        #endregion
       

        #region PROPERTY
        public string ADATE { get; set; }
        

        public string DDATE { get; set; }
       

        public string DURSTAY { get; set; }
        
        public string ROOMTYPE { get; set; }
        

        public string ROOMRENT1 { get; set; }
       

        public string MEDICINE { get; set; }
       

        public string SEREXPENCIES { get; set; }
        

        public string TREATDOCTOR { get; set; }
        

        public string DOCPHNNO { get; set; }
       

        public string HOSPREQUEST { get; set; }
        

        public string DOCFEES { get; set; }
        

        public string INVCHARGES { get; set; }
        

        public string OTHERS { get; set; }
        

        public string TREATMENTCOST { get; set; }
      

        public string TCINWORDS { get; set; }
       

        public string HOSPNAME { get; set; }
       

        public string CASESHEET { get; set; }
        

       

        public string PATIENTID { get; set; }
        

        public string CLAIMSUBTIME { get; set; }
       

        public string HOSPCLAIMREQ { get; set; }
       

        public string HIST_TABLE_SIZE { get; set; }
        

        public string CLAIM_HIST_TABLE_SZ { get; set; }
       

        public string PACKAGE_PRO { get; set; }
       

        public string PACKAGE_RATE { get; set; }
       

        public string IMPLANTNAME { get; set; }
        

        public string EXPECTED_DATE_SURGERY { get; set; }
       
        public string COUNSELING_DOCTOR_REMARKS { get; set; }
       

        public int DURATION_STAY_ICU { get; set; }
       

        public int DURATION_STAY_ROOM { get; set; }
       

        public string PKG_CATEGORY1 { get; set; }
        

        public string DOCT_QUALIFICATION { get; set; }
        

        public string CommiteAppFile { get; set; }
       

        public string TREATDOCTOR_DESIGN { get; set; }
       
        public string FOLLOWUPDATE { get; set; }
        
        public string TREATDOCTOR2 { get; set; }
        
        public string TREATDOCTOR_DESIGN2 { get; set; }
      
        public string DOCREGNO2 { get; set; }
       
        public string DOCPHNNO2 { get; set; }
        

        public string TREATDOCTOR3 { get; set; }
       
        public string TREATDOCTOR_DESIGN3 { get; set; }
        
        public string DOCREGNO3 { get; set; }
      
        public string DOCPHNNO3 { get; set; }
        

        public string PACKAGE_PRO_NOOFSTAY { get; set; }
       
        public string PACKAGE_PRO_SUB_TOTAL { get; set; }
        

        public string PACKAGE_PRO_NOOFSTAY_FLAG { get; set; }
        

        public string PACKAGE_PRO_NOOFSTAY_COUNT { get; set; }
       
        #endregion
     

        #region PROPERTY
       
        public string PREAUTHSTATUS { get; set; }
      

        public string AUTHRIZATIONNO { get; set; }
       

        public string TPARESPONSE { get; set; }
        

        public string APPAMOUNT { get; set; }
       

        public string APPAMOUNTWORDS { get; set; }
     
        public string APPROVEDBY { get; set; }
       

        public string REMARKS { get; set; }
       

        public string ROOMRENT { get; set; }
        

        public string DOCTORFEE { get; set; }
       

      //  public string OTHERS { get; set; }
        

        public string UPLOADEDTIME { get; set; }
      

        public string AUTHORIZEDTIME { get; set; }
        

        public string TIMEDIFF { get; set; }
        

        public string HOSPCODE { get; set; }
       

        public string TPANAME { get; set; }
        

        public string CLAIMPROTIME { get; set; }
        

        public string CLAIMAPPAMOUNT { get; set; }
       

        public string CLAIMRESPSTATUS { get; set; }
       

        public string CLAIMSTATUS { get; set; }
        

        public string TOTALAPPAMOUNT { get; set; }
        

        public string CLAIMNUM { get; set; }
       

        public string CLAIMAPPAMTINWORDS { get; set; }
        

        public string CLAIM_ROOMRENT { get; set; }
        

        public string CLAIM_CAPDOCFEE { get; set; }
        

        public string CLAIMAPPROVER { get; set; }
       

        public string CLAIM_OTHERS { get; set; }
        
        public string CLAIM_REMARKS { get; set; }
       

        public string DISP_CLINICS { get; set; }
        

        public string ADVISEDBY { get; set; }
       

        public string CLAIMNO { get; set; }
        

        public string TPA_FILENO { get; set; }
        

        public string ICUCAP { get; set; }
        

        public string AUTHORIZEDTIME_NEW { get; set; }
        
        #endregion
       

        #region PROPERTY
        

        public string MEMBCATEGORY { get; set; }
        

        public string EMPCATEGORY { get; set; }
       

        public string DISTRICT { get; set; }
        

        public string STATE { get; set; }
        

        public string DOCSPECIALITY { get; set; }
        

        public string PACKAGE_PROC2 { get; set; }
        

        public string PACKAGE_RATE2 { get; set; }
        

        public string PACKAGE_PROC3 { get; set; }
        

        public string PACKAGE_RATE3 { get; set; }
       

        public string PACKAGE_PROC4 { get; set; }
       
        public string PACKAGE_RATE4 { get; set; }
        

        public string PACKAGE_PROC5 { get; set; }
        
        public string PACKAGE_PROC6 { get; set; }
        
        public string PACKAGE_PROC7 { get; set; }
        
        public string PACKAGE_PROC8 { get; set; }
        
        public string PACKAGE_PROC9 { get; set; }
       
        public string PACKAGE_PROC10 { get; set; }
       
        public string PACKAGE_PROC11 { get; set; }
        
        public string PACKAGE_PROC12 { get; set; }
       
        public string PACKAGE_PROC13 { get; set; }
        
        public string PACKAGE_PROC14 { get; set; }
       
        public string PACKAGE_PROC15 { get; set; }
        
        public string PACKAGE_PROC16 { get; set; }
       
        public string PACKAGE_PROC17 { get; set; }
        
        public string PACKAGE_PROC18 { get; set; }
       
        public string PACKAGE_PROC19 { get; set; }
        
        public string PACKAGE_PROC20 { get; set; }
       

        public string PACKAGE_RATE5 { get; set; }
       

        public string PACKAGE_RATE6 { get; set; }
        

        public string PACKAGE_RATE7 { get; set; }
        

        public string PACKAGE_RATE8 { get; set; }
        

        public string PACKAGE_RATE9 { get; set; }
       

        public string PACKAGE_RATE10 { get; set; }
        
        public string PACKAGE_RATE11 { get; set; }
        

        public string PACKAGE_RATE12 { get; set; }
       

        public string PACKAGE_RATE13 { get; set; }
        

        public string PACKAGE_RATE14 { get; set; }
        

        public string PACKAGE_RATE15 { get; set; }
        

        public string PACKAGE_RATE16 { get; set; }
        

        public string PACKAGE_RATE17 { get; set; }
        

        public string PACKAGE_RATE18 { get; set; }
        

        public string PACKAGE_RATE19 { get; set; }
        

        public string PACKAGE_RATE20 { get; set; }
        


        public string PULSE { get; set; }
        

        public string FIELD_DOCTOR { get; set; }
       

        public string FIELD_REMARKS { get; set; }
       

        public string FIELD_REPORT { get; set; }
        

        public string REPORTTIME { get; set; }
        

        public string REPORTBY { get; set; }
        

        public string REFERRER_TYPE { get; set; }
       

        public string REFERRER_REM { get; set; }
        
        public string ASSIGNED_DOCTOR { get; set; }
        

        public string ASSIGNED_REMARKS { get; set; }
       

        public string ASSIGNEDTIME { get; set; }
        

        public string ASSIGNEDBY { get; set; }
       

        public string FIELD_DOCTORID { get; set; }
        

        public string ASSIGNED_DOCTORID { get; set; }
       
        public string FVSTATUS { get; set; }
       

        public string APVR_AMT { get; set; }
       

        public string APVR_AMTWORDS { get; set; }
       

        public string APVR_STATUS { get; set; }
       

        public string APVR_REMARKS { get; set; }
       

        public string APVR_BY { get; set; }
        

        public string APVR_TIME { get; set; }
        

        public String CMO_AMT { get; set; }
       

        public string CMO_AMTWORDS { get; set; }
        
        public string CMO_STATUS { get; set; }
        

        public string CMO_REMARKS { get; set; }
        
        public string CMO_BY { get; set; }
       
        public string CMO_TIME { get; set; }
        

        public string CNS { get; set; }
        

        public string CONGENT_DISEASE { get; set; }
       

        public string CONSANG_MARRIAGE { get; set; }
        
        public string FAMILYTYPE { get; set; }
        

        public string FAMILYCARDTYPE  { get; set; }

        public string PRESENTILLNESSDUETO { get; set; }
        

        public string TYPEOFANESTHESIA { get; set; }
        

        public string VILLAGE { get; set; }
        
        public string SMOKING { get; set; }
        

        public string EPILEPSY { get; set; }
       

        public string CANCER { get; set; }
        

        public string ARTHRITIS { get; set; }
        
        public String DUTYDOC_CHARGES { get; set; }
      

        public String NURSE_CHARGES { get; set; }
       

        public String ICU_CHARGES { get; set; }
        

        public String SURGEON_CHARGES { get; set; }
       
        public String ASSTSURGEON_CHARGES { get; set; }
       
        public String ANESTHESIA_CHARGES { get; set; }
       

        public String IMPLANT_CHARGES { get; set; }
       

        public String CONSUMABLES_CHARGES { get; set; }
       

        public String DIET_CHARGES { get; set; }
        

        public String BEDSIDE_CHARGES { get; set; }
       

        public String NURSE_CAP { get; set; }
        

        public String DUTYDOC_CAP { get; set; }
       

        public String ASSTSURGEON_CAP { get; set; }
       
        public String ANESTHESIA_CAP { get; set; }
        

        public String OT_CAP { get; set; }
       
        public String MEDICINE_CAP { get; set; }
       

        public String INVESTIGATION_CAP { get; set; }
       

        public String SURGEON_CAP { get; set; }
        
        public String BEDSIDE_CAP { get; set; }
       

        public String CONSUMABLES_CAP { get; set; }


        public String DIET_CAP { get; set; }
       

        public string COPAYMENT { get; set; }
        
        public string COPAYMENT_TYPE { get; set; }
        

        public String COPAYMENT_PERC { get; set; }
        

        public String COPAYMENT_AMT { get; set; }
       

        public string COPAYMENT_REMARKS { get; set; }
        

        public String OT_PACKAGECAP { get; set; }
        

        public String DUR_STAY_CAP { get; set; }
        

        public string TREATMENT_PLAN { get; set; }
        

        public string ROOMTYPE_TPA { get; set; }
        

        public string ICD10_TPA { get; set; }
        

        public string PREM_RECIEPTNO { get; set; }
        

        public string PATIENT_OCCUPATION { get; set; }
        

        public string EMP_OCCUPATION { get; set; }
       

        public String EMP_ANNUALINCOME { get; set; }
        

        public string EMPLOYER_VILLAGE { get; set; }
        

        public string EMPLOYER_TALUK { get; set; }
        

        public string EMPLOYER_DISTRICT { get; set; }
        

        public string PATIENT_PHONE { get; set; }
        

        public string MLC_NONMLC { get; set; }    

        

        public string PKG_CATEGORY2 { get; set; }
        

        public string PKG_CATEGORY3 { get; set; }
        
        public string PKG_CATEGORY4 { get; set; }
       

        public string PKG_CATEGORY5 { get; set; }
       

        public string INT_MSG_STATUS { get; set; }
        

        public string INT_MSG_LASTPOSTEDBY { get; set; }
        

        public string PKG_SPECIALITY1 { get; set; }
        

        public string PKG_SPECIALITY2 { get; set; }
        

        public string PKG_SPECIALITY3 { get; set; }
        

        public string PKG_SPECIALITY4{ get; set; }

        public string PKG_SPECIALITY5        { get; set; }

        public string PACKAGE_PROC2_NOOFSTAY        { get; set; }
        public string PACKAGE_PROC2_SUB_TOTAL        { get; set; }
        public string PACKAGE_PROC2_NOOFSTAY_FLAG        { get; set; }

        public string PACKAGE_PROC3_NOOFSTAY        { get; set; }
        public string PACKAGE_PROC3_SUB_TOTAL        { get; set; }
        public string PACKAGE_PROC3_NOOFSTAY_FLAG        { get; set; }
        public string PACKAGE_PROC4_NOOFSTAY   { get; set; }
        public string PACKAGE_PROC4_SUB_TOTAL        { get; set; }
        public string PACKAGE_PROC4_NOOFSTAY_FLAG        { get; set; }

        public string PACKAGE_PROC5_NOOFSTAY        { get; set; }
        public string PACKAGE_PROC6_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC7_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC8_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC9_NOOFSTAY        { get; set; }
        public string PACKAGE_PROC10_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC11_NOOFSTAY        { get; set; }
        public string PACKAGE_PROC12_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC13_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC14_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC15_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC16_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC17_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC18_NOOFSTAY        { get; set; }

        public string PACKAGE_PROC19_NOOFSTAY { get; set; }
       

        public string PACKAGE_PROC20_NOOFSTAY { get; set; }
        

        public string PACKAGE_PROC5_SUB_TOTAL { get; set; }
       
        public string PACKAGE_PROC5_NOOFSTAY_FLAG { get; set; }
        

        public string PACKAGE_PROC2_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC3_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC4_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC5_NOOFSTAY_COUNT { get; set; }
       

        public string PACKAGE_PROC6_SUB_TOTAL { get; set; }
       
        public string PACKAGE_PROC6_NOOFSTAY_FLAG { get; set; }
        
        public string PACKAGE_PROC6_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC7_SUB_TOTAL { get; set; }
       
        public string PACKAGE_PROC7_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC7_NOOFSTAY_COUNT { get; set; }
       

        public string PACKAGE_PROC8_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC8_NOOFSTAY_FLAG { get; set; }
        

        public string PACKAGE_PROC8_NOOFSTAY_COUNT { get; set; }
        
        public string PACKAGE_PROC9_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC9_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC9_NOOFSTAY_COUNT { get; set; }
       

        public string PACKAGE_PROC10_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC10_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC10_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC11_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC11_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC11_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC12_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC12_NOOFSTAY_FLAG { get; set; }
        

        public string PACKAGE_PROC12_NOOFSTAY_COUNT { get; set; }
       

        public string PACKAGE_PROC13_SUB_TOTAL { get; set; }
       
        public string PACKAGE_PROC13_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC13_NOOFSTAY_COUNT { get; set; }
       

        public string PACKAGE_PROC14_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC14_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC14_NOOFSTAY_COUNT { get; set; }
       

        public string PACKAGE_PROC15_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC15_NOOFSTAY_FLAG { get; set; }
        

        public string PACKAGE_PROC15_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC16_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC16_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC16_NOOFSTAY_COUNT { get; set; }
        
        public string PACKAGE_PROC17_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC17_NOOFSTAY_FLAG { get; set; }
        

        public string PACKAGE_PROC17_NOOFSTAY_COUNT { get; set; }
       

        public string PACKAGE_PROC18_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC18_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC18_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC19_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC19_NOOFSTAY_FLAG { get; set; }
       
        public string PACKAGE_PROC19_NOOFSTAY_COUNT { get; set; }
        

        public string PACKAGE_PROC20_SUB_TOTAL { get; set; }
        
        public string PACKAGE_PROC20_NOOFSTAY_FLAG { get; set; }
       

        public string PACKAGE_PROC20_NOOFSTAY_COUNT { get; set; }
       

        public string HIGHEND_REFNO { get; set; }
        

        #endregion
    }

    public class preauthclassResponse
    {
        public string refno { get; set; }
        public string status { get; set; }
    }
    public class browser
    {
        #region PROPERTY
        public string REFNO
        { get; set; }

        public string FILE1
        { get; set; }
        public string FILE2
        { get; set; }

        public string FILE3
        { get; set; }

        public string FILE4
        { get; set; }

        public string FILE5
        { get; set; }
        public string FILE6
        { get; set; }

        public string FILE7
        { get; set; }

        public string FILE8
        { get; set; }

        public string FILE9
        { get; set; }

        public string FILE10
        { get; set; }

        public string FILE11
        { get; set; }

        public string FILE12
        { get; set; }

        public string FILE13
        { get; set; }

        public string FILE14
        { get; set; }
        public string FILE15
        { get; set; }

        public string FILE16
        { get; set; }

        public string FILE17
        { get; set; }
        public string FILE18
        { get; set; }
        public string FILE19
        { get; set; }

        public string FILE20
        { get; set; }
        public string FILE21
        { get; set; }
        public string FILE22
        { get; set; }
        public string FILE23
        { get; set; }
        public string FILE24
        { get; set; }
        public string FILE25
        { get; set; }

        public string REMARKS1
        { get; set; }
        public string REMARKS2
        { get; set; }

        public string REMARKS3
        { get; set; }

        public string REMARKS4
        { get; set; }
        public string REMARKS5
        { get; set; }

        public string REMARKS6
        { get; set; }

        public string REMARKS7
        { get; set; }

        public string REMARKS8
        { get; set; }

        public string REMARKS9
        { get; set; }

        public string REMARKS10
        { get; set; }

        public string REMARKS11
        { get; set; }

        public string REMARKS12
        { get; set; }
        public string REMARKS13
        { get; set; }
        public string REMARKS14
        { get; set; }

        public string REMARKS15
        { get; set; }

        public string REMARKS16
        { get; set; }

        public string REMARKS17
        { get; set; }

        public string REMARKS18
        { get; set; }

        public string REMARKS19
        { get; set; }

        public string REMARKS20
        { get; set; }

        public string REMARKS21
        { get; set; }
        public string REMARKS22
        { get; set; }
        public string REMARKS23
        { get; set; }
        public string REMARKS24
        { get; set; }
        public string REMARKS25
        { get; set; }

        #endregion
    }
    public class getPreAuthInfo
    {
        public string policyno { get; set; }
        public string entitycode { get; set; }
    }
    public class FillPreAuth
    {
        public string memberid { get; set; }
        public string entitycode { get; set; }
        public string status { get; set; }
        public string claimsubmit { get; set; }
        public string claimhistory { get; set; }
    }
    public class FillAdvanceSearchGridView
    {
        public string hospcode { get; set; }
        public string tablename { get; set; }
        public string status { get; set; }
        public string username { get; set; }
        public string refno { get; set; }
        public string calender1 { get; set; }
        public string calender2 { get; set; }
        public string calender3 { get; set; }
        public string package { get; set; }
    }
    public class preauthcommon
    {
        public string refno { get; set; }
        public string historyid { get; set; }
    }

    public class CGHSPreauthValidation
    {
        public string userid { get; set; }
        public string valRemarks { get; set; }
        public string refno { get; set; }
        public string hid { get; set; }
        public string isexist { get; set; }
        public string cancellationType { get; set; }
    }
}
