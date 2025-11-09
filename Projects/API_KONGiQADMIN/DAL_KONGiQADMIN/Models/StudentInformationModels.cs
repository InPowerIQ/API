using DAL_KONGiQADMIN.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Models
{
    public class DtoGetStuSportPosInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }
    }
    public class DtoGetStuSportPosOutModel
    {
        [IDORStrLength]
        public string? SportPosID { get; set; }
        [StringLength(60)]
        public string? SportDesc { get; set; }
    }
    public class DtoGetAthleteInfoInModel : DtoBaseInModel
    {
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "20")]
        public string? StudentID { get; set; }
    }
    public class DtoGetAthleteInfoOutModel
    {
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }
        [IDORStrLength]
        public string? StuID { get; set; }
        [StringLength(60)]
        public string? Sport { get; set; }
        [StringLength(10)]
        public string? Gender { get; set; }
        [StringLength(60)]
        public string? PosDesc { get; set; }
        [StringLength(100)]
        public string? Height { get; set; }
        [StringLength(60)]
        public string? StuClass { get; set; }
        [IDORStrLength]
        public string? StuClassID { get; set; }
        [IDORStrLength]
        public string? SportPosID { get; set; }
        [IDORStrLength]
        public string? SportID { get; set; }
        [StringLength(4000)]
        public string? Email { get; set; }
        [IDORStrLength]
        public string? PtyID { get; set; }
        [StringLength(200)]
        public string? Cell { get; set; }
        [StringLength(1)]
        public string? HeightFt { get; set; }
        [StringLength(2)]
        public string? HeightInches { get; set; }
        [StringLength(200)]
        public string? CellPhone { get; set; }
        [StringLength(200)]
        public string? ContactName { get; set; }
        [StringLength(60)]
        public string? ContactRelation { get; set; }
        [StringLength(200)]
        public string? HomePhone { get; set; }
        [StringLength(200)]
        public string? WorkPhone { get; set; }
        [IDORStrLength]
        public string? StuEmerContactID { get; set; }
        [IDORStrLength]
        public string? StuAttID { get; set; }
        [StringLength(10)]
        public string? CovidTestStatus { get; set; }
        [StringLength(1)]
        public string? AllowCovidSurEditFlag { get; set; }
        [StringLength(1)]
        public string? CovidSurClearFlag { get; set; }
        [StringLength(10)]
        public string? UnlockUser { get; set; }
        [StringLength(4000)]
        public string? ResetPwd { get; set; }
        [IDORStrLength]
        public string? PortUserID { get; set; }
        [StringLength(100)]
        public string? UserName { get; set; }
        [Range(int.MinValue, int.MaxValue)]
        public Decimal? HeightCentimeters { get; set; }
        [StringLength(200)]
        public string? FirstName { get; set; }
        [StringLength(200)]
        public string? LastName { get; set; }
        [StringLength(30)]
        public string? InviteFor { get; set; }
    }
    public class DtoGetUOMOutModel
    {
        [StringLength(60)]
        public string? UnitOfMeasurement { get; set; }
        [StringLength(60)]
        public string? WeightUOM { get; set; }
        [StringLength(60)]
        public string? HeightUOM { get; set; }
        [StringLength(60)]
        public string? WingspanUOM { get; set; }
    }
    public class DtoGetFileAttachmentsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }
    }
    public class DtoGetFileAttachmentsOutModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
        [StringLength(60)]
        public string? FileName { get; set; }
        [StringLength(60)]
        public string? AttDesc { get; set; }
    }
    public class DtoGetMedAlertsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }
    }
    public class DtoGetMedAlertsOutModel
    {
        [IDORStrLength]
        public string? AllergyID { get; set; }
        [IDORStrLength]
        public string? StuAllergyID { get; set; }
        [StringLength(60)]
        public string? AllergyType { get; set; }
        [StringLength(80)]
        public string? AllergyDesc { get; set; }
        [StringLength(4000)]
        public string? Comments { get; set; }
    }
    public class DtoUnlockUserInModel : DtoBaseInModel
     {
        [IDORStrLength]
        public string? PortUserID { get; set; }
     }
    public class DtoGetStrTrainingsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }
        [IDORStrLength]
        public string? SportID { get; set; }
    }
    public class DtoGetStrTrainingsOutModel
    {
        [IDORStrLength]
        public string? StrTgtID { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? Target { get; set; }

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [StringLength(60)]
        public string? DispDesc { get; set; }
    }
    public class DtoGetWgtHistGraphInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? DateRange { get; set; }

        [StringLength(30)]
        [AntiXssText]
        public string? UOM { get; set; }
    }
    public class DtoGetWgtHistGraphOutModel
    {
        [DataType(DataType.Date)]
        public DateTime? FromEntryDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ToEntryDate { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Decimal? FromWeightLbs { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Decimal? ToWeightLbs { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Decimal? FromWeightKgs { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Decimal? ToWeightKgs { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EntryDate { get; set; }

        [StringLength(15)]
        public string? EntrySource { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Decimal? WeightLbs { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Decimal? WeightKgs { get; set; }
    }
    public class DtoGetStrHistGraphInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StrTgtID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? DateRange { get; set; }
    }
    public class DtoGetStrHistGraphOutModel
    {
        [DataType(DataType.Date)]
        public DateTime? EnteredDate { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? Target { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? MaxTarget { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? MinTarget { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FromEntryDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ToEntryDate { get; set; }

        [StringLength(10)]
        public string? TargetUnit { get; set; }

        [StringLength(10)]
        public string? EntrySource { get; set; }
    }
    public class DtoMngUpdateCovidSurFlagInModel : DtoBaseInModel
    {
        [INPQStringLength(30)]
        [AntiXssText]
        public string? Mode { get; set; }
        [IDORStrLength]
        public string? PtyID { get; set; }
        [INPQStringLength(1)]
        [AntiXssText]
        public string? CovidSurClrFlag { get; set; }
    }
    public class DtoMngAthleteInfoInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

        [IDORStrLength]
        public string? SportPosID { get; set; }

        [IDORStrLength]
        public string? StuClassID { get; set; }

        [DataType(DataType.Date)]
        public string? BirthDate { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? Gender { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? HeightFt { get; set; }

        [INPQStringLength(2)]
        [AntiXssText]
        public string? HeightInches { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        [AntiXssText]
        public string? HeightCentimetres { get; set; }
    }
    public class DtoMngContactInfoInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [IDORStrLength]
        public string? PortUserID { get; set; }

        [IDORStrLength]
        public string? StuEmerConID { get; set; }

        [INPQStringLength(200)]
        [AntiXssText("PIIDec", "42")]
        public string? Cell { get; set; }

        [INPQStringLength(4000)]
        [AntiXssText("PIIDec", "4000")]
        public string? Email { get; set; }

        [INPQStringLength(200)]
        [AntiXssText("PIIDec", "40")]
        public string? ContactName { get; set; }

        [INPQStringLength(40)]
        [AntiXssText]
        public string? ContactRelation { get; set; }

        [INPQStringLength(200)]
        [AntiXssText("PIIDec", "20")]
        public string? CellPhone { get; set; }

        [INPQStringLength(200)]
        [AntiXssText("PIIDec", "20")]
        public string? HomePhone { get; set; }

        [INPQStringLength(200)]
        [AntiXssText("PIIDec", "20")]
        public string? WorkPhone { get; set; }
    }

    #region GetAllergyTypes  Start

    public class DtoGetAllergyTypesOutModel
    {
        [IDORStrLength]
        public string? AllergyID { get; set; }

        [StringLength(200)]
        public string? AllergyType { get; set; }

        [StringLength(200)]
        public string? AllergyDesc { get; set; }

        [StringLength(100)]
        public string? DisplaySeq { get; set; }

    }
    #endregion

    #region GetEditAlerts  Start
    public class DtoGetEditAlertsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuAllergyID { get; set; }

    }
    public class DtoGetEditAlertsOutModel
    {
        [IDORStrLength]
        public string? AllergyID { get; set; }

        [IDORStrLength]
        public string? StuAllergyID { get; set; }

        [StringLength(60)]
        public string? Allergy { get; set; }

        [StringLength(60)]
        public string? StuAllergyDesc { get; set; }

        [StringLength(4000)]
        public string? AllergyComment { get; set; }

        [StringLength(1)]
        public string? Confidential { get; set; }

        [StringLength(1)]
        public string? ApptEmrFlag { get; set; }

        [StringLength(1)]
        public string? AthleticFlag { get; set; }

        [StringLength(1)]
        public string? HealthFlag { get; set; }

        [StringLength(1)]
        public string? CounselingFlag { get; set; }

        [StringLength(10)]
        public string? ApplicationName { get; set; }
    }
    #endregion

    #region SendPortalUserInvite
    public class DtoSendPortalUserInviteInModel : DtoBaseInModel
    {
        [INPQStringLength(20)]
        [AntiXssText]
        public string? InviteType { get; set; }
        [IDORStrLength]
        [AntiXssText]
        public string? TargetPortUserID { get; set; }

        [INPQStringLength(100)]
        [AntiXssText]
        public string? UrlExpDateTimeZone { get; set; }

        [INPQStringLength(200)]
        public string? RequestingUrl { get; set; }

        [INPQStringLength(200)]
        public string? SelfRegBaseURL { get; set; }
    }

    #endregion

    public class DtoGetStudentListInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }

    }
    public class DtoGetStudentListOutModel
    {
        [StringLength(200)]
        public string? StudentID { get; set; }

        [StringLength(200)]
        public string? FirstName { get; set; }

        [StringLength(200)]
        public string? StudentName { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [StringLength(60)]
        public string? SportDesc { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

    }
}
