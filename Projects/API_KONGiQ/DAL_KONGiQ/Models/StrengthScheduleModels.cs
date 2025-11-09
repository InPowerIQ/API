/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             25-Feb-2025                        Initial   
Ruba P                              10-Mar-2025                        Added new method GetStrengthTrainingWorkouts 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Models
{

    #region GetStrengthTrainingName
    public class DtoGetStrengthTrainingNameInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? StrTraSchHdrID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ScheduleDate { get; set; }

    }

    public class DtoGetStrengthTrainingNameOutModel
    {

        [IDORStrLength]
        public string? ActivityID { get; set; }

        [StringLength(150)]
        public string? ScheduleNameDesc { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActivityDate { get; set; }

        [StringLength(10)]
        public string? TestStrength { get; set; }

        [StringLength(1)]
        public string? MaxDayFlag { get; set; }

        [IDORStrLength]
        public string? MinStrTraSchDtlID { get; set; }

        [StringLength(1)]
        public string? TrackableFlag { get; set; }

        [IDORStrLength]
        public string? StrTraSchHdrID { get; set; }

        [IDORStrLength]
        public string? KonComSetID { get; set; }

        [StringLength(10)]
        public string? ComboSetColor { get; set; }

        [StringLength(10)]
        public string? ComboSetFlag { get; set; }

    }

    #endregion

    #region GetStrengthWorkoutSets
    public class DtoGetStrengthWorkoutSetsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? WorkoutDate { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? MaxDayFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? ComboSetFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? TrackableFlag { get; set; }

    }

    public class DtoGetStrengthWorkoutSetsOutModel
    {

        [IDORStrLength]
        public string? StuTraSetID { get; set; }

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? SetNum { get; set; }

        [Range(0, float.MaxValue)]
        public decimal? TargetWeight { get; set; }

        [Range(0, float.MaxValue)]
        public decimal? ScheduledIntensityWeight { get; set; }

        [StringLength(150)]
        public string? ScheduledIntensityPercent { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? ActualWeight { get; set; }

        [Range(float.MinValue, float.MaxValue)]
        public decimal? ActualPercent { get; set; }

        [StringLength(1)]
        public string? WarmupFlag { get; set; }

        [IDORStrLength]
        public string? AttID { get; set; }

        [StringLength(1)]
        public string? VideoFlag { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? RepCount { get; set; }

        [StringLength(10)]
        public string? Source { get; set; }

        [StringLength(1)]
        public string? ScheduledFlag { get; set; }

        [StringLength(1)]
        public string? MaxDayFlag { get; set; }

        [StringLength(60)]
        public string? DispDesc { get; set; }

        [StringLength(30)]
        public string? WeightUom { get; set; }

        [StringLength(10)]
        public string? BurnoutFlag { get; set; }

        [StringLength(10)]
        public string? ComboSetFlag { get; set; }

    }

    #endregion

    #region ManageScheduleSetReps

    public class DtoManageScheduleSetRepsInModel : DtoBaseInModel
    {

        [INPQStringLength(int.MaxValue)]
        public string? ManualEntryData { get; set; }
    }
    public class DtoManageScheduleSetsRepsInModel : DtoBaseInModel
    {
        public List<DtoScheduleSetRepsInModel> dtScheduleSetRepsInModel { get; set; }
    }

    public class DtoScheduleSetRepsInModel
    {
        [Range(int.MinValue, int.MaxValue)]
        public Int64? SetNum { get; set; }

        [Range((double)Decimal.MinValue, (double)Decimal.MaxValue)]
        public double? IntensityWeight { get; set; }

        [DataType(DataType.Date)]
        public DateTime? WorkoutDate { get; set; }

        [Range((double)Decimal.MinValue, (double)Decimal.MaxValue)]
        public double? ScheduledIntensityWeight { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? ScheduledSets { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? ScheduledReps { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

        [INPQStringLength(1)]
        public string? WarmupFlag { get; set; }

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? NoOfReps { get; set; }

        [INPQStringLength(1)]
        public string? ScheduledFlag { get; set; }

        [INPQStringLength(10)]
        public string? StrTraWtModCode { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? TotalModWeightLbs { get; set; }

        [INPQStringLength(60)]
        public string? ModifierDesc { get; set; }

        [IDORStrLength]
        public string? StuTraSetID { get; set; }

        [INPQStringLength(1)]
        public string? DoneFlag { get; set; }

        [INPQStringLength(1)]
        public string? BurnoutFlag { get; set; }

        [IDORStrLength]
        public string? KonComSetID { get; set; }

        [INPQStringLength(1)]
        public string? ComboSetFlag { get; set; }

        [INPQStringLength(10)]
        public string? SetScheduledTime { get; set; }

        [INPQStringLength(1)]
        public string? TimedComboSetFlag { get; set; }
    }

    [OracleCustomTypeMapping("ecs.SCHEDULE_SET_REPS_TAB_TYPE")]
    public class DtoScheduleSetRepsInModelList : IOracleCustomType, INullable, IOracleCustomTypeFactory, IOracleArrayTypeFactory
    {
        [OracleArrayMapping()]
        public DtoScheduleSetRepInModel[] objSendInvite;
        private bool ObjectIsNull;
        public void FromCustomObject(OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, 0, objSendInvite);
        }
        public void ToCustomObject(OracleConnection con, object udt)
        {
            objSendInvite = (DtoScheduleSetRepInModel[])OracleUdt.GetValue(con, udt, 0);
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoScheduleSetRepsInModelList();
        }
        Array IOracleArrayTypeFactory.CreateArray(int numElems)
        {
            return new DtoScheduleSetRepsInModel[numElems];
        }
        Array IOracleArrayTypeFactory.CreateStatusArray(int numElems)
        {
            return null;
        }
        public bool IsNull
        {
            get { return ObjectIsNull; }
        }
        public static DtoScheduleSetRepsInModelList Null
        {
            get
            {
                DtoScheduleSetRepsInModelList obj = new DtoScheduleSetRepsInModelList();
                obj.ObjectIsNull = true;
                return obj;
            }
        }

    }

    [OracleCustomTypeMapping("ecs.SCHEDULE_SET_REPS_REC_TYPE")]
    public class DtoScheduleSetRepInModel : IOracleCustomType, IOracleCustomTypeFactory, INullable
    {
        private bool _isNull;


        [OracleObjectMapping("SET_NUM")]
        public Int64? SetNum { get; set; }

        [OracleObjectMapping("INTENSITY_WEIGHT")]
        public double? IntensityWeight { get; set; }

        [OracleObjectMapping("WORKOUT_DATE")]
        public DateTime? WorkoutDate { get; set; }

        [OracleObjectMapping("SCHEDULED_INTENSITY_WEIGHT")]
        public double? ScheduledIntensityWeight { get; set; }

        [OracleObjectMapping("SCHEDULED_SETS")]
        public Int64? ScheduledSets { get; set; }

        [OracleObjectMapping("SCHEDULED_REPS")]
        public Int64? ScheduledReps { get; set; }

        [OracleObjectMapping("SPORT_ID")]
        public Int64? SportID { get; set; }

        [OracleObjectMapping("WARMUP_FLAG")]
        public string? WarmupFlag { get; set; }

        [OracleObjectMapping("STR_TRA_ID")]
        public Int64? StrTraID { get; set; }

        [OracleObjectMapping("NO_OF_REPS")]
        public Int64? NoOfReps { get; set; }

        [OracleObjectMapping("SCHEDULED_FLAG")]
        public string? ScheduledFlag { get; set; }

        [OracleObjectMapping("STR_TRA_WT_MOD_CODE")]
        public string? StrTraWtModCode { get; set; }

        [OracleObjectMapping("TOTAL_MOD_WEIGHT_LBS")]
        public Int64? TotalModWeightLbs { get; set; }

        [OracleObjectMapping("MODIFIER_DESCRIPTION")]
        public string? ModifierDesc { get; set; }

        [OracleObjectMapping("STU_TRA_SET_ID")]
        public Int64? StuTraSetID { get; set; }

        [OracleObjectMapping("DONE_FLAG")]
        public string? DoneFlag { get; set; }

        [OracleObjectMapping("BURNOUT_FLAG")]
        public string? BurnoutFlag { get; set; }

        [OracleObjectMapping("KON_COM_SET_ID")]
        public Int64? KonComSetID { get; set; }

        [OracleObjectMapping("COMBO_SET_FLAG")]
        public string? ComboSetFlag { get; set; }

        [OracleObjectMapping("SET_SCHEDULED_TIME")]
        public string? SetScheduledTime { get; set; }

        [OracleObjectMapping("TIMED_COMBO_SET_FLAG")]
        public string? TimedComboSetFlag { get; set; }


        public void FromCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, "SET_NUM", SetNum);
            OracleUdt.SetValue(con, udt, "INTENSITY_WEIGHT", IntensityWeight);
            OracleUdt.SetValue(con, udt, "WORKOUT_DATE", WorkoutDate);
            OracleUdt.SetValue(con, udt, "SCHEDULED_INTENSITY_WEIGHT", ScheduledIntensityWeight);
            OracleUdt.SetValue(con, udt, "SCHEDULED_SETS", ScheduledSets);
            OracleUdt.SetValue(con, udt, "SCHEDULED_REPS", ScheduledReps);
            OracleUdt.SetValue(con, udt, "SPORT_ID", SportID);
            OracleUdt.SetValue(con, udt, "WARMUP_FLAG", WarmupFlag);
            OracleUdt.SetValue(con, udt, "STR_TRA_ID", StrTraID);
            OracleUdt.SetValue(con, udt, "NO_OF_REPS", NoOfReps);
            OracleUdt.SetValue(con, udt, "SCHEDULED_FLAG", ScheduledFlag);
            OracleUdt.SetValue(con, udt, "STR_TRA_WT_MOD_CODE", StrTraWtModCode);
            OracleUdt.SetValue(con, udt, "TOTAL_MOD_WEIGHT_LBS", TotalModWeightLbs);
            OracleUdt.SetValue(con, udt, "MODIFIER_DESCRIPTION", ModifierDesc);
            OracleUdt.SetValue(con, udt, "STU_TRA_SET_ID", StuTraSetID);
            OracleUdt.SetValue(con, udt, "DONE_FLAG", DoneFlag);
            OracleUdt.SetValue(con, udt, "BURNOUT_FLAG", BurnoutFlag);
            OracleUdt.SetValue(con, udt, "KON_COM_SET_ID", KonComSetID);
            OracleUdt.SetValue(con, udt, "COMBO_SET_FLAG", ComboSetFlag);
            OracleUdt.SetValue(con, udt, "SET_SCHEDULED_TIME", SetScheduledTime);
            OracleUdt.SetValue(con, udt, "TIMED_COMBO_SET_FLAG", TimedComboSetFlag);
        }
        public void ToCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            SetNum = (Int64?)OracleUdt.GetValue(con, udt, "SET_NUM");
            IntensityWeight = (double?)OracleUdt.GetValue(con, udt, "INTENSITY_WEIGHT");
            WorkoutDate = (DateTime?)OracleUdt.GetValue(con, udt, "WORKOUT_DATE");
            ScheduledIntensityWeight = (double?)OracleUdt.GetValue(con, udt, "SCHEDULED_INTENSITY_WEIGHT");
            ScheduledSets = (Int64?)OracleUdt.GetValue(con, udt, "SCHEDULED_SETS");
            ScheduledReps = (Int64?)OracleUdt.GetValue(con, udt, "SCHEDULED_REPS");
            SportID = (Int64?)OracleUdt.GetValue(con, udt, "SPORT_ID");
            WarmupFlag = (string?)OracleUdt.GetValue(con, udt, "WARMUP_FLAG");
            StrTraID = (Int64?)OracleUdt.GetValue(con, udt, "STR_TRA_ID");
            NoOfReps = (Int64?)OracleUdt.GetValue(con, udt, "NO_OF_REPS");
            ScheduledFlag = (string?)OracleUdt.GetValue(con, udt, "SCHEDULED_FLAG");
            StrTraWtModCode = (string?)OracleUdt.GetValue(con, udt, "STR_TRA_WT_MOD_CODE");
            TotalModWeightLbs = (Int64?)OracleUdt.GetValue(con, udt, "TOTAL_MOD_WEIGHT_LBS");
            ModifierDesc = (string?)OracleUdt.GetValue(con, udt, "MODIFIER_DESCRIPTION");
            StuTraSetID = (Int64?)OracleUdt.GetValue(con, udt, "STU_TRA_SET_ID");
            DoneFlag = (string?)OracleUdt.GetValue(con, udt, "DONE_FLAG");
            BurnoutFlag = (string?)OracleUdt.GetValue(con, udt, "BURNOUT_FLAG");
            KonComSetID = (Int64?)OracleUdt.GetValue(con, udt, "KON_COM_SET_ID");
            ComboSetFlag = (string?)OracleUdt.GetValue(con, udt, "COMBO_SET_FLAG");
            SetScheduledTime = (string?)OracleUdt.GetValue(con, udt, "SET_SCHEDULED_TIME");
            TimedComboSetFlag = (string?)OracleUdt.GetValue(con, udt, "TIMED_COMBO_SET_FLAG");
        }
        public bool IsNull
        {
            get { return this._isNull; }
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoScheduleSetRepInModel();
        }
    }

    #endregion

    #region GetMaxDayWorkoutDetails
    public class DtoGetMaxDayWorkoutDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? WorkoutDate { get; set; }

    }
    public class DtoGetMaxDayWorkoutDetailsOutModel
    {

        [IDORStrLength]
        public string? StuTraSetID { get; set; }

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? SetNum { get; set; }

        [Range(0, float.MaxValue)]
        public decimal? TargetWeight { get; set; }

        [DataType(DataType.Date)]
        public DateTime? WorkoutDate { get; set; }

        [IDORStrLength]
        public string? AttID { get; set; }

        [StringLength(60)]
        public string? DisplayDesc { get; set; }

        [StringLength(30)]
        public string? WeightUOM { get; set; }
    }

    #endregion

    #region GetScheduledWorkoutDetails
    public class DtoGetScheduledWorkoutDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? StrTraSchHdrID { get; set; }

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [IDORStrLength]
        public string? KonComSetID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? SchDate { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? MaxDayFlag { get; set; }

        [INPQStringLength(1)]
        [AntiXssText]
        public string? ComboSetFlag { get; set; }
    }

    public class DtoGetScheduleWorkoutOutModel
    {
        [StringLength(60)]
        public string? DisplayDesc { get; set; }

        [DataType(DataType.Date)]
        public DateTime? SchDate { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Sets { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Reps { get; set; }

        [Range(0, float.MaxValue)]
        public decimal? ScheduledIntensityWeight { get; set; }

        [StringLength(60)]
        public string? Modifiers { get; set; }

        [StringLength(1)]
        public string? WarmUp { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Target { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? ModifierWeight { get; set; }

        [IDORStrLength]
        public string? StrTraSchDtlID { get; set; }

        [StringLength(1)]
        public string? TrackableFlag { get; set; }

        [StringLength(1)]
        public string? AllowManualConfirmFlag { get; set; }

        [StringLength(1)]
        public string? BurnoutFlag { get; set; }

        [StringLength(4000)]
        public string? InternalMemo { get; set; }
    }

    public class DtoGetScheduleOutModel
    {
        [StringLength(60)]
        public string? DisplayDesc { get; set; }

        [StringLength(255)]
        public string? Modifier { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? SetNum { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? NoOfReps { get; set; }

        [Range(int.MinValue, int.MaxValue)]
        public Int64? Weight { get; set; }

        [StringLength(30)]
        public string? WeightUom { get; set; }

        [StringLength(60)]
        public string? DoneFlag { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

        [IDORStrLength]
        public string? SetID { get; set; }

        [StringLength(60)]
        public string? ModifierDesc { get; set; }

        [StringLength(1)]
        public string? BurnoutFlag { get; set; }

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [IDORStrLength]
        public string? KonComSetID { get; set; }

        [StringLength(1)]
        public string? ComboSetFlag { get; set; }

        [IDORStrLength]
        public string? StrTraSchDtlID { get; set; }
    }

    public class DtoGetScheduledWorkoutDetailsOutModel
    {
        public List<DtoGetScheduleWorkoutOutModel> dtoGetScheduleWorkoutOutModel { get; set; }
        public List<DtoGetScheduleOutModel> dtoGetScheduleOutModel { get; set; }
    }
    #endregion

    #region GetStrengthTrainingWorkouts
    public class DtoGetStrengthTrainingWorkoutsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [INPQStringLength(60)]
        [AntiXssText]
        public string? AssesmentType { get; set; }

    }
    public class DtoGetStrengthTrainingWorkoutsOutModel
    {

        [IDORStrLength]
        public string? StrTraID { get; set; }

        [IDORStrLength]
        public string? AttID { get; set; }

        [DataType(DataType.Date)]
        public DateTime? WorkoutDate { get; set; }

        [StringLength(10)]
        public string? MaxDayFlag { get; set; }

        [StringLength(10)]
        public string? TrackableFlag { get; set; }

        [StringLength(10)]
        public string? comboSetFlag { get; set; }

    }
    #endregion GetStrengthTrainingWorkouts

    #region GetStrengthGraphDetails
    public class DtoGetStrengthGraphDetailsInModel : DtoBaseInModel
    {

        [IDORStrLength]
        public string? StuTraSetId { get; set; }

    }

    public class DtoGetStrengthGraphDetailsOutModel
    {
        [IDORStrLength]
        public string? StuTraRepId { get; set; }

        [Range(double.MinValue, double.MaxValue)]
        public decimal? FrameTime { get; set; }

        [Range(double.MinValue, double.MaxValue)]
        public decimal? Force { get; set; }

        [Range(double.MinValue, double.MaxValue)]
        public decimal? Power { get; set; }

        [Range(double.MinValue, double.MaxValue)]
        public decimal? Work { get; set; }

        [StringLength(int.MaxValue)]
        public string? MaximumForce { get; set; }

        [StringLength(int.MaxValue)]
        public string? MaximumPower { get; set; }

        [StringLength(int.MaxValue)]
        public string? MaximumWork { get; set; }

        [StringLength(int.MaxValue)]
        public string? RowNumber { get; set; }

        [StringLength(int.MaxValue)]
        public string? TotalGraphCount { get; set; }

        [StringLength(int.MaxValue)]
        public string? RepNum { get; set; }

    }

    #endregion

}
