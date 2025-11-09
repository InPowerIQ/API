using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using Newtonsoft.Json.Linq;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_KONGiQADMIN.Services
{
    public class TreatmentDAL
    {
        #region GetInjuryIncidents
        public Tuple<string, IEnumerable<DtoGetInjuryIncidentsOutModel>> GetInjuryIncidents(DtoGetInjuryIncidentsInModel dtoGetInjuryIncidentsInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetInjuryIncidentsInModel.Token);
                ICollection<DtoGetInjuryIncidentsOutModel> getInjuryIncidentsOutModel = new Collection<DtoGetInjuryIncidentsOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetInjuryIncidentsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetInjuryIncidentsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetInjuryIncidentsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_INJURY_INCIDENTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetInjuryIncidentsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_STUDENT_ID", OracleDbType.Varchar2).Value = dtoGetInjuryIncidentsInModel.StudentID;
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                if (pmsg == "SUCCESS")
                                {
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        getInjuryIncidentsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                      select new DtoGetInjuryIncidentsOutModel()
                                                                      {
                                                                          InjIncID = dr["inj_inc_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["inj_inc_id"].ToString()),
                                                                          SportID = dr["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_id"].ToString()),
                                                                          PtyName = dr["pty_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["pty_name"].ToString()),
                                                                          InjType = dr["incident_type"] == DBNull.Value ? null : dr["incident_type"].ToString(),
                                                                          InjDate = dr["injury_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["injury_date"]),
                                                                          BodyPartID = dr["body_part_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["body_part_id"].ToString()),
                                                                          BodyAreaID = dr["body_area_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["body_area_id"].ToString()),
                                                                          PlayStatID = dr["play_stat_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["play_stat_id"].ToString()),
                                                                          BodyPart = dr["body_part"] == DBNull.Value ? null : dr["body_part"].ToString(),
                                                                          InjSide = dr["injury_side"] == DBNull.Value ? null : dr["injury_side"].ToString(),
                                                                      }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjuryIncidentsOutModel>>(pmsg, getInjuryIncidentsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjuryIncidentsInModel.Token);
                return null;
            }
        }
        #endregion GetInjuryIncidents

        #region GetTreatments
        public Tuple<string, IEnumerable<DtoGetTreatmentsOutModel>> GetTreatments(DtoGetTreatmentsInModel dtoGetTreatmentsInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetTreatmentsInModel.Token);
                ICollection<DtoGetTreatmentsOutModel> getTreatmentsOutModel = new Collection<DtoGetTreatmentsOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetTreatmentsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetTreatmentsInModel.Token))
                        {
                            using (PIIDecryption pIIDecryption = new PIIDecryption(piiKeys.apiPrivateKey, dtoGetTreatmentsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_TREATMENTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetTreatmentsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_TRMT_MOD_ID", OracleDbType.Varchar2).Value = (dtoGetTreatmentsInModel.Mode == "MANUAL") ? (dtoGetTreatmentsInModel.TrmtModID == "" ? null : aesEncrypt.ToDec(dtoGetTreatmentsInModel.TrmtModID.ToString())) : (dtoGetTreatmentsInModel.TrmtModID == "" ? null : pIIDecryption.ToPIIDec(dtoGetTreatmentsInModel.TrmtModID));
                                oracleDB.oraCmd.Parameters.Add("P_INJ_BILL_FLAG", OracleDbType.Varchar2).Value = dtoGetTreatmentsInModel.InjBillFlag;
                                oracleDB.oraCmd.Parameters.Add("P_INJURY_TYPE", OracleDbType.Varchar2).Value = dtoGetTreatmentsInModel.InjType;
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                if (pmsg == "SUCCESS")
                                {
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        getTreatmentsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                 select new DtoGetTreatmentsOutModel()
                                                                 {
                                                                     TrmtModID = dr["trmt_mod_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["trmt_mod_id"].ToString()),
                                                                     Treatment = dr["treatment"] == DBNull.Value ? null : dr["treatment"].ToString(),
                                                                     CPTCode = dr["cpt_code"] == DBNull.Value ? null : dr["cpt_code"].ToString(),
                                                                     TreatmentType = dr["treatment_type"] == DBNull.Value ? null : dr["treatment_type"].ToString(),
                                                                     UnitBased = dr["Unit_based"] == DBNull.Value ? null : dr["Unit_based"].ToString(),
                                                                     UnitCost = dr["unit_cost"] == DBNull.Value ? null : Convert.ToDecimal(dr["unit_cost"]),
                                                                     BillableFlag = dr["billable_flag"] == DBNull.Value ? null : dr["billable_flag"].ToString(),
                                                                 }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetTreatmentsOutModel>>(pmsg, getTreatmentsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTreatmentsInModel.Token);
                return null;
            }
        }

        #endregion GetTreatments

        #region GetAthleticTrainers
        public Tuple<string, IEnumerable<DtoGetAthleticTrainersOutModel>> GetAthleticTrainers(DtoGetAthleticTrainersInModel dtoGetAthleticTrainersInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetAthleticTrainersInModel.Token);
                ICollection<DtoGetAthleticTrainersOutModel> getAthleticTrainersOutModel = new Collection<DtoGetAthleticTrainersOutModel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetAthleticTrainersInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetAthleticTrainersInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetAthleticTrainersInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_ATHLETIC_TRAINERS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetAthleticTrainersInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Int64).Value = dtoGetAthleticTrainersInModel.SportID == "" ? null : aesEncrypt.ToDec(dtoGetAthleticTrainersInModel.SportID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                if (pmsg == "SUCCESS")
                                {
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        getAthleticTrainersOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                       select new DtoGetAthleticTrainersOutModel()
                                                                       {
                                                                           AthTrainerID = dr["ath_trainer_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["ath_trainer_id"].ToString()),
                                                                           TrainerName = dr["trainer_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["trainer_name"].ToString()),
                                                                           PortUserID = dr["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["port_user_id"].ToString()),
                                                                       }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAthleticTrainersOutModel>>(pmsg, getAthleticTrainersOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleticTrainersInModel.Token);
                return null;
            }
        }
        #endregion

        #region MngTreatmentHdrs
        public Tuple<string, string> MngTreatmentHdrs(DtoMngTreatmentHdrsInModel dtoMngTreatmentHdrsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                string treatmentHdrID = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngTreatmentHdrsInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngTreatmentHdrsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_TRMT_HDRS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngTreatmentHdrsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoMngTreatmentHdrsInModel.Mode;
                            oracleDB.oraCmd.Parameters.Add("P_TREATMENT_DATE", OracleDbType.Varchar2).Value = dtoMngTreatmentHdrsInModel.TreatmentDate;
                            oracleDB.oraCmd.Parameters.Add("P_MISSED_FLAG", OracleDbType.Varchar2).Value = dtoMngTreatmentHdrsInModel.MissedFlag;
                            oracleDB.oraCmd.Parameters.Add("P_PENDING_FLAG", OracleDbType.Varchar2).Value = dtoMngTreatmentHdrsInModel.PendingFlag;
                            oracleDB.oraCmd.Parameters.Add("P_ATH_DOCTOR_ID_SECONDARY", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.AthDoctorIDSec == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.AthDoctorIDSec.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_ATH_DOCTOR_ID_PRIMARY", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.AthDoctorIDPri == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.AthDoctorIDPri.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_INJ_INC_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.InjIncID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.InjIncID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SPORT_LOCATION_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.SportLocID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.SportLocID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_DOC_ORDER_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.DocOrderID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.DocOrderID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.SportID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.SportID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.StuID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_ATH_TRAINER_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.AthTrainerID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.AthTrainerID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_INJURY_SIDE", OracleDbType.Varchar2).Value = dtoMngTreatmentHdrsInModel.InjSide;
                            oracleDB.oraCmd.Parameters.Add("P_BODY_PART_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.BodyPartID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.BodyPartID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_BODY_AREA_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.BodyAreaID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.BodyAreaID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_PLAY_STAT_ID", OracleDbType.Int64).Value = dtoMngTreatmentHdrsInModel.PlayStatID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.PlayStatID.ToString());
                            OracleParameter TreatHdrID = new OracleParameter("P_TREAT_HDR_ID", OracleDbType.Int64);
                            TreatHdrID.Direction = ParameterDirection.InputOutput;
                            oracleDB.oraCmd.Parameters.Add(TreatHdrID);
                            TreatHdrID.Value = dtoMngTreatmentHdrsInModel.TreatHdrID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentHdrsInModel.TreatHdrID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            treatmentHdrID = TreatHdrID.Value.ToString() == "null" ? "null" : aesEncrypt.ToEnc(TreatHdrID.Value.ToString());
                        }
                    }
                }
                return new Tuple<string, string>(message, treatmentHdrID);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngTreatmentHdrsInModel.Token);
                return null;
            }
        }
        #endregion MngTreatmentHdrs 

        #region MngTreatmentDtls
        public string MngTreatmentDtls(DtoMngTreatmentDtlsInModel dtoMngTreatmentDtlsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoMngTreatmentDtlsInModel.Token);
                encryptKey = AESEncrypt.getEncryptKey(dtoMngTreatmentDtlsInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngTreatmentDtlsInModel.Token))
                        {
                            using (PIIDecryption pIIDecryption = new PIIDecryption(piiKeys.apiPrivateKey, dtoMngTreatmentDtlsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.MNG_TRMT_DTLS, oracleDB.oraCon);
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_TREAT_HDR_ID", OracleDbType.Int64).Value = dtoMngTreatmentDtlsInModel.TreatHdrID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentDtlsInModel.TreatHdrID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_TREAT_DTL_ID", OracleDbType.Int64).Value = dtoMngTreatmentDtlsInModel.TreatDtlID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentDtlsInModel.TreatDtlID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_PROCEDURE_CODE", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.ProcCode;
                                oracleDB.oraCmd.Parameters.Add("P_MODIFIER", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.Modifier;
                                oracleDB.oraCmd.Parameters.Add("P_UNITS", OracleDbType.Int64).Value = dtoMngTreatmentDtlsInModel.Units == null ? null : Convert.ToInt64(dtoMngTreatmentDtlsInModel.Units);
                                oracleDB.oraCmd.Parameters.Add("P_TOTAL_COSTS", OracleDbType.Decimal).Value = dtoMngTreatmentDtlsInModel.TotalCosts == null ? null : Convert.ToDecimal(dtoMngTreatmentDtlsInModel.TotalCosts);
                                oracleDB.oraCmd.Parameters.Add("P_BILLABLE_FLAG", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.BillableFlag;
                                oracleDB.oraCmd.Parameters.Add("P_COMMENTS", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.Comments;
                                oracleDB.oraCmd.Parameters.Add("P_TRMT_MOD_ID", OracleDbType.Varchar2).Value = (dtoMngTreatmentDtlsInModel.SelMode == "MANUAL") ? (dtoMngTreatmentDtlsInModel.TrmtModID == "" ? null : aesEncrypt.ToDec(dtoMngTreatmentDtlsInModel.TrmtModID.ToString())) : (dtoMngTreatmentDtlsInModel.TrmtModID == "" ? null : pIIDecryption.ToPIIDec(dtoMngTreatmentDtlsInModel.TrmtModID));
                                oracleDB.oraCmd.Parameters.Add("P_SETS", OracleDbType.Int64).Value = dtoMngTreatmentDtlsInModel.Sets == null ? null : Convert.ToInt64(dtoMngTreatmentDtlsInModel.Sets);
                                oracleDB.oraCmd.Parameters.Add("P_REPETITIONS", OracleDbType.Int64).Value = dtoMngTreatmentDtlsInModel.Repetitions == null ? null : Convert.ToInt64(dtoMngTreatmentDtlsInModel.Repetitions);
                                oracleDB.oraCmd.Parameters.Add("P_RESISTANCE", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.Resistance;
                                oracleDB.oraCmd.Parameters.Add("P_UNIT_COST", OracleDbType.Decimal).Value = dtoMngTreatmentDtlsInModel.UnitCost == null ? null : Convert.ToDecimal(dtoMngTreatmentDtlsInModel.UnitCost);
                                oracleDB.oraCmd.Parameters.Add("P_UNIT_BASED_BILLING", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.UnitBasedBilling;
                                oracleDB.oraCmd.Parameters.Add("P_FROM_TIME", OracleDbType.Date).Value = dtoMngTreatmentDtlsInModel.FromTime == null ? null : Convert.ToDateTime(dtoMngTreatmentDtlsInModel.FromTime);
                                oracleDB.oraCmd.Parameters.Add("P_TO_TIME", OracleDbType.Date).Value = dtoMngTreatmentDtlsInModel.ToTime == null ? null : Convert.ToDateTime(dtoMngTreatmentDtlsInModel.ToTime);
                                oracleDB.oraCmd.Parameters.Add("P_TIMED_MINUTES", OracleDbType.Int64).Value = dtoMngTreatmentDtlsInModel.TimedMinutes == null ? null : Convert.ToInt64(dtoMngTreatmentDtlsInModel.TimedMinutes);
                                oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoMngTreatmentDtlsInModel.Mode;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.ExecuteNonQuery();
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            }
                        }
                    }
                }
                return new string(message);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoMngTreatmentDtlsInModel.Token);
                return null;
            }
        }
        #endregion MngTreatmentDtls 

        #region  GetPrevTreatmentCheckIn
        public Tuple<string, IEnumerable<DtoGetPrevTreatmentCheckInOutModel>> GetPrevTreatmentCheckIn(DtoGetPrevTreatmentCheckInModel dtoGetPrevTreatmentCheckInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetPrevTreatmentCheckInOutModel> dtoGetPrevTreatmentCheckInOutModel = new Collection<DtoGetPrevTreatmentCheckInOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetPrevTreatmentCheckInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetPrevTreatmentCheckInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PREV_TREATMENT_CHECKIN, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetPrevTreatmentCheckInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoGetPrevTreatmentCheckInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoGetPrevTreatmentCheckInModel.StuID.ToString());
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
                                    dtoGetPrevTreatmentCheckInOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                          select new DtoGetPrevTreatmentCheckInOutModel()
                                                                          {
                                                                              StuTrmtChkID = dr["stu_trmt_chk_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_trmt_chk_id"].ToString()),
                                                                              CheckInDate = dr["chk_in_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["chk_in_date"].ToString()),
                                                                              GeoLocation = dr["geo_location"].ToString(),
                                                                              GeoLocAddress = dr["geo_loc_address"].ToString()
                                                                          }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetPrevTreatmentCheckInOutModel>>(message, dtoGetPrevTreatmentCheckInOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPrevTreatmentCheckInModel.Token);
                return null;
            }
        }

        #endregion

        #region MngStuTreatmentCheckIn
        public string MngStuTreatmentCheckIn(DtoMngStuTreatmentCheckInInModel dtoMngStuTreatmentCheckInInModel, string ipAddress)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoMngStuTreatmentCheckInInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoMngStuTreatmentCheckInInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_STU_TRMT_CHECK_IN, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoMngStuTreatmentCheckInInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoMngStuTreatmentCheckInInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoMngStuTreatmentCheckInInModel.StuID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_GEO_LOCATION", OracleDbType.Varchar2).Value = dtoMngStuTreatmentCheckInInModel.GeoLoction == null ? null : dtoMngStuTreatmentCheckInInModel.GeoLoction.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_GEO_LOC_ADDRESS", OracleDbType.Varchar2).Value = dtoMngStuTreatmentCheckInInModel.GeoLoctionAddress == null ? null : dtoMngStuTreatmentCheckInInModel.GeoLoctionAddress.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_IP_ADDRESS", OracleDbType.Varchar2).Value = ipAddress;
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
                LogService.AddLog(ex, dtoMngStuTreatmentCheckInInModel.Token);
                return null;
            }

        }

        #endregion

        #region GetDecryptTreatmentID
        public Tuple<string, DtoDecryptTrmtIDOutModel> GetDecryptTreatmentID(DtoDecryptTrmtIDInModel dtoDecryptTrmtIDInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoDecryptTrmtIDInModel.Token);
                DtoDecryptTrmtIDOutModel dtoDecryptTrmtIDOutModel = new DtoDecryptTrmtIDOutModel();
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoDecryptTrmtIDInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_DEC_TRMT_ID, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDecryptTrmtIDInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_INPUT_STRING", OracleDbType.Varchar2).Value = dtoDecryptTrmtIDInModel.TrmtModifierID;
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
                                    dtoDecryptTrmtIDOutModel.TrmtModID = oracleDB.dt.Rows[0]["trmt_mod_id"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["trmt_mod_id"].ToString());
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoDecryptTrmtIDOutModel>(message, dtoDecryptTrmtIDOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDecryptTrmtIDInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
