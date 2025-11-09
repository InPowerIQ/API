/*---------------------------------------------------------------------------------------------
Who                                     When                               What 
-----------------------------------------------------------------------------------------------
Yoseph Asir                  	        24-Feb-2025             		   Initial
-----------------------------------------------------------------------------------------------*/

using DAL_KONGiQ.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Models
{
    #region GetMyTrustedDevice Start

    public class DtoGetTrustedDeviceOutModel
    {

        [StringLength(256)]
        public string? DeviceToken { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? LastLoginDatetime { get; set; }

        [StringLength(10)]
        public string? DeviceType { get; set; }

        [StringLength(60)]
        public string? DeviceModel { get; set; }

        [StringLength(60)]
        public string? DeviceName { get; set; }

        [StringLength(20)]
        public string? DeviceOS { get; set; }
    }

    #endregion

    #region DeleteTrustedDevice Start

    public class DtoDeleteTrustedDeviceInModel : DtoBaseInModel
    {

        [StringLength(4000)]
        [INPQRequired]
        public string? DeviceToken { get; set; }
    }

    #endregion

    #region ManageTFAcontactInfo
    public class DtoMngMyContactInfoInModel : DtoBaseInModel
    {
        [INPQStringLength(10)]
        [INPQRequired]
        public string? Mode { get; set; }

        [INPQRequired]
        [INPQStringLength(100)]
        [PasswordReq("PIIDec", "400")]
        public string? Password { get; set; }

        [INPQStringLength(1)]
        [INPQRequired]
        public string? ContactType { get; set; }

        [INPQStringLength(100)]
        [INPQRequired]
        [AntiXssText("PIIDec", "60")]
        public string? ContactInfo { get; set; }

    }
    public class DtoMngMyContactInfoOutModel
    {

        [StringLength(2000)]
        public string? DisplayInfo { get; set; }

        [StringLength(2000)]
        public string? ErrorMsg { get; set; }

    }
    #endregion

    #region ValMyTFACode
    public class DtoValMyTFACodeInModel : DtoBaseInModel
    {
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "10")]
        public string? AccessCode { get; set; }

        [INPQStringLength(1)]
        [INPQRequired]
        public string? Resendflag { get; set; }
    }
    #endregion

    #region SetStudent

    public class DtoSetStudentInModel : DtoBaseInModel
    {
        [Required]
        [IDORStrLength]
        public string? GrpInsID { get; set; }
    }

    #endregion

    #region GetParentStudentGuardian

    public class DtoGetParentStudentGuardianOutModel
    {
        [StringLength(120)]
        public string? GrpName { get; set; }

        [IDORStrLength]
        public string? ParStuAccessID { get; set; }

        [IDORStrLength]
        public string? ParGuarID { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [IDORStrLength]
        public string? GrpID { get; set; }

        [StringLength(120)]
        public string? StudentName { get; set; }

        [IDORStrLength]
        public string? GrpInsID { get; set; }

        [StringLength(1)]
        public string? ApprovedFlag { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Age { get; set; }

        [StringLength(1)]
        public string? ParentApprovalReq { get; set; }

    }
    #endregion
}
