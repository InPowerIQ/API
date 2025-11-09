using DAL_KONGiQADMIN.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Models
{
    #region GetInjuryIncidents
    public class DtoGetInjuryIncidentsInModel : DtoBaseInModel
    {
        [INPQStringLength(100)]
        [AntiXssText("PIIDec", "20")]
        public string? StudentID { get; set; }
    }
    public class DtoGetInjuryIncidentsOutModel
    {
        [IDORStrLength]
        public string? InjIncID { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

        [StringLength(200)]
        public string? PtyName { get; set; }

        [StringLength(20)]
        public string? InjType { get; set; }

        [DataType(DataType.Date)]
        public DateTime? InjDate { get; set; }

        [IDORStrLength]
        public string? BodyPartID { get; set; }

        [IDORStrLength]
        public string? BodyAreaID { get; set; }

        [IDORStrLength]
        public string? PlayStatID { get; set; }

        [StringLength(60)]
        public string? BodyPart { get; set; }

        [StringLength(20)]
        public string? InjSide { get; set; }
    }
    #endregion

    #region GetTreatments
    public class DtoGetTreatmentsInModel : DtoBaseInModel
    {
        [INPQStringLength(10)]
        [AntiXssText]
        public string? Mode { get; set; }

        [INPQStringLength(200)]
        public string? TrmtModID { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? InjBillFlag { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? InjType { get; set; }
    }
    public class DtoGetTreatmentsOutModel
    {
        [IDORStrLength]
        public string? TrmtModID { get; set; }

        [StringLength(60)]
        public string? Treatment { get; set; }

        [StringLength(20)]
        public string? CPTCode { get; set; }

        [StringLength(20)]
        public string? TreatmentType { get; set; }

        [StringLength(10)]
        public string? UnitBased { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? UnitCost { get; set; }

        [StringLength(1)]
        public string? BillableFlag { get; set; }
    }
    #endregion

    #region GetAthleticTrainers
    public class DtoGetAthleticTrainersInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }
    }
    public class DtoGetAthleticTrainersOutModel
    {
        [IDORStrLength]
        public string? AthTrainerID { get; set; }

        [StringLength(200)]
        public string? TrainerName { get; set; }

        [IDORStrLength]
        public string? PortUserID { get; set; }
    }
    #endregion

    #region MngTreatmentHdrs
    public class DtoMngTreatmentHdrsInModel : DtoBaseInModel
    {
        [INPQStringLength(10)]
        [AntiXssText]
        public string? Mode { get; set; }

        [DataType(DataType.Date)]
        public string? TreatmentDate { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? MissedFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? PendingFlag { get; set; }

        [IDORStrLength]
        public string? AthDoctorIDSec { get; set; }

        [IDORStrLength]
        public string? AthDoctorIDPri { get; set; }

        [IDORStrLength]
        public string? InjIncID { get; set; }

        [IDORStrLength]
        public string? SportLocID { get; set; }

        [IDORStrLength]
        public string? DocOrderID { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [IDORStrLength]
        public string? AthTrainerID { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? InjSide { get; set; }

        [IDORStrLength]
        public string? BodyPartID { get; set; }

        [IDORStrLength]
        public string? BodyAreaID { get; set; }

        [IDORStrLength]
        public string? PlayStatID { get; set; }

        [IDORStrLength]
        public string? TreatHdrID { get; set; }
    }

    #endregion

    #region MngTreatmentDtls
    public class DtoMngTreatmentDtlsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? TreatDtlID { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? ProcCode { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? Modifier { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Units { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? TotalCosts { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? BillableFlag { get; set; }

        [INPQStringLength(int.MaxValue)]
        [AntiXssText]
        public string? Comments { get; set; }

        [IDORStrLength]
        public string? TreatHdrID { get; set; }

        [INPQStringLength(200)]
        public string? TrmtModID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Sets { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Repetitions { get; set; }

        [INPQStringLength(20)]
        [AntiXssText]
        public string? Resistance { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? UnitCost { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? UnitBasedBilling { get; set; }

        [DataType(DataType.Date)]
        public string? FromTime { get; set; }

        [DataType(DataType.Date)]
        public string? ToTime { get; set; }
        [Range(int.MinValue, int.MaxValue)]
        public Int64? TimedMinutes { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? Mode { get; set; }

        [INPQStringLength(10)]
        [AntiXssText]
        public string? SelMode { get; set; }

    }
    #endregion

    #region GetPrevTreatmentCheckIn

    public class DtoGetPrevTreatmentCheckInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }
    }


    public class DtoGetPrevTreatmentCheckInOutModel
    {
        [IDORStrLength]
        public string? StuTrmtChkID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CheckInDate { get; set; }

        [StringLength(60)]
        public string? GeoLocation { get; set; }

        [StringLength(4000)]
        public string? GeoLocAddress { get; set; }
    }

    #endregion

    #region MngStuTreatmentCheckIn

    public class DtoMngStuTreatmentCheckInInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }

        [INPQStringLength(50)]
        public string? GeoLoction { get; set; }

        [INPQStringLength(4000)]
        public string? GeoLoctionAddress { get; set; }
    }
    #endregion

    #region GetDecryptTreatmentID
    public class DtoDecryptTrmtIDInModel : DtoBaseInModel
    {
        [StringLength(50)]
        public string? TrmtModifierID { get; set; }
    }
    public class DtoDecryptTrmtIDOutModel
    {
        [StringLength(200)]
        public string? TrmtModID { get; set; }
    }
    #endregion
}
