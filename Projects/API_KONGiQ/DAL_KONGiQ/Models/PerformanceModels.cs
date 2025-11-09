/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                         06-Mar-2025                         Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Models
{

    #region GetPerformanceDetails
    public class DtoGetPerformanceDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? CondTestID { get; set; }

    }

    public class DtoGetPerformanceDetailsOutModel
    {

        [IDORStrLength]
        public string? CondTestID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? TestDate { get; set; }

    }

    #endregion

    #region GetScheduledPerformanceDetails
    public class DtoGetScheduledPerformanceDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? CondTestID { get; set; }

        [IDORStrLength]
        public string? SchHdrID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActivityDate { get; set; }

    }

    public class DtoGetScheduledPerformanceDetailsOutModel
    {

        [StringLength(120)]
        public string? SchName { get; set; }

        [StringLength(60)]
        public string? TestDesc { get; set; }

        [DataType(DataType.Date)]
        public DateTime? TestDate { get; set; }

        [StringLength(125)]
        public string? CampDesc { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Attempts { get; set; }

        [StringLength(1)]
        public string? ConsecutiveFlag { get; set; }

    }

    #endregion

    #region GetPerformanceAttemptsDetails
    public class DtoGetPerformanceAttemptsDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? CondTestID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? TestDate { get; set; }

    }

    public class DtoGetPerformanceAttemptsDetailsOutModel
    {
        [StringLength(20)]
        public string? TestCode { get; set; }

        [IDORStrLength]
        public string? CondTestID { get; set; }

        [StringLength(60)]
        public string? DisplayDesc { get; set; }

        [StringLength(30)]
        public string? ResultFormatUOM { get; set; }

        [StringLength(30)]
        public string? UOM { get; set; }

        [StringLength(30)]
        public string? WeightUOM { get; set; }

        [StringLength(30)]
        public string? HeightUOM { get; set; }

        [StringLength(30)]
        public string? WingspansUOM { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? NumberOfAttempts { get; set; } //2

        [Range(int.MinValue, int.MaxValue)]
        public Int64? AttemptNum { get; set; } //4

        [StringLength(4000)]
        public string? ResultValue { get; set; } //number no length

        [StringLength(4000)]
        public string? Height { get; set; }

        [StringLength(4000)]
        public string? Weight { get; set; }

        [StringLength(4000)]
        public string? Wingspan { get; set; }

        [StringLength(4000)]
        public string? ReachValue { get; set; }

        [StringLength(4000)]
        public string? TouchValue { get; set; }

        [StringLength(4000)]
        public string? SpinebaseBeginValue { get; set; }

        [StringLength(4000)]
        public string? SpinebaseEndValue { get; set; }

        [StringLength(4000)]
        public string? SpinebaseDistance { get; set; }

        [IDORStrLength]
        public string? VideoAttId { get; set; }

        [StringLength(4000)]
        public string? BestScore { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? NumberOfReps { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? IntensityWeight { get; set; }

        [Range(double.MinValue, double.MaxValue)]
        public Decimal? IntensityWeightLbs { get; set; }

        [Range(double.MinValue, double.MaxValue)]
        public Decimal? IntensityWeightKgs { get; set; }

        [StringLength(1)]
        public string? GraphExistsFlag { get; set; }

        [IDORStrLength]
        public string? TestDtlId { get; set; }

        [StringLength(20)]
        public string? WeightLbs { get; set; }

        [StringLength(20)]
        public string? WeightKgs { get; set; }

        [StringLength(4000)]
        public string? ProAgility10 { get; set; }

        [StringLength(4000)]
        public string? ProAgility20 { get; set; }

        [StringLength(4000)]
        public string? ProAgilityTotal { get; set; }
    }

    #endregion

    #region GetPerformanceGraphDetails
    public class DtoGetPerformanceGraphDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? TestDtlId { get; set; }

    }

    public class DtoGetPerformanceGraphDetailsOutModel
    {
        [StringLength(30)]
        public string? Time { get; set; }

        [StringLength(30)]
        public string? Distance { get; set; }

        [StringLength(30)]
        public string? Acceleration { get; set; }

        [StringLength(30)]
        public string? MaximumDistance { get; set; }

        [StringLength(30)]
        public string? MaximumAcceleration { get; set; }

        [StringLength(30)]
        public string? AccCalibUOM { get; set; }

    }

    #endregion

}

