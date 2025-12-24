using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
   public  class ProcedureRequest
    {
        public string refno { get; set; }
        public int Hid { get; set; }
        public List<Procedure> Procedure { get; set; }
        public string treatmentCost { get; set; }
        public string treatmentCostWrds { get; set; }
    }
    public class Procedure
    {
        public string Speciality { get; set; }
        public string SpecialityID { get; set; }
        public string Package { get; set; }
        public string PackageCode { get; set; }
        public string ProcedureName { get; set; }
        public string ProcedureType { get; set; }
        public string ProcedureCode { get; set; }
        public decimal PackageCost { get; set; }
        public int NoOfDays { get; set; }
        public decimal PackageSubTotal { get; set; }
        public string StratificationCode{get;set;}
        public string StratificationDesc { get; set; }
        public string SubStratificationDesc { get; set; }
        public decimal StratificationAmt { get; set; }
        public decimal SubStratificationAmt { get; set; }
        public decimal ImplantCost { get; set; }
        public string ImplantName { get; set; }
        public string ImplantCode { get; set; }
        public List<Doctor> Doctors { get; set; }
        public List<SubProcedure> SubProcedures { get; set; }
        public int IsDeletable { get; set; }
    }

    public class Doctor
    {
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string RegistrationNo { get; set; }
        public string MobileNo { get; set; }
        public string Speciality { get; set; }
        public string SpecialityId { get; set; }
        public string ProcedureCode { get; set; }
        public int IsDeletable { get; set; }
    }

    public class SubProcedure
    {
        public string ProcName { get; set; }
        public string ProcCode { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
    }
    public class AddonOrStratification
    {
        public string refno { get; set; }
        public int Hid { get; set; }
        public string ProcedureCode { get; set; }
        public string SubProcCode { get; set; }
        public string SubProcName { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
    }

    public class DoctorInfo
    {
        public string refno { get; set; }
        public int hid { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string RegistrationNo { get; set; }
        public string MobileNo { get; set; }
        public string ProcedureCode { get; set; }
    }

    public class PackageInfo
    {
        public string refno { get; set; }
        public int hid { get; set; }
        public string Speciality { get; set; }
        public int SpecialityID { get; set; }
        public string Package { get; set; }
        public string PackageCode { get; set; }
        public string ProcedureCode { get; set; }
        public string ProcedureName { get; set; }
        public decimal PackageCost { get; set; }
        public int NoOfDays { get; set; }
        public decimal PackageSubTotal { get; set; }
    }
    public class Procedure_DoctorDetails
    {
        public List<List<object>> Data { get; set; }
        public string Message { get; set; }
    }
}
