/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             25-Feb-2025                        Initial   
Ruba P                              10-Mar-2025                        Added new method GetStrengthTrainingWorkouts 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_KONGiQ.Services
{
    public class StrengthScheduleDAL
    {
        #region  GetPerformanceTestName
        public Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>> GetPerformanceTestName(DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetStrengthTrainingNameOutModel> dtoGetStrengthTrainingNameOutModel = new Collection<DtoGetStrengthTrainingNameOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetStrengthTrainingNameInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetStrengthTrainingNameInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PERFORMANCE_TEST_NAME, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStrengthTrainingNameInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TEST_SCH_HDR_ID", OracleDbType.Varchar2).Value = dtoGetStrengthTrainingNameInModel.StrTraSchHdrID == "" ? null : aesEncrypt.ToDec(dtoGetStrengthTrainingNameInModel.StrTraSchHdrID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SCHEDULE_DATE", OracleDbType.Date).Value = dtoGetStrengthTrainingNameInModel.ScheduleDate == null ? null : Convert.ToDateTime(dtoGetStrengthTrainingNameInModel.ScheduleDate);
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetStrengthTrainingNameOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                          select new DtoGetStrengthTrainingNameOutModel()
                                                                          {
                                                                              ActivityID = dr["activity_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["activity_id"].ToString()),
                                                                              ScheduleNameDesc = dr["schedule_name_desc"].ToString(),
                                                                              ActivityDate = dr["activity_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["activity_date"]),
                                                                              TestStrength = dr["test_strength"].ToString(),
                                                                              StrTraSchHdrID = dr["test_sch_hdr_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["test_sch_hdr_id"].ToString()),
                                                                          }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>>(message, dtoGetStrengthTrainingNameOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingNameInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetStrengthTrainingName
        public Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>> GetStrengthTrainingName(DtoGetStrengthTrainingNameInModel dtoGetStrengthTrainingNameInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetStrengthTrainingNameOutModel> dtoGetStrengthTrainingNameOutModel = new Collection<DtoGetStrengthTrainingNameOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetStrengthTrainingNameInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetStrengthTrainingNameInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STRENGTH_TRAINING_NAME, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStrengthTrainingNameInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STR_TRA_SCH_HDR_ID", OracleDbType.Varchar2).Value = dtoGetStrengthTrainingNameInModel.StrTraSchHdrID == "" ? null : aesEncrypt.ToDec(dtoGetStrengthTrainingNameInModel.StrTraSchHdrID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SCHEDULE_DATE", OracleDbType.Date).Value = dtoGetStrengthTrainingNameInModel.ScheduleDate == null ? null : Convert.ToDateTime(dtoGetStrengthTrainingNameInModel.ScheduleDate);
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetStrengthTrainingNameOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                          select new DtoGetStrengthTrainingNameOutModel()
                                                                          {
                                                                              ActivityID = dr["activity_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["activity_id"].ToString()),
                                                                              ScheduleNameDesc = dr["schedule_name_desc"].ToString(),
                                                                              ActivityDate = dr["activity_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["activity_date"]),
                                                                              TestStrength = dr["test_strength"].ToString(),
                                                                              MaxDayFlag = dr["max_day_flag"].ToString(),
                                                                              MinStrTraSchDtlID = dr["min_str_tra_sch_dtl_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["min_str_tra_sch_dtl_id"].ToString()),
                                                                              TrackableFlag = dr["trackable_flag"].ToString(),
                                                                              StrTraSchHdrID = dr["str_tra_sch_hdr_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tra_sch_hdr_id"].ToString()),
                                                                              KonComSetID = dr["kon_com_set_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["kon_com_set_id"].ToString()),
                                                                              ComboSetColor = dr["combo_set_color"].ToString(),
                                                                              ComboSetFlag = dr["combo_set_flag"].ToString(),
                                                                          }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStrengthTrainingNameOutModel>>(message, dtoGetStrengthTrainingNameOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingNameInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetStrengthWorkoutSets
        public Tuple<string, IEnumerable<DtoGetStrengthWorkoutSetsOutModel>> GetStrengthWorkoutSets(DtoGetStrengthWorkoutSetsInModel dtoGetStrengthWorkoutSetsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetStrengthWorkoutSetsOutModel> dtoGetStrengthWorkoutSetsOutModel = new Collection<DtoGetStrengthWorkoutSetsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetStrengthWorkoutSetsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetStrengthWorkoutSetsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STR_WORK_OUT_SETS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStrengthWorkoutSetsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STR_TRA_ID", OracleDbType.Varchar2).Value = dtoGetStrengthWorkoutSetsInModel.StrTraID == "" ? null : aesEncrypt.ToDec(dtoGetStrengthWorkoutSetsInModel.StrTraID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_WORKOUT_DATE", OracleDbType.Date).Value = dtoGetStrengthWorkoutSetsInModel.WorkoutDate == null ? null : Convert.ToDateTime(dtoGetStrengthWorkoutSetsInModel.WorkoutDate);
                            oracleDB.oraCmd.Parameters.Add("P_MAX_DAY_FLAG", OracleDbType.Varchar2).Value = dtoGetStrengthWorkoutSetsInModel.MaxDayFlag;
                            oracleDB.oraCmd.Parameters.Add("P_COMBO_SET_FLAG", OracleDbType.Varchar2).Value = dtoGetStrengthWorkoutSetsInModel.ComboSetFlag;
                            oracleDB.oraCmd.Parameters.Add("P_TRACKABLE_FLAG", OracleDbType.Varchar2).Value = dtoGetStrengthWorkoutSetsInModel.TrackableFlag;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetStrengthWorkoutSetsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                         select new DtoGetStrengthWorkoutSetsOutModel()
                                                                         {
                                                                             StuTraSetID = dr["stu_tra_set_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_tra_set_id"].ToString()),
                                                                             StrTraID = dr["str_tra_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tra_id"].ToString()),
                                                                             SetNum = dr["set_num"] == DBNull.Value ? null : Convert.ToInt64(dr["set_num"]),
                                                                             TargetWeight = dr["target_weight"] == DBNull.Value ? null : Convert.ToDecimal(dr["target_weight"]),
                                                                             ScheduledIntensityWeight = dr["scheduled_intensity_weight"] == DBNull.Value ? null : Convert.ToDecimal(dr["scheduled_intensity_weight"]),
                                                                             ScheduledIntensityPercent = dr["scheduled_intensity_percent"].ToString(),
                                                                             ActualWeight = dr["actual_weight"] == DBNull.Value ? null : Convert.ToDecimal(dr["actual_weight"]),
                                                                             ActualPercent = dr["actual_percent"] == DBNull.Value ? null : Convert.ToDecimal(dr["actual_percent"]),
                                                                             WarmupFlag = dr["warmup_flag"].ToString(),
                                                                             AttID = dr["att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["att_id"].ToString()),
                                                                             VideoFlag = dr["video_flag"].ToString(),
                                                                             RepCount = dr["repcount"] == DBNull.Value ? null : Convert.ToInt64(dr["repcount"]),
                                                                             Source = dr["source"].ToString(),
                                                                             ScheduledFlag = dr["scheduled_flag"].ToString(),
                                                                             MaxDayFlag = dr["max_day_flag"].ToString(),
                                                                             DispDesc = dr["disp_desc"].ToString(),
                                                                             WeightUom = dr["weight_uom"].ToString(),
                                                                             BurnoutFlag = dr["burnout_flag"].ToString(),
                                                                             ComboSetFlag = dr["combo_set_flag"].ToString(),
                                                                         }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStrengthWorkoutSetsOutModel>>(message, dtoGetStrengthWorkoutSetsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthWorkoutSetsInModel.Token);
                return null;
            }
        }

        #endregion

        #region ManageScheduleSetReps
        public string ManageScheduleSetReps(DtoManageScheduleSetRepsInModel dtoManageScheduleSetRepsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                string[] entryData = null;
                Int64 i;
                encryptKey = AESEncrypt.getEncryptKey(dtoManageScheduleSetRepsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoManageScheduleSetRepsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_SCH_SET_REPS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageScheduleSetRepsInModel.Token;
                            if (dtoManageScheduleSetRepsInModel.ManualEntryData != null)
                            {
                                String str = "";
                                String[] decryptData = dtoManageScheduleSetRepsInModel.ManualEntryData.Split(";");
                                for (i = 0; i < decryptData.Length; i++)
                                {
                                    if (decryptData[i].Split(",").Length > 1)
                                    {
                                        str += decryptData[i] == "," ? ";" : aesEncrypt.ToDec(decryptData[i].Split(",")[0]) + ";";
                                    }
                                    else
                                    {
                                        if (str == "")
                                        {
                                            str = decryptData[i] + ";";
                                        }
                                        else
                                        {
                                            str += decryptData[i] + ";";
                                        }
                                    }
                                }
                                str = str.Substring(0, str.Length - 1);
                                entryData = str.Split('~');
                                dtoManageScheduleSetRepsInModel.ManualEntryData = "";
                                for (i = 1; i <= entryData.Length; i++)
                                {
                                    if (dtoManageScheduleSetRepsInModel.ManualEntryData != "")
                                    {
                                        dtoManageScheduleSetRepsInModel.ManualEntryData = dtoManageScheduleSetRepsInModel.ManualEntryData + '~';
                                    }
                                    dtoManageScheduleSetRepsInModel.ManualEntryData = dtoManageScheduleSetRepsInModel.ManualEntryData + entryData[i - 1].Split('|')[1];
                                }
                            }
                            oracleDB.oraCmd.Parameters.Add("P_MANUAL_ENTRY_DATA", OracleDbType.Clob).Value = dtoManageScheduleSetRepsInModel.ManualEntryData == null ? null : dtoManageScheduleSetRepsInModel.ManualEntryData;
                            oracleDB.oraCmd.Parameters.Add("P_STU_TRA_SET_ID", OracleDbType.Int64, 10).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageScheduleSetRepsInModel.Token);
                return null;
            }

        }
        public string ManageScheduleSetsReps(DtoManageScheduleSetsRepsInModel dtoManageScheduleSetRepsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                string[] entryData = null;
                Int64 i;
                encryptKey = AESEncrypt.getEncryptKey(dtoManageScheduleSetRepsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoManageScheduleSetRepsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_SCH_SETS_REPS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageScheduleSetRepsInModel.Token;
                            ICollection<DtoScheduleSetRepInModel> dtoScheduleSetRepInModel = new Collection<DtoScheduleSetRepInModel>();
                            dtoManageScheduleSetRepsInModel.dtScheduleSetRepsInModel.ForEach(x =>
                            {
                                dtoScheduleSetRepInModel.Add(new DtoScheduleSetRepInModel
                                {
                                    SetNum = x.SetNum == null ? null : Convert.ToInt64(x.SetNum),
                                    IntensityWeight = x.IntensityWeight == 0 ? 0 : Convert.ToDouble(x.IntensityWeight),
                                    WorkoutDate = x.WorkoutDate == null ? null : Convert.ToDateTime(x.WorkoutDate),
                                    ScheduledIntensityWeight = x.ScheduledIntensityWeight == 0 ? 0 : Convert.ToDouble(x.ScheduledIntensityWeight),
                                    ScheduledSets = x.ScheduledSets == null ? null : Convert.ToInt64(x.ScheduledSets),
                                    ScheduledReps = x.ScheduledReps == null ? null : Convert.ToInt64(x.ScheduledReps),
                                    SportID = Convert.ToInt64(x.SportID = aesEncrypt.ToDec(x.SportID == null ? null : (x.SportID.ToString()))),
                                    WarmupFlag = x.WarmupFlag == null ? null : Convert.ToString(x.WarmupFlag),
                                    StrTraID = Convert.ToInt64(x.StrTraID = aesEncrypt.ToDec(x.StrTraID == null ? null : (x.StrTraID.ToString()))),
                                    NoOfReps = x.NoOfReps == null ? null : Convert.ToInt64(x.NoOfReps),
                                    ScheduledFlag = x.ScheduledFlag == null ? null : Convert.ToString(x.ScheduledFlag),
                                    StrTraWtModCode = x.StrTraWtModCode == null ? null : Convert.ToString(x.StrTraWtModCode),
                                    TotalModWeightLbs = x.TotalModWeightLbs == null ? null : Convert.ToInt64(x.TotalModWeightLbs),
                                    ModifierDesc = x.ModifierDesc == null ? null : Convert.ToString(x.ModifierDesc),
                                    StuTraSetID = Convert.ToInt64(x.StuTraSetID = aesEncrypt.ToDec(x.StuTraSetID == null ? null : (x.StuTraSetID.ToString()))),
                                    DoneFlag = x.DoneFlag == null ? null : Convert.ToString(x.DoneFlag),
                                    BurnoutFlag = x.BurnoutFlag == null ? null : Convert.ToString(x.BurnoutFlag),
                                    KonComSetID = Convert.ToInt64(x.KonComSetID = aesEncrypt.ToDec(x.KonComSetID == null ? null : (x.KonComSetID.ToString()))),
                                    ComboSetFlag = x.ComboSetFlag == null ? null : Convert.ToString(x.ComboSetFlag),
                                    SetScheduledTime = x.SetScheduledTime == null ? null : Convert.ToString(x.SetScheduledTime),
                                    TimedComboSetFlag = x.TimedComboSetFlag == null ? null : Convert.ToString(x.TimedComboSetFlag),
                                });
                            });

                            OracleParameter addArray = new OracleParameter
                            {
                                ParameterName = "P_MANUAL_ENTRY_DATA",
                                OracleDbType = OracleDbType.Object,
                                UdtTypeName = "ecs.SCHEDULE_SET_REPS_TAB_TYPE",
                                Value = dtoScheduleSetRepInModel.ToArray()
                            };
                            oracleDB.oraCmd.Parameters.Add(addArray);
                            oracleDB.oraCmd.Parameters.Add("P_STU_TRA_SET_ID", OracleDbType.Int64, 10).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageScheduleSetRepsInModel.Token);
                return null;
            }

        }
        #endregion

        #region  GetMaxDayWorkoutDetails
        public Tuple<string, IEnumerable<DtoGetMaxDayWorkoutDetailsOutModel>> GetMaxDayWorkoutDetails(DtoGetMaxDayWorkoutDetailsInModel dtoGetMaxDayWorkoutDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetMaxDayWorkoutDetailsOutModel> dtoGetMaxDayWorkoutDetailsOutModel = new Collection<DtoGetMaxDayWorkoutDetailsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetMaxDayWorkoutDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetMaxDayWorkoutDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_MAXDAY_WORKOUT_DTLS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetMaxDayWorkoutDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STR_TRA_ID", OracleDbType.Varchar2).Value = dtoGetMaxDayWorkoutDetailsInModel.StrTraID == "" ? null : aesEncrypt.ToDec(dtoGetMaxDayWorkoutDetailsInModel.StrTraID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_WORKOUT_DATE", OracleDbType.Date).Value = dtoGetMaxDayWorkoutDetailsInModel.WorkoutDate == null ? null : Convert.ToDateTime(dtoGetMaxDayWorkoutDetailsInModel.WorkoutDate);
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetMaxDayWorkoutDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                          select new DtoGetMaxDayWorkoutDetailsOutModel()
                                                                          {
                                                                              StuTraSetID = dr["stu_tra_set_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_tra_set_id"].ToString()),
                                                                              StrTraID = dr["str_tra_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tra_id"].ToString()),
                                                                              SetNum = dr["set_num"] == DBNull.Value ? null : Convert.ToInt64(dr["set_num"]),
                                                                              TargetWeight = dr["target_weight"] == DBNull.Value ? null : Convert.ToDecimal(dr["target_weight"]),
                                                                              WorkoutDate = dr["workout_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["workout_date"]),
                                                                              AttID = dr["att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["att_id"].ToString()),
                                                                              DisplayDesc = dr["display_description"].ToString(),
                                                                              WeightUOM = dr["weight_uom"].ToString()
                                                                          }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetMaxDayWorkoutDetailsOutModel>>(message, dtoGetMaxDayWorkoutDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetMaxDayWorkoutDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetScheduledWorkoutDetails
        public Tuple<string, DtoGetScheduledWorkoutDetailsOutModel> GetScheduledWorkoutDetails(DtoGetScheduledWorkoutDetailsInModel dtoGetScheduledWorkoutDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                DtoGetScheduleWorkoutOutModel dtoGetScheduleWorkoutOutModel = new DtoGetScheduleWorkoutOutModel();
                List<DtoGetScheduleOutModel> dtoGetScheduleOutModel = new List<DtoGetScheduleOutModel>();
                DtoGetScheduledWorkoutDetailsOutModel dtoGetScheduledWorkoutDetailsOutModel = new DtoGetScheduledWorkoutDetailsOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetScheduledWorkoutDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetScheduledWorkoutDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SCH_WORKOUT_DTLS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetScheduledWorkoutDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STR_TRA_SCH_HDR_ID", OracleDbType.Varchar2).Value = dtoGetScheduledWorkoutDetailsInModel.StrTraSchHdrID == "" ? null : aesEncrypt.ToDec(dtoGetScheduledWorkoutDetailsInModel.StrTraSchHdrID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_STR_TRA_ID", OracleDbType.Varchar2).Value = dtoGetScheduledWorkoutDetailsInModel.StrTraID == "" ? null : aesEncrypt.ToDec(dtoGetScheduledWorkoutDetailsInModel.StrTraID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_KON_COM_SET_ID", OracleDbType.Varchar2).Value = dtoGetScheduledWorkoutDetailsInModel.KonComSetID == "" ? null : aesEncrypt.ToDec(dtoGetScheduledWorkoutDetailsInModel.KonComSetID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SCH_DATE", OracleDbType.Date).Value = dtoGetScheduledWorkoutDetailsInModel.SchDate == null ? null : Convert.ToDateTime(dtoGetScheduledWorkoutDetailsInModel.SchDate);
                            oracleDB.oraCmd.Parameters.Add("P_MAX_DAY_FLAG", OracleDbType.Varchar2).Value = dtoGetScheduledWorkoutDetailsInModel.MaxDayFlag == null ? null : dtoGetScheduledWorkoutDetailsInModel.MaxDayFlag;
                            oracleDB.oraCmd.Parameters.Add("P_COMBO_SET_FLAG", OracleDbType.Varchar2).Value = dtoGetScheduledWorkoutDetailsInModel.ComboSetFlag == null ? null : dtoGetScheduledWorkoutDetailsInModel.ComboSetFlag;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetScheduledWorkoutDetailsOutModel.dtoGetScheduleWorkoutOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                                           select new DtoGetScheduleWorkoutOutModel()
                                                                                                           {
                                                                                                               DisplayDesc = dr["display_desc"].ToString(),
                                                                                                               SchDate = dr["sch_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["sch_date"]),
                                                                                                               Sets = dr["sets"] == DBNull.Value ? null : Convert.ToInt64(dr["sets"]),
                                                                                                               Reps = dr["reps"] == DBNull.Value ? null : Convert.ToInt64(dr["reps"]),
                                                                                                               ScheduledIntensityWeight = dr["int_weight"] == DBNull.Value ? null : Convert.ToDecimal(dr["int_weight"]),
                                                                                                               Modifiers = dr["modifiers"].ToString(),
                                                                                                               WarmUp = dr["warmup"].ToString(),
                                                                                                               Target = dr["target"] == DBNull.Value ? null : Convert.ToInt64(dr["target"]),
                                                                                                               ModifierWeight = dr["modifier_weight"] == DBNull.Value ? null : Convert.ToInt64(dr["modifier_weight"]),
                                                                                                               StrTraSchDtlID = dr["str_tra_sch_dtl_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tra_sch_dtl_id"].ToString()),
                                                                                                               TrackableFlag = dr["trackable_flag"].ToString(),
                                                                                                               AllowManualConfirmFlag = dr["allow_manual_confirm_flag"].ToString(),
                                                                                                               BurnoutFlag = dr["burnout_flag"].ToString(),
                                                                                                               InternalMemo = dr["internal_memo"].ToString(),
                                                                                                           }).ToList();

                                }
                                for (var i = 0; i < dtoGetScheduledWorkoutDetailsOutModel.dtoGetScheduleWorkoutOutModel.Count(); i++)
                                {
                                    GetScheduleDetails(dtoGetScheduledWorkoutDetailsInModel.Token, dtoGetScheduledWorkoutDetailsOutModel?.dtoGetScheduleWorkoutOutModel[i]?.StrTraSchDtlID, dtoGetScheduleOutModel);

                                }
                                dtoGetScheduledWorkoutDetailsOutModel.dtoGetScheduleOutModel = dtoGetScheduleOutModel;
                            }
                        }
                    }
                }

                return new Tuple<string, DtoGetScheduledWorkoutDetailsOutModel>(message, dtoGetScheduledWorkoutDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetScheduledWorkoutDetailsInModel.Token);
                return null;
            }
        }

        public List<DtoGetScheduleOutModel> GetScheduleDetails(string token, string StrTraSchDtlId, List<DtoGetScheduleOutModel> dtoGetScheduleOutModels)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SCHEDULE_DTLS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                            oracleDB.oraCmd.Parameters.Add("P_STR_TRA_SCH_DTL_ID", OracleDbType.Varchar2).Value = StrTraSchDtlId == "" ? null : aesEncrypt.ToDec(StrTraSchDtlId.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                for (var i = 0; i < oracleDB.dt.Rows.Count; i++)
                                {
                                    var row = oracleDB.dt.Rows[i];
                                    var dtoGetScheduleOutModel = new DtoGetScheduleOutModel
                                    {
                                        DisplayDesc = row["display_desc"].ToString(),
                                        Modifier = row["modifier"].ToString(),
                                        SetNum = row["set_num"] == DBNull.Value ? null : Convert.ToInt64(row["set_num"]),
                                        NoOfReps = row["no_of_reps"] == DBNull.Value ? null : Convert.ToInt64(row["no_of_reps"]),
                                        Weight = row["weight"] == DBNull.Value ? null : Convert.ToInt64(row["weight"]),
                                        WeightUom = row["weight_uom"].ToString(),
                                        DoneFlag = row["done_flag"].ToString(),
                                        SportID = row["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(row["sport_id"].ToString()),
                                        SetID = row["set_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(row["set_id"].ToString()),
                                        ModifierDesc = row["modifier_desc"].ToString(),
                                        BurnoutFlag = row["burnout_flag"].ToString(),
                                        StrTraID = row["str_tra_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(row["str_tra_id"].ToString()),
                                        KonComSetID = row["kon_com_set_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(row["kon_com_set_id"].ToString()),
                                        ComboSetFlag = row["combo_set_flag"].ToString(),
                                        StrTraSchDtlID = row["str_tra_sch_dtl_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(row["str_tra_sch_dtl_id"].ToString()),
                                    };
                                    dtoGetScheduleOutModels.Add(dtoGetScheduleOutModel);
                                }
                            }
                        }
                    }
                }
                return dtoGetScheduleOutModels;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                return null;
            }
        }
        #endregion

        #region GetStrengthTrainingWorkouts
        public Tuple<string, IEnumerable<DtoGetStrengthTrainingWorkoutsOutModel>> GetStrengthTrainingWorkouts(DtoGetStrengthTrainingWorkoutsInModel dtoGetStrengthTrainingWorkoutsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetStrengthTrainingWorkoutsOutModel> dtoGetStrengthTrainingWorkoutsOutModel = new Collection<DtoGetStrengthTrainingWorkoutsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetStrengthTrainingWorkoutsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetStrengthTrainingWorkoutsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STR_TRAINING_WORKOUTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStrengthTrainingWorkoutsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STR_TRA_ID", OracleDbType.Varchar2).Value = dtoGetStrengthTrainingWorkoutsInModel.StrTraID == "" ? null : aesEncrypt.ToDec(dtoGetStrengthTrainingWorkoutsInModel.StrTraID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_ASSESMENT_TYPE", OracleDbType.Varchar2).Value = dtoGetStrengthTrainingWorkoutsInModel.AssesmentType == "" ? null : dtoGetStrengthTrainingWorkoutsInModel.AssesmentType;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    if (dtoGetStrengthTrainingWorkoutsInModel.StrTraID == "")
                                    {
                                        dtoGetStrengthTrainingWorkoutsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                  select new DtoGetStrengthTrainingWorkoutsOutModel()
                                                                                  {
                                                                                      AttID = dr["att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["att_id"].ToString()),
                                                                                      WorkoutDate = dr["workout_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["workout_date"]),
                                                                                  }).ToList();
                                    }
                                    else
                                    {
                                        dtoGetStrengthTrainingWorkoutsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                  select new DtoGetStrengthTrainingWorkoutsOutModel()
                                                                                  {
                                                                                      StrTraID = dr["str_tra_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tra_id"].ToString()),
                                                                                      TrackableFlag = dr["trackable_flag"].ToString(),
                                                                                      WorkoutDate = dr["workout_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["workout_date"]),
                                                                                      MaxDayFlag = dr["max_day_flag"].ToString(),
                                                                                      comboSetFlag = dr["combo_set_flag"].ToString(),
                                                                                  }).ToList();
                                    }

                                }
                            }
                        }
                    }
                }

                return new Tuple<string, IEnumerable<DtoGetStrengthTrainingWorkoutsOutModel>>(message, dtoGetStrengthTrainingWorkoutsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthTrainingWorkoutsInModel.Token);
                return null;
            }
        }
        #endregion GetStrengthTrainingWorkouts

        #region  GetStrengthGraphDetails
        public Tuple<string, IEnumerable<DtoGetStrengthGraphDetailsOutModel>> GetStrengthGraphDetails(DtoGetStrengthGraphDetailsInModel dtoGetStrengthGraphDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetStrengthGraphDetailsOutModel> dtoGetStrengthGraphDetailsOutModel = new Collection<DtoGetStrengthGraphDetailsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetStrengthGraphDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetStrengthGraphDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STR_GRAPH_DTLS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStrengthGraphDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_TRA_SET_ID", OracleDbType.Varchar2).Value = dtoGetStrengthGraphDetailsInModel.StuTraSetId == "" ? null : aesEncrypt.ToDec(dtoGetStrengthGraphDetailsInModel.StuTraSetId.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetStrengthGraphDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                          select new DtoGetStrengthGraphDetailsOutModel()
                                                                          {
                                                                              StuTraRepId = dr["stu_tra_rep_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_tra_rep_id"].ToString()),
                                                                              FrameTime = dr["frame_time"] == DBNull.Value ? null : Convert.ToDecimal(dr["frame_time"]),
                                                                              Force = dr["force"] == DBNull.Value ? null : Convert.ToDecimal(dr["force"]),
                                                                              Power = dr["power"] == DBNull.Value ? null : Convert.ToDecimal(dr["power"]),
                                                                              Work = dr["work"] == DBNull.Value ? null : Convert.ToDecimal(dr["work"]),
                                                                              MaximumForce = dr["max_force"].ToString(),
                                                                              MaximumPower = dr["max_power"].ToString(),
                                                                              MaximumWork = dr["max_work"].ToString(),
                                                                              RowNumber = dr["rnum"].ToString(),
                                                                              TotalGraphCount = dr["totalGraphCount"].ToString(),
                                                                              RepNum = dr["rep_num"].ToString()
                                                                          }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStrengthGraphDetailsOutModel>>(message, dtoGetStrengthGraphDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStrengthGraphDetailsInModel.Token);
                return null;
            }
        }

        #endregion
    }
}
