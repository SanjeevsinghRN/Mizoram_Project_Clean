using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Reflection;

namespace RN.CLAIM_COMMON
{
    public class Enumerations
    {
        #region BIS - Module
        public enum BIS_LOGIN_TYPE
        {
            [Description("BENEFICIARY"), CharValue('B')]
            BENEFICIARY = 1,
            [Description("OPERATOR"), CharValue('O')]
            OPERATOR = 2
        }

        public enum BIS_ENROLLMENT_TYPE
        {
            [Description("CREATION_ENROLLMENT"), CharValue('C')]
            CREATION_ENROLLMENT = 1,
            [Description("VERIFICATION_ENROLLMENT"), CharValue('V')]
            VERIFICATION_ENROLLMENT = 2
        }
        public enum BIS_CHECKRECORD_BY
        {
            [Description("Aadhar_no")]
            Aadhar_no = 1,
            [Description("Mobile_no")]
            Mobile_no = 2,
            [Description("Source_ID")]
            Source_ID = 3,
            [Description("Created_by")]
            Created_by = 4
        }
        #endregion BIS - Module

        public enum PackageType
        {
            [Description("Regular Procedure")]
            Regular,

            [Description("Add - On Procedure")]
            AddOn,

            [Description("Stand Alone Procedure")]
            StandAlone,

            [Description("Follow-Up Procedure")]
            FollowUp,

            [Description("Stratification")]
            Stratification
        }
    }
    public class CharValueAttribute : Attribute
    {
        public char Value { get; }
        public CharValueAttribute(char value)
        {
            Value = value;
        }
    }
    
    public enum HospitalType
    {
        Private,
        Government
    }
}
