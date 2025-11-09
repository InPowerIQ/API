/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Rishi Priya V                        06-Mar-2025                          Initial   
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
    public class PerformanceDAL
    {

        #region  GetPerformanceDetails
        public Tuple<string, IEnumerable<DtoGetPerformanceDetailsOutModel>> GetPerformanceDetails(DtoGetPerformanceDetailsInModel dtoGetPerformanceDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetPerformanceDetailsOutModel> dtoGetPerformanceDetailsOutModel = new Collection<DtoGetPerformanceDetailsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetPerformanceDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetPerformanceDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PERFORMANCE_DETAILS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetPerformanceDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_COND_TEST_ID", OracleDbType.Varchar2).Value = dtoGetPerformanceDetailsInModel.CondTestID == "" ? null : aesEncrypt.ToDec(dtoGetPerformanceDetailsInModel.CondTestID.ToString());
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
                                    dtoGetPerformanceDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                        select new DtoGetPerformanceDetailsOutModel()
                                                                        {
                                                                            CondTestID = dr["cond_test_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cond_test_id"].ToString()),
                                                                            TestDate = dr["test_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["test_date"]),
                                                                        }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetPerformanceDetailsOutModel>>(message, dtoGetPerformanceDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetScheduledPerformanceDetails
        public Tuple<string, IEnumerable<DtoGetScheduledPerformanceDetailsOutModel>> GetScheduledPerformanceDetails(DtoGetScheduledPerformanceDetailsInModel dtoGetScheduledPerformanceDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetScheduledPerformanceDetailsOutModel> dtoGetScheduledPerformanceDetailsOutModel = new Collection<DtoGetScheduledPerformanceDetailsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetScheduledPerformanceDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetScheduledPerformanceDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SCH_PERFORMANCE_DTLS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetScheduledPerformanceDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_COND_TEST_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetScheduledPerformanceDetailsInModel.CondTestID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_TEST_SCH_HDR_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetScheduledPerformanceDetailsInModel.SchHdrID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SCH_DATE", OracleDbType.Date).Value = Convert.ToDateTime(dtoGetScheduledPerformanceDetailsInModel.ActivityDate);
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
                                    dtoGetScheduledPerformanceDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                 select new DtoGetScheduledPerformanceDetailsOutModel()
                                                                                 {
                                                                                     SchName = dr["sch_name"].ToString(),
                                                                                     TestDesc = dr["cond_test_desc"].ToString(),
                                                                                     TestDate = Convert.ToDateTime(dr["sch_date"]),
                                                                                     CampDesc = dr["camp_desc"].ToString(),
                                                                                     Attempts = Convert.ToInt64(dr["attempts"].ToString()),
                                                                                     ConsecutiveFlag = dr["consecutive_flag"].ToString(),
                                                                                 }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetScheduledPerformanceDetailsOutModel>>(message, dtoGetScheduledPerformanceDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetScheduledPerformanceDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetPerformanceAttemptsDetails
        public Tuple<string, IEnumerable<DtoGetPerformanceAttemptsDetailsOutModel>> GetPerformanceAttemptsDetails(DtoGetPerformanceAttemptsDetailsInModel dtoGetPerformanceAttemptsDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetPerformanceAttemptsDetailsOutModel> dtoGetPerformanceAttemptsDetailsOutModel = new Collection<DtoGetPerformanceAttemptsDetailsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetPerformanceAttemptsDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetPerformanceAttemptsDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PERFORMANCE_ATTEMPTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetPerformanceAttemptsDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_COND_TEST_ID", OracleDbType.Varchar2).Value = dtoGetPerformanceAttemptsDetailsInModel.CondTestID == "" ? null : aesEncrypt.ToDec(dtoGetPerformanceAttemptsDetailsInModel.CondTestID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_TEST_DATE", OracleDbType.Date).Value = dtoGetPerformanceAttemptsDetailsInModel.TestDate == null ? null : Convert.ToDateTime(dtoGetPerformanceAttemptsDetailsInModel.TestDate);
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
                                    dtoGetPerformanceAttemptsDetailsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                select new DtoGetPerformanceAttemptsDetailsOutModel()
                                                                                {
                                                                                    TestCode = dr["test_code"].ToString(),
                                                                                    CondTestID = dr["cond_test_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["cond_test_id"].ToString()),
                                                                                    DisplayDesc = dr["display_desc"].ToString(),
                                                                                    ResultFormatUOM = dr["result_format_uom"].ToString(),
                                                                                    UOM = dr["uom"].ToString(),
                                                                                    WeightUOM = dr["weight_uom"].ToString(),
                                                                                    HeightUOM = dr["height_uom"].ToString(),
                                                                                    WingspansUOM = dr["ws_uom"].ToString(),
                                                                                    NumberOfAttempts = dr["no_of_attempts"] == DBNull.Value ? null : Convert.ToInt64(dr["no_of_attempts"].ToString()),
                                                                                    AttemptNum = dr["attempt_num"] == DBNull.Value ? null : Convert.ToInt64(dr["attempt_num"].ToString()),
                                                                                    ResultValue = dr["result_value"].ToString(),
                                                                                    Height = dr["height"].ToString(),
                                                                                    Weight = dr["weight"].ToString(),
                                                                                    Wingspan = dr["wingspan"].ToString(),
                                                                                    ReachValue = dr["reach_value"].ToString(),
                                                                                    TouchValue = dr["touch_value"].ToString(),
                                                                                    SpinebaseBeginValue = dr["spinebase_begin_value"].ToString(),
                                                                                    SpinebaseEndValue = dr["spinebase_end_value"].ToString(),
                                                                                    SpinebaseDistance = dr["spinebase_distance"].ToString(),
                                                                                    BestScore = dr["best_score"].ToString(),
                                                                                    GraphExistsFlag = dr["graph_exists_flag"].ToString(),
                                                                                    TestDtlId = dr["test_result_dtl_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["test_result_dtl_id"].ToString()),
                                                                                    NumberOfReps = dr["no_of_reps"] == DBNull.Value ? null : Convert.ToInt64(dr["no_of_reps"].ToString()),
                                                                                    IntensityWeightLbs = dr["intensity_wgt_lbs"] == DBNull.Value ? null : Convert.ToDecimal(dr["intensity_wgt_lbs"].ToString()),
                                                                                    IntensityWeightKgs = dr["intensity_wgt_kgs"] == DBNull.Value ? null : Convert.ToDecimal(dr["intensity_wgt_kgs"].ToString()),
                                                                                    VideoAttId = dr["vid_att_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["vid_att_id"].ToString()),
                                                                                    WeightKgs = dr["wgt_kgs"] == DBNull.Value ? null : dr["wgt_kgs"].ToString(),
                                                                                    WeightLbs = dr["wgt_lbs"] == DBNull.Value ? null : dr["wgt_lbs"].ToString(),
                                                                                    ProAgility10 = dr["proagility_10"].ToString(),
                                                                                    ProAgility20 = dr["proagility_20"].ToString(),
                                                                                    ProAgilityTotal = dr["proagility_total"].ToString()
                                                                                }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetPerformanceAttemptsDetailsOutModel>>(message, dtoGetPerformanceAttemptsDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceAttemptsDetailsInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetPerformanceGraphDetails
        public Tuple<string, IEnumerable<DtoGetPerformanceGraphDetailsOutModel>> GetPerformanceGraphDetails(DtoGetPerformanceGraphDetailsInModel dtoGetPerformanceGraphDetailsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetPerformanceGraphDetailsOutModel> dtoGetPerformanceGraphDetailsOutModels = new Collection<DtoGetPerformanceGraphDetailsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetPerformanceGraphDetailsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetPerformanceGraphDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PERFORMANCE_GRAPH_DTLS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetPerformanceGraphDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TEST_RESULT_DTL_ID", OracleDbType.Varchar2).Value = dtoGetPerformanceGraphDetailsInModel.TestDtlId == "" ? null : aesEncrypt.ToDec(dtoGetPerformanceGraphDetailsInModel.TestDtlId.ToString());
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
                                    dtoGetPerformanceGraphDetailsOutModels = (from DataRow dr in oracleDB.dt.Rows
                                                                              select new DtoGetPerformanceGraphDetailsOutModel()
                                                                              {
                                                                                  Time = dr["time"].ToString(),
                                                                                  Distance = dr["distance"].ToString(),
                                                                                  Acceleration = dr["acceleration"].ToString(),
                                                                                  MaximumDistance = dr["max_distance"].ToString(),
                                                                                  MaximumAcceleration = dr["max_accleration"].ToString(),
                                                                                  AccCalibUOM = dr["uom"].ToString()
                                                                              }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetPerformanceGraphDetailsOutModel>>(message, dtoGetPerformanceGraphDetailsOutModels);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPerformanceGraphDetailsInModel.Token);
                return null;
            }
        }

        #endregion

    }
}
