/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             21-Apr-2025                         Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.AES_Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.OracleConnectionServices;
using DAL_KONGiQADMIN.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQADMIN.Services
{
    public class SendScheduleDAL
    {
        #region GetTimeZone
        public Tuple<string, DtoGetTimeZonesOutModel> GetTimeZone(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                DtoGetTimeZonesOutModel dtoGetTimeZonesOutModel = new DtoGetTimeZonesOutModel();

                ICollection<DtoGetTimeZoneOutModel> dtoGetTimeZoneOutModel = new Collection<DtoGetTimeZoneOutModel>();
                DtoGetGrpTimeZoneOutModel dtoGetGrpTimeZoneOutModel = new DtoGetGrpTimeZoneOutModel();

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_TIME_ZONE, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TIME_ZONE_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_GRP_TIME_ZONE_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {

                                    if (oracleDB.ds.Tables[0].Rows.Count > 0)
                                    {
                                        dtoGetTimeZoneOutModel = (from DataRow dr in oracleDB.ds.Tables[0].Rows
                                                                  select new DtoGetTimeZoneOutModel()
                                                                  {
                                                                      WrkTimeZoneID = dr["wrk_time_zone_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wrk_time_zone_id"].ToString()),
                                                                      WrkTimeZoneCode = dr["wrk_time_zone_code"] == DBNull.Value ? null : dr["wrk_time_zone_code"].ToString(),
                                                                      WrkTimeDesc = dr["wrk_time_desc"] == DBNull.Value ? null : dr["wrk_time_desc"].ToString()

                                                                  }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        dtoGetGrpTimeZoneOutModel.WrkTimeZoneID = oracleDB.ds.Tables[1].Rows[0]["wrk_time_zone_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.ds.Tables[1].Rows[0]["wrk_time_zone_id"].ToString());

                                    }
                                }
                            }
                        }
                    }
                }
                dtoGetTimeZonesOutModel.dtoGetTimeZoneOutModel = dtoGetTimeZoneOutModel.ToList();
                dtoGetTimeZonesOutModel.dtoGetGrpTimeZoneOutModel = dtoGetGrpTimeZoneOutModel;

                return new Tuple<string, DtoGetTimeZonesOutModel>(message, dtoGetTimeZonesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetAlertTimeZone Start

        public Tuple<string, DtoGetAlertTimeZoneOutModel> GetAlertTimeZone(DtoGetAlertTimeZoneInModel dtoGetAlertTimeZoneInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                DtoGetAlertTimeZoneOutModel dtoGetAlertTimeZoneOutModel = new DtoGetAlertTimeZoneOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetAlertTimeZoneInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetAlertTimeZoneInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ALERT_TIME_ZONE, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetAlertTimeZoneInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_WRK_TIME_ZONE_ID", OracleDbType.Int64).Value = dtoGetAlertTimeZoneInModel.WrkTimeZoneID == null ? null : aesEncrypt.ToDec(dtoGetAlertTimeZoneInModel.WrkTimeZoneID);
                            oracleDB.oraCmd.Parameters.Add("P_SCHEDULED_DATE", OracleDbType.Date).Value = dtoGetAlertTimeZoneInModel.ScheduledDate == null ? null : Convert.ToDateTime(dtoGetAlertTimeZoneInModel.ScheduledDate);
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
                                    dtoGetAlertTimeZoneOutModel.PastApptTimeFlag = oracleDB.dt.Rows[0]["past_appt_time_flag"].ToString();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetAlertTimeZoneOutModel>(message, dtoGetAlertTimeZoneOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAlertTimeZoneInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetAdminContextInformation
        public Tuple<string, IEnumerable<DtoGetAdminContextInformationOutModel>> GetAdminContextInformation(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetAdminContextInformationOutModel> dtoGetAdminContextInformationOutModel = new Collection<DtoGetAdminContextInformationOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADMIN_CONTEXT_INFORMATION, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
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
                                    dtoGetAdminContextInformationOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                             select new DtoGetAdminContextInformationOutModel()
                                                                             {
                                                                                 TeamEventContID = dr["team_event_cont_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["team_event_cont_id"].ToString()),
                                                                                 ContextCode = dr["context_code"].ToString(),
                                                                                 TeamEventeDesc = dr["team_event_desc"].ToString(),
                                                                             }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAdminContextInformationOutModel>>(message, dtoGetAdminContextInformationOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetStudentRecipients
        public Tuple<string, IEnumerable<DtoGetStudentRecipientsOutmodel>>? GetStudentRecipients(DtoGetStudentRecipientsInmodel dtoGetStudentRecipientsInModel)
        {
            try
            {
                string encKey = "";
                string pmsg = "";
                List<int> SportIDList = new List<int>();
                List<int> StuClassIDList = new List<int>();
                List<int> StrengthTrainGroupIDList = new List<int>();
                List<int> TeamEventGroupIDList = new List<int>();
                List<int> CampIDList = new List<int>();
                int[] vals = { 0 };
                int[] SportIDarray;
                int[] StuClassIDarray;
                int[] StrengthTrainGroupIDarray;
                int[] TeamEventGroupIDarray;
                int[] CampIDarray;
                DateTime? BOD;
                ICollection<DtoGetStudentRecipientsOutmodel>? dtoGetStudentRecipientsOutmodel = new Collection<DtoGetStudentRecipientsOutmodel>();
                encKey = AESEncrypt.getEncryptKey(dtoGetStudentRecipientsInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetStudentRecipientsInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoGetStudentRecipientsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetStudentRecipientsInModel.Token))
                            {

                                if (dtoGetStudentRecipientsInModel.SportID != null)
                                {
                                    dtoGetStudentRecipientsInModel.SportID.ForEach(d =>
                                    {
                                        SportIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                SportIDarray = SportIDList.Count == 0 ? vals : SportIDList.ToArray();
                                if (dtoGetStudentRecipientsInModel.StuClassID != null)
                                {
                                    dtoGetStudentRecipientsInModel.StuClassID.ForEach(d =>
                                    {
                                        StuClassIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                StuClassIDarray = StuClassIDList.Count == 0 ? vals : StuClassIDList.ToArray();
                                if (dtoGetStudentRecipientsInModel.StrengthTrainGroupID != null)
                                {
                                    dtoGetStudentRecipientsInModel.StrengthTrainGroupID.ForEach(d =>
                                    {
                                        StrengthTrainGroupIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                StrengthTrainGroupIDarray = StrengthTrainGroupIDList.Count == 0 ? vals : StrengthTrainGroupIDList.ToArray();
                                if (dtoGetStudentRecipientsInModel.TeamEventGroupID != null)
                                {
                                    dtoGetStudentRecipientsInModel.TeamEventGroupID.ForEach(d =>
                                    {
                                        TeamEventGroupIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                TeamEventGroupIDarray = TeamEventGroupIDList.Count == 0 ? vals : TeamEventGroupIDList.ToArray();
                                if (dtoGetStudentRecipientsInModel.CampID != null)
                                {
                                    dtoGetStudentRecipientsInModel.CampID.ForEach(d =>
                                    {
                                        CampIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                CampIDarray = CampIDList.Count == 0 ? vals : CampIDList.ToArray();
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_STUDENT_RECIPIENTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStudentRecipientsInModel.Token;
                                OracleParameter addSportIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_SPORT_ID_LIST",
                                    Size = SportIDarray.ToArray().Count(),
                                    Value = SportIDarray.ToArray()
                                };
                                OracleParameter addStuClassIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_STU_CLASS_ID_LIST",
                                    Size = StuClassIDarray.ToArray().Count(),
                                    Value = StuClassIDarray.ToArray()
                                };
                                OracleParameter addStrengthTrainGroupIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_STR_TRA_GRP_ID_LIST",
                                    Size = StrengthTrainGroupIDarray.ToArray().Count(),
                                    Value = StrengthTrainGroupIDarray.ToArray()
                                };
                                OracleParameter addTeamEventGroupIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_TEAM_EVENT_GRP_ID_LIST",
                                    Size = TeamEventGroupIDarray.ToArray().Count(),
                                    Value = TeamEventGroupIDarray.ToArray()
                                };
                                OracleParameter addCampIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_CAMP_ID_LIST",
                                    Size = CampIDarray.ToArray().Count(),
                                    Value = CampIDarray.ToArray()
                                };
                                oracleDB.oraCmd.Parameters.Add(addSportIDList);
                                oracleDB.oraCmd.Parameters.Add(addStuClassIDList);
                                oracleDB.oraCmd.Parameters.Add(addStrengthTrainGroupIDList);
                                oracleDB.oraCmd.Parameters.Add(addTeamEventGroupIDList);
                                oracleDB.oraCmd.Parameters.Add(addCampIDList);
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                if (pmsg == "SUCCESS")
                                {
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        dtoGetStudentRecipientsOutmodel = (from DataRow dr in oracleDB.dt.Rows
                                                                           select new DtoGetStudentRecipientsOutmodel()
                                                                           {
                                                                               RecpName = dr["recp_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["recp_name"].ToString()),
                                                                               LastName = dr["last_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["last_name"].ToString()),
                                                                               FirstName = dr["first_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["first_name"].ToString()),
                                                                               StudentID = dr["student_id"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_id"].ToString()),
                                                                               BirthDate = dr["birth_date"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["birth_date"].ToString()),
                                                                               Email = dr["email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["email"].ToString()),
                                                                               CellPhone = dr["cell_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["cell_phone"].ToString()),
                                                                               PtyID = dr["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["pty_id"].ToString()),
                                                                               SportID = dr["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_id"].ToString()),
                                                                               Sport = dr["sport"] == DBNull.Value ? null : dr["sport"].ToString()
                                                                           }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStudentRecipientsOutmodel>>(pmsg, dtoGetStudentRecipientsOutmodel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStudentRecipientsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetSelectRecipients
        public Tuple<string, DtoGetSelectRecipientsOutModel>? GetSelectRecipients(DtoGetSelectRecipientsInModel dtoGetSelectRecipientsInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetSelectRecipientsInModel.Token);
                string message = "";
                List<int> TeamEventContIDList = new List<int>();
                int[] vals = { 0 };
                int[] TeamEventContIDarray;
                DateTime? BOD;
                DtoGetSelectRecipientsOutModel dtoGetSelectRecipientsOutModel = new DtoGetSelectRecipientsOutModel();

                ICollection<DtoGetSportOutModel> dtoGetSportOutModel = new Collection<DtoGetSportOutModel>();
                ICollection<DtoGetOwnerOutModel> dtoGetOwnerOutModel = new Collection<DtoGetOwnerOutModel>();
                ICollection<DtoGetRoleOutModel> dtoGetRoleOutModel = new Collection<DtoGetRoleOutModel>();
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetSelectRecipientsInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetSelectRecipientsInModel.Token))
                        {
                            if (dtoGetSelectRecipientsInModel.TeamEventContID != null)
                            {
                                dtoGetSelectRecipientsInModel.TeamEventContID.ForEach(d =>
                                {
                                    TeamEventContIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                });
                            }
                            TeamEventContIDarray = TeamEventContIDList.Count == 0 ? vals : TeamEventContIDList.ToArray();
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SELECT_RECIPIENTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSelectRecipientsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Varchar2).Value = dtoGetSelectRecipientsInModel.MsgTxnID == null ? null : aesEncrypt.ToDec(dtoGetSelectRecipientsInModel.MsgTxnID.ToString());
                            OracleParameter addTeamEventContIDList = new OracleParameter
                            {
                                CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                Direction = ParameterDirection.Input,
                                ParameterName = "P_TEAM_EVENT_CONT_ID_LIST",
                                Size = TeamEventContIDarray.ToArray().Count(),
                                Value = TeamEventContIDarray.ToArray()
                            };
                            oracleDB.oraCmd.Parameters.Add(addTeamEventContIDList);
                            oracleDB.oraCmd.Parameters.Add("P_SPORT_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OWNER_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_ROLE_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {
                                    using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetSelectRecipientsInModel.Token);
                                    if (oracleDB.ds.Tables[0].Rows.Count > 0)
                                    {
                                        dtoGetSportOutModel = (from DataRow dr in oracleDB.ds.Tables[0].Rows
                                                               select new DtoGetSportOutModel()
                                                               {
                                                                   SportID = dr["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_id"].ToString()),
                                                                   StuSportDesc = dr["stu_sport_desc"] == DBNull.Value ? null : dr["stu_sport_desc"].ToString(),

                                                               }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        dtoGetOwnerOutModel = (from DataRow dr in oracleDB.ds.Tables[1].Rows
                                                               select new DtoGetOwnerOutModel()
                                                               {
                                                                   PortUserID = dr["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["port_user_id"].ToString()),
                                                                   UserName = dr["username"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["username"].ToString()),
                                                                   FullName = dr["full_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["full_name"].ToString()),
                                                                   InternalUser = dr["internal_user"] == DBNull.Value ? null : dr["internal_user"].ToString(),
                                                               }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[2].Rows.Count > 0)
                                    {
                                        dtoGetRoleOutModel = (from DataRow dr in oracleDB.ds.Tables[2].Rows
                                                              select new DtoGetRoleOutModel()
                                                              {
                                                                  TeamEventContRoleID = dr["team_event_cont_role_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["team_event_cont_role_id"].ToString()),
                                                                  PortRoleDesc = dr["port_role_desc"] == DBNull.Value ? null : dr["port_role_desc"].ToString(),
                                                                  PortRole = dr["port_role"] == DBNull.Value ? null : dr["port_role"].ToString(),
                                                                  PortRoleID = dr["port_role_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["port_role_id"].ToString()),
                                                              }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                dtoGetSelectRecipientsOutModel.dtoGetSportOutModel = dtoGetSportOutModel.ToList();
                dtoGetSelectRecipientsOutModel.dtoGetOwnerOutModel = dtoGetOwnerOutModel.ToList();
                dtoGetSelectRecipientsOutModel.dtoGetRoleOutModel = dtoGetRoleOutModel.ToList();
                return new Tuple<string, DtoGetSelectRecipientsOutModel>(message, dtoGetSelectRecipientsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSelectRecipientsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetEditRecipients

        public Tuple<string, DtoGetEditRecipientsOutModel> GetEditRecipients(DtoGetEditRecipientsInModel dtoGetEditRecipientsInModel)
        {
            try
            {
                DtoGetEditRecipientsOutModel getEditRecipientsOutModel = new DtoGetEditRecipientsOutModel();
                string encryptKey = "";
                string message = null;
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetEditRecipientsInModel.Token);
                encryptKey = AESEncrypt.getEncryptKey(dtoGetEditRecipientsInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetEditRecipientsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetEditRecipientsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_EDIT_RECIPIENTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetEditRecipientsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Int64).Value = dtoGetEditRecipientsInModel.MsgTxnID == "" ? null : aesEncrypt.ToDec(dtoGetEditRecipientsInModel.MsgTxnID).ToString();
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
                                        getEditRecipientsOutModel.MsgTxnID = oracleDB.dt.Rows[0]["msg_txn_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["msg_txn_id"].ToString());
                                        getEditRecipientsOutModel.MsgDesc = oracleDB.dt.Rows[0]["msg_desc"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["msg_desc"].ToString();
                                        getEditRecipientsOutModel.SmsFlag = oracleDB.dt.Rows[0]["sms_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["sms_flag"].ToString();
                                        getEditRecipientsOutModel.EmailFlag = oracleDB.dt.Rows[0]["email_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["email_flag"].ToString();
                                        getEditRecipientsOutModel.PushNotificationFlag = oracleDB.dt.Rows[0]["push_notification_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["push_notification_flag"].ToString();
                                        getEditRecipientsOutModel.InAppFlag = oracleDB.dt.Rows[0]["in_app_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["in_app_flag"].ToString();
                                        getEditRecipientsOutModel.SelectedRecipientsFlag = oracleDB.dt.Rows[0]["selected_recipients_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["selected_recipients_flag"].ToString();
                                        getEditRecipientsOutModel.SelectedRoleRecpFlag = oracleDB.dt.Rows[0]["selected_role_recp_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["selected_role_recp_flag"].ToString();
                                        getEditRecipientsOutModel.TextMsg = oracleDB.dt.Rows[0]["text_msg"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["text_msg"].ToString();
                                        getEditRecipientsOutModel.EmailSubject = oracleDB.dt.Rows[0]["email_subject"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["email_subject"].ToString();
                                        getEditRecipientsOutModel.EmailMsg = oracleDB.dt.Rows[0]["email_msg"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["email_msg"].ToString();
                                        getEditRecipientsOutModel.PushNotificationMsg = oracleDB.dt.Rows[0]["push_notification_msg"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["push_notification_msg"].ToString();
                                        getEditRecipientsOutModel.InAppMsg = oracleDB.dt.Rows[0]["in_app_msg"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["in_app_msg"].ToString();
                                        getEditRecipientsOutModel.ScheduledDate = oracleDB.dt.Rows[0]["scheduled_date"].ToString() == null ? null : Convert.ToDateTime(oracleDB.dt.Rows[0]["scheduled_date"].ToString());
                                        getEditRecipientsOutModel.ScheduledTime = oracleDB.dt.Rows[0]["scheduled_time"].ToString() == null ? null : Convert.ToDateTime(oracleDB.dt.Rows[0]["scheduled_time"].ToString());
                                        getEditRecipientsOutModel.PortRoleName = oracleDB.dt.Rows[0]["port_role_name"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["port_role_name"].ToString();
                                        getEditRecipientsOutModel.SportName = oracleDB.dt.Rows[0]["sport_name"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["sport_name"].ToString();
                                        getEditRecipientsOutModel.StrGrpName = oracleDB.dt.Rows[0]["str_grp_name"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["str_grp_name"].ToString();
                                        getEditRecipientsOutModel.StuClassName = oracleDB.dt.Rows[0]["stu_class_name"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["stu_class_name"].ToString();
                                        getEditRecipientsOutModel.CampCode = oracleDB.dt.Rows[0]["camp_code"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["camp_code"].ToString();
                                        getEditRecipientsOutModel.CampDesc = oracleDB.dt.Rows[0]["camp_desc"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["camp_desc"].ToString();
                                        getEditRecipientsOutModel.TeamEventName = oracleDB.dt.Rows[0]["team_event_name"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["team_event_name"].ToString();
                                        getEditRecipientsOutModel.ContextCode = oracleDB.dt.Rows[0]["context_code"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["context_code"].ToString();
                                        getEditRecipientsOutModel.ID = oracleDB.dt.Rows[0]["id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["id"].ToString());
                                        getEditRecipientsOutModel.RecpID = oracleDB.dt.Rows[0]["recp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["recp_id"].ToString());
                                        getEditRecipientsOutModel.Name = oracleDB.dt.Rows[0]["name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["name"].ToString());
                                        getEditRecipientsOutModel.Email = oracleDB.dt.Rows[0]["email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["email"].ToString());
                                        getEditRecipientsOutModel.Cell = oracleDB.dt.Rows[0]["cell"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["cell"].ToString());
                                        getEditRecipientsOutModel.LastName = oracleDB.dt.Rows[0]["last_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["last_name"].ToString());
                                        getEditRecipientsOutModel.FirstName = oracleDB.dt.Rows[0]["first_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["first_name"].ToString());
                                        getEditRecipientsOutModel.StudentID = oracleDB.dt.Rows[0]["student_id"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["student_id"].ToString());
                                        getEditRecipientsOutModel.RecpSportID = oracleDB.dt.Rows[0]["recp_sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["recp_sport_id"].ToString());
                                        getEditRecipientsOutModel.RecpSportDesc = oracleDB.dt.Rows[0]["recp_sport_desc"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["recp_sport_desc"].ToString();
                                        getEditRecipientsOutModel.RoleDesc = oracleDB.dt.Rows[0]["role_desc"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["role_desc"].ToString();
                                        getEditRecipientsOutModel.ParticipantSource = oracleDB.dt.Rows[0]["participant_source"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["participant_source"].ToString();
                                        getEditRecipientsOutModel.MsgFrom = oracleDB.dt.Rows[0]["msg_from"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["msg_from"].ToString();
                                        getEditRecipientsOutModel.Status = oracleDB.dt.Rows[0]["status"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["status"].ToString();
                                        getEditRecipientsOutModel.IgnoreRecpFlag = oracleDB.dt.Rows[0]["ignore_recp_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["ignore_recp_flag"].ToString();
                                        getEditRecipientsOutModel.WrkTimeZoneID = oracleDB.dt.Rows[0]["wrk_time_zone_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(oracleDB.dt.Rows[0]["wrk_time_zone_id"].ToString());
                                        getEditRecipientsOutModel.TimeZoneDesc = oracleDB.dt.Rows[0]["time_zone_desc"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["time_zone_desc"].ToString();
                                        getEditRecipientsOutModel.AllowReplyFlag = oracleDB.dt.Rows[0]["allow_reply_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["allow_reply_flag"].ToString();
                                        getEditRecipientsOutModel.AllowAckFlag = oracleDB.dt.Rows[0]["allow_ack_flag"] == DBNull.Value ? null : oracleDB.dt.Rows[0]["allow_ack_flag"].ToString();
                                        getEditRecipientsOutModel.SenderEmail = oracleDB.dt.Rows[0]["sender_email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["sender_email"].ToString());
                                        getEditRecipientsOutModel.SenderMobileNumber = oracleDB.dt.Rows[0]["sender_mobile_number"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["sender_mobile_number"].ToString());
                                        getEditRecipientsOutModel.EditAccessesName = oracleDB.dt.Rows[0]["edit_accesses_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(oracleDB.dt.Rows[0]["edit_accesses_name"].ToString());
                                        getEditRecipientsOutModel.SportID = SportID(oracleDB.dt.Rows[0]["sport_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                        getEditRecipientsOutModel.StrGrpID = StrGrpID(oracleDB.dt.Rows[0]["str_grp_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                        getEditRecipientsOutModel.StuClassID = StuClassID(oracleDB.dt.Rows[0]["stu_class_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                        getEditRecipientsOutModel.CampID = CampID(oracleDB.dt.Rows[0]["camp_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                        getEditRecipientsOutModel.TeamGrpID = TeamGrpID(oracleDB.dt.Rows[0]["team_grp_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                        getEditRecipientsOutModel.PortRoleID = PortRoleID(oracleDB.dt.Rows[0]["port_role_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                        getEditRecipientsOutModel.TeamEventContID = TeamEventContID(oracleDB.dt.Rows[0]["team_event_cont_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                        getEditRecipientsOutModel.EditedByID = EditedByID(oracleDB.dt.Rows[0]["edited_by_id"].ToString(), encryptKey, dtoGetEditRecipientsInModel.Token);
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetEditRecipientsOutModel>(message, getEditRecipientsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEditRecipientsInModel.Token);
                return null;
            }
        }

        public List<DtoSportIDOutModel> SportID(string SportID, string encryptkey, string token)
        {
            List<DtoSportIDOutModel> dtoSportIDOutModels = new List<DtoSportIDOutModel>();
            if (SportID != "")
            {
                List<string> SportIDRow = SportID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string SportIDItems in SportIDRow)
                    {

                        DtoSportIDOutModel dtoSportIDOutModel = new DtoSportIDOutModel();
                        dtoSportIDOutModel.SportID = SportIDItems == "" ? null : aesEncrypt.ToEnc(SportIDItems.ToString());
                        dtoSportIDOutModels.Add(dtoSportIDOutModel);
                    }
            }
            return dtoSportIDOutModels;
        }

        public List<DtoStrGrpIDOutModel> StrGrpID(string StrGrpID, string encryptkey, string token)
        {
            List<DtoStrGrpIDOutModel> dtoStrGrpIDOutModels = new List<DtoStrGrpIDOutModel>();
            if (StrGrpID != "")
            {
                List<string> StrGrpIDRow = StrGrpID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string StrGrpIDItems in StrGrpIDRow)
                    {

                        DtoStrGrpIDOutModel dtoStrGrpIDOutModel = new DtoStrGrpIDOutModel();
                        dtoStrGrpIDOutModel.StrGrpID = StrGrpIDItems == "" ? null : aesEncrypt.ToEnc(StrGrpIDItems.ToString());
                        dtoStrGrpIDOutModels.Add(dtoStrGrpIDOutModel);
                    }
            }
            return dtoStrGrpIDOutModels;
        }

        public List<DtoStuClassIDOutModel> StuClassID(string StuClassID, string encryptkey, string token)
        {
            List<DtoStuClassIDOutModel> dtoStuClassIDOutModels = new List<DtoStuClassIDOutModel>();
            if (StuClassID != "")
            {
                List<string> StuClassIDRow = StuClassID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string StuClassIDItems in StuClassIDRow)
                    {

                        DtoStuClassIDOutModel dtoStuClassIDOutModel = new DtoStuClassIDOutModel();
                        dtoStuClassIDOutModel.StuClassID = StuClassIDItems == "" ? null : aesEncrypt.ToEnc(StuClassIDItems.ToString());
                        dtoStuClassIDOutModels.Add(dtoStuClassIDOutModel);
                    }
            }
            return dtoStuClassIDOutModels;
        }

        public List<DtoCampIDOutModel> CampID(string CampID, string encryptkey, string token)
        {
            List<DtoCampIDOutModel> dtoCampIDOutModels = new List<DtoCampIDOutModel>();
            if (CampID != "")
            {
                List<string> CampIDRow = CampID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string CampIDItems in CampIDRow)
                    {

                        DtoCampIDOutModel dtoCampIDOutModel = new DtoCampIDOutModel();
                        dtoCampIDOutModel.CampID = CampIDItems == "" ? null : aesEncrypt.ToEnc(CampIDItems.ToString());
                        dtoCampIDOutModels.Add(dtoCampIDOutModel);
                    }
            }
            return dtoCampIDOutModels;
        }

        public List<DtoTeamGrpIDOutModel> TeamGrpID(string TeamGrpID, string encryptkey, string token)
        {
            List<DtoTeamGrpIDOutModel> dtoTeamGrpIDOutModels = new List<DtoTeamGrpIDOutModel>();
            if (TeamGrpID != "")
            {
                List<string> TeamGrpIDRow = TeamGrpID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string TeamGrpIDItems in TeamGrpIDRow)
                    {

                        DtoTeamGrpIDOutModel dtoTeamGrpIDOutModel = new DtoTeamGrpIDOutModel();
                        dtoTeamGrpIDOutModel.TeamGrpID = TeamGrpIDItems == "" ? null : aesEncrypt.ToEnc(TeamGrpIDItems.ToString());
                        dtoTeamGrpIDOutModels.Add(dtoTeamGrpIDOutModel);
                    }
            }
            return dtoTeamGrpIDOutModels;
        }

        public List<DtoPortRoleIDOutModel> PortRoleID(string PortRoleID, string encryptkey, string token)
        {
            List<DtoPortRoleIDOutModel> dtoPortRoleIDOutModels = new List<DtoPortRoleIDOutModel>();
            if (PortRoleID != "")
            {
                List<string> PortRoleIDRow = PortRoleID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string PortRoleIDItems in PortRoleIDRow)
                    {

                        DtoPortRoleIDOutModel dtoPortRoleIDOutModel = new DtoPortRoleIDOutModel();
                        dtoPortRoleIDOutModel.PortRoleID = PortRoleIDItems == "" ? null : aesEncrypt.ToEnc(PortRoleIDItems.ToString());
                        dtoPortRoleIDOutModels.Add(dtoPortRoleIDOutModel);
                    }
            }
            return dtoPortRoleIDOutModels;
        }

        public List<DtoTeamEventContIDOutModel> TeamEventContID(string TeamEventContID, string encryptkey, string token)
        {
            List<DtoTeamEventContIDOutModel> dtoTeamEventContIDOutModels = new List<DtoTeamEventContIDOutModel>();
            if (TeamEventContID != "")
            {
                List<string> TeamEventContIDRow = TeamEventContID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string TeamEventContIDItems in TeamEventContIDRow)
                    {

                        DtoTeamEventContIDOutModel dtoTeamEventContIDOutModel = new DtoTeamEventContIDOutModel();
                        dtoTeamEventContIDOutModel.TeamEventContID = TeamEventContIDItems == "" ? null : aesEncrypt.ToEnc(TeamEventContIDItems.ToString());
                        dtoTeamEventContIDOutModels.Add(dtoTeamEventContIDOutModel);
                    }
            }
            return dtoTeamEventContIDOutModels;
        }

        public List<DtoEditedByIDOutModel> EditedByID(string EditedByID, string encryptkey, string token)
        {
            List<DtoEditedByIDOutModel> dtoEditedByIDOutModels = new List<DtoEditedByIDOutModel>();
            if (EditedByID != "")
            {
                List<string> EditedByIDRow = EditedByID.Trim().Split(",").ToList();
                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptkey, token))
                    foreach (string EditedByIDItems in EditedByIDRow)
                    {

                        DtoEditedByIDOutModel dtoEditedByIDOutModel = new DtoEditedByIDOutModel();
                        dtoEditedByIDOutModel.EditedByID = EditedByIDItems == "" ? null : aesEncrypt.ToEnc(EditedByIDItems.ToString());
                        dtoEditedByIDOutModels.Add(dtoEditedByIDOutModel);
                    }
            }
            return dtoEditedByIDOutModels;
        }

        #endregion

        #region GetPersonalRecipients
        public Tuple<string, DtoGetPersonalRecipientsOutModel>? GetPersonalRecipients(DtoGetPersonalRecipientsInModel dtoGetPersonalRecipientsInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetPersonalRecipientsInModel.Token);
                string message = "";
                DtoGetPersonalRecipientsOutModel dtoGetPersonalRecipientsOutModel = new DtoGetPersonalRecipientsOutModel();

                ICollection<DtoGetStuPersonalOutModel> dtoGetStuPersonalOutModel = new Collection<DtoGetStuPersonalOutModel>();
                ICollection<DtoGetAdminStaffPersonalOutModel> dtoGetAdminStaffPersonalOutModel = new Collection<DtoGetAdminStaffPersonalOutModel>();
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetPersonalRecipientsInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetPersonalRecipientsInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PERSONAL_RECIPIENTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetPersonalRecipientsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Int64).Value = dtoGetPersonalRecipientsInModel.MsgTxnID == "" ? null : aesEncrypt.ToDec(dtoGetPersonalRecipientsInModel.MsgTxnID).ToString();
                            oracleDB.oraCmd.Parameters.Add("P_PERSONAL_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_STAFF_PER_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {
                                    using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetPersonalRecipientsInModel.Token);
                                    if (oracleDB.ds.Tables[0].Rows.Count > 0)
                                    {
                                        dtoGetStuPersonalOutModel = (from DataRow dr in oracleDB.ds.Tables[0].Rows
                                                                     select new DtoGetStuPersonalOutModel()
                                                                     {
                                                                         RecpName = dr["recp_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["recp_name"].ToString()),
                                                                         PtyID = dr["pty_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["pty_id"].ToString()),
                                                                         SportID = dr["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_id"].ToString()),
                                                                         Sport = dr["stu_sport_desc"] == DBNull.Value ? null : dr["stu_sport_desc"].ToString(),

                                                                     }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        dtoGetAdminStaffPersonalOutModel = (from DataRow dr in oracleDB.ds.Tables[1].Rows
                                                                            select new DtoGetAdminStaffPersonalOutModel()
                                                                            {
                                                                                StaffName = dr["staff_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["staff_name"].ToString()),
                                                                                PortUserID = dr["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["port_user_id"].ToString()),
                                                                                RoleDesc = dr["user_role_desc"] == DBNull.Value ? null : dr["user_role_desc"].ToString(),
                                                                            }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                dtoGetPersonalRecipientsOutModel.dtoGetStuPersonalOutModel = dtoGetStuPersonalOutModel.ToList();
                dtoGetPersonalRecipientsOutModel.dtoGetAdminStaffPersonalOutModel = dtoGetAdminStaffPersonalOutModel.ToList();

                return new Tuple<string, DtoGetPersonalRecipientsOutModel>(message, dtoGetPersonalRecipientsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPersonalRecipientsInModel.Token);
                return null;
            }
        }
        #endregion

        #region ManageSendMessages
        public string ManageSendMessages(DtoManageSendMessagesInModel dtoManageSendMessagesInModel)
        {
            string encKey = "";
            string pmsg = "";
            List<int> PortUserIDList = new List<int>();
            List<int> SportIDList = new List<int>();
            List<int> CampIDList = new List<int>();
            List<int> StuClassIDList = new List<int>();
            List<int> StrTraGrpIDList = new List<int>();
            List<int> TeamEventGrpIDList = new List<int>();
            List<int> PortRoleIDList = new List<int>();
            List<int> TeamEventContIDList = new List<int>();
            int[] vals = { 0 };
            int[] PortUserIDarray;
            int[] SportIDarray;
            int[] CampIDarray;
            int[] StuClassIDarray;
            int[] StrTraGrpIDarray;
            int[] TeamEventGrpIDarray;
            int[] PortRoleIDarray;
            int[] TeamEventContIDarray;
            DateTime? BOD;

            try
            {
                encKey = AESEncrypt.getEncryptKey(dtoManageSendMessagesInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoManageSendMessagesInModel.Token);
                if (encKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encKey, dtoManageSendMessagesInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoManageSendMessagesInModel.Token))
                            {

                                if (dtoManageSendMessagesInModel.PortUserIDList != null)
                                {
                                    dtoManageSendMessagesInModel.PortUserIDList.ForEach(d =>
                                    {
                                        PortUserIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                PortUserIDarray = PortUserIDList.Count == 0 ? vals : PortUserIDList.ToArray();
                                if (dtoManageSendMessagesInModel.SportIDList != null)
                                {
                                    dtoManageSendMessagesInModel.SportIDList.ForEach(d =>
                                    {
                                        SportIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                SportIDarray = SportIDList.Count == 0 ? vals : SportIDList.ToArray();
                                if (dtoManageSendMessagesInModel.CampIDList != null)
                                {
                                    dtoManageSendMessagesInModel.CampIDList.ForEach(d =>
                                    {
                                        CampIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                CampIDarray = CampIDList.Count == 0 ? vals : CampIDList.ToArray();
                                if (dtoManageSendMessagesInModel.StuClassIDList != null)
                                {
                                    dtoManageSendMessagesInModel.StuClassIDList.ForEach(d =>
                                    {
                                        StuClassIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                StuClassIDarray = StuClassIDList.Count == 0 ? vals : StuClassIDList.ToArray();
                                if (dtoManageSendMessagesInModel.StrTraGrpIDList != null)
                                {
                                    dtoManageSendMessagesInModel.StrTraGrpIDList.ForEach(d =>
                                    {
                                        StrTraGrpIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                StrTraGrpIDarray = StrTraGrpIDList.Count == 0 ? vals : StrTraGrpIDList.ToArray();
                                if (dtoManageSendMessagesInModel.TeamEventGrpIDList != null)
                                {
                                    dtoManageSendMessagesInModel.TeamEventGrpIDList.ForEach(d =>
                                    {
                                        TeamEventGrpIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                TeamEventGrpIDarray = TeamEventGrpIDList.Count == 0 ? vals : TeamEventGrpIDList.ToArray();
                                if (dtoManageSendMessagesInModel.PortRoleIDList != null)
                                {
                                    dtoManageSendMessagesInModel.PortRoleIDList.ForEach(d =>
                                    {
                                        PortRoleIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                PortRoleIDarray = PortRoleIDList.Count == 0 ? vals : PortRoleIDList.ToArray();
                                if (dtoManageSendMessagesInModel.TeamEventContIDList != null)
                                {
                                    dtoManageSendMessagesInModel.TeamEventContIDList.ForEach(d =>
                                    {
                                        TeamEventContIDList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                    });
                                }
                                TeamEventContIDarray = TeamEventContIDList.Count == 0 ? vals : TeamEventContIDList.ToArray();
                                ICollection<DtoMsgTxnRecpInModels> dtoMsgTxnRecpInModels = new Collection<DtoMsgTxnRecpInModels>();
                                dtoManageSendMessagesInModel.MsgTxnRecp.ForEach(x =>
                                {
                                    dtoMsgTxnRecpInModels.Add(new DtoMsgTxnRecpInModels
                                    {
                                        PtyID = x.PtyID == null ? null : Convert.ToInt64(aesEncrypt.ToDec(x.PtyID)),
                                        PortUserID = x.PortUserID == null ? null : Convert.ToInt64(aesEncrypt.ToDec(x.PortUserID)),
                                        SportID = x.SportID == null ? null : Convert.ToInt64(aesEncrypt.ToDec(x.SportID)),
                                    });
                                });

                                oracleDB.oraCmd = new OracleCommand(Procedures.MNG_MESSAGE_TXNS, oracleDB.oraCon);
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_MSG_TXN_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.MsgTxnID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.MsgTxnID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.MsgTxnDesc;
                                oracleDB.oraCmd.Parameters.Add("P_STATUS", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.Status;
                                oracleDB.oraCmd.Parameters.Add("P_SCHEDULED_DATE", OracleDbType.Date).Value = dtoManageSendMessagesInModel.ScheduledDate == null ? null : Convert.ToDateTime(dtoManageSendMessagesInModel.ScheduledDate);
                                oracleDB.oraCmd.Parameters.Add("P_SENT_DATE", OracleDbType.Date).Value = dtoManageSendMessagesInModel.SentDate == null ? null : Convert.ToDateTime(dtoManageSendMessagesInModel.SentDate);
                                oracleDB.oraCmd.Parameters.Add("P_SELECTED_RECIPIENTS_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.SelectedRecipientsFlag == null ? null : dtoManageSendMessagesInModel.SelectedRecipientsFlag;
                                oracleDB.oraCmd.Parameters.Add("P_INTERNATIONAL_FLAG", OracleDbType.Varchar2, 1).Value = dtoManageSendMessagesInModel.InternationalFlag == null ? null : dtoManageSendMessagesInModel.InternationalFlag;
                                oracleDB.oraCmd.Parameters.Add("P_SYSTEM_FLAG", OracleDbType.Varchar2, 1).Value = dtoManageSendMessagesInModel.SystemFlag == null ? null : dtoManageSendMessagesInModel.SystemFlag;
                                oracleDB.oraCmd.Parameters.Add("P_STORE_RECIPIENT_FLAG", OracleDbType.Varchar2, 1).Value = dtoManageSendMessagesInModel.StoreRecipientFlag == null ? null : dtoManageSendMessagesInModel.StoreRecipientFlag;
                                oracleDB.oraCmd.Parameters.Add("P_APPT_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.ApptID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.ApptID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_CAMPAIGN_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.CampaignID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.CampaignID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_ADS_APPT_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.AdsApptID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.AdsApptID.ToString());
                                oracleDB.oraCmd.Parameters.Add("P_SMS_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.SmsFlag == null ? null : dtoManageSendMessagesInModel.SmsFlag;
                                oracleDB.oraCmd.Parameters.Add("P_TEXT_MSG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.TextMsg == null ? null : dtoManageSendMessagesInModel.TextMsg;
                                oracleDB.oraCmd.Parameters.Add("P_EMAIL_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.EmailFlag == null ? null : dtoManageSendMessagesInModel.EmailFlag;
                                oracleDB.oraCmd.Parameters.Add("P_EMAIL_SUBJECT", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.EmailSubject == null ? null : dtoManageSendMessagesInModel.EmailSubject;
                                oracleDB.oraCmd.Parameters.Add("P_EMAIL_MSG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.EmailMsg == null ? null : dtoManageSendMessagesInModel.EmailMsg;
                                oracleDB.oraCmd.Parameters.Add("P_PUSH_NOTIFICATION_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.PushNotifiactionFlag == null ? null : dtoManageSendMessagesInModel.PushNotifiactionFlag;
                                oracleDB.oraCmd.Parameters.Add("P_PUSH_NOTIFICATION_MSG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.PushNotifiactionMsg == null ? null : dtoManageSendMessagesInModel.PushNotifiactionMsg;
                                oracleDB.oraCmd.Parameters.Add("P_IN_APP_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.InAppFlag == null ? null : dtoManageSendMessagesInModel.InAppFlag;
                                oracleDB.oraCmd.Parameters.Add("P_IN_APP_MSG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.InAppMsg == null ? null : dtoManageSendMessagesInModel.InAppMsg;
                                oracleDB.oraCmd.Parameters.Add("P_TEAM_EVENT_APPT_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.TeamEventApptID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.TeamEventApptID.ToString());
                                OracleParameter addMsgTxnRecpList = new OracleParameter
                                {
                                    ParameterName = "P_MSG_TXN_RECP",
                                    OracleDbType = OracleDbType.Object,
                                    UdtTypeName = "ecs.MSG_TXN_RECIPIENTS_TAB_TYPE",
                                    Value = dtoMsgTxnRecpInModels.ToArray()
                                };
                                OracleParameter addPortUserIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_PORT_USER_ID_LIST",
                                    Size = PortUserIDarray.ToArray().Count(),
                                    Value = PortUserIDarray.ToArray()
                                };
                                OracleParameter addSportIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_SPORT_ID_LIST",
                                    Size = SportIDarray.ToArray().Count(),
                                    Value = SportIDarray.ToArray()
                                };
                                OracleParameter addCampIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_CAMP_ID_LIST",
                                    Size = CampIDarray.ToArray().Count(),
                                    Value = CampIDarray.ToArray()
                                };
                                OracleParameter addStuClassIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_STU_CLASS_ID_LIST",
                                    Size = StuClassIDarray.ToArray().Count(),
                                    Value = StuClassIDarray.ToArray()
                                };
                                OracleParameter addStrTraGrpIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_STR_TRA_GRP_ID_LIST",
                                    Size = StrTraGrpIDarray.ToArray().Count(),
                                    Value = StrTraGrpIDarray.ToArray()
                                };
                                OracleParameter addTeamEventGrpIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_TEAM_EVENT_GRP_ID_LIST",
                                    Size = TeamEventGrpIDarray.ToArray().Count(),
                                    Value = TeamEventGrpIDarray.ToArray()
                                };
                                OracleParameter addPortRoleIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_PORT_ROLE_ID_LIST",
                                    Size = PortRoleIDarray.ToArray().Count(),
                                    Value = PortRoleIDarray.ToArray()
                                };
                                OracleParameter addTeamEventContIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_TEAM_EVENT_CONT_ID_LIST",
                                    Size = TeamEventContIDarray.ToArray().Count(),
                                    Value = TeamEventContIDarray.ToArray()
                                };
                                oracleDB.oraCmd.Parameters.Add(addMsgTxnRecpList);
                                oracleDB.oraCmd.Parameters.Add(addPortUserIDList);
                                oracleDB.oraCmd.Parameters.Add(addSportIDList);
                                oracleDB.oraCmd.Parameters.Add(addCampIDList);
                                oracleDB.oraCmd.Parameters.Add(addStuClassIDList);
                                oracleDB.oraCmd.Parameters.Add(addStrTraGrpIDList);
                                oracleDB.oraCmd.Parameters.Add(addTeamEventGrpIDList);
                                oracleDB.oraCmd.Parameters.Add("P_PARTICIPANT_SOURCE", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.ParticipantSource == null ? null : dtoManageSendMessagesInModel.ParticipantSource;
                                oracleDB.oraCmd.Parameters.Add(addPortRoleIDList);
                                oracleDB.oraCmd.Parameters.Add(addTeamEventContIDList);
                                oracleDB.oraCmd.Parameters.Add("P_IGNORE_RECP_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.IgnoreRecpFlag == null ? null : dtoManageSendMessagesInModel.IgnoreRecpFlag;
                                oracleDB.oraCmd.Parameters.Add("P_CLASS_TYPE", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.ClassType == null ? null : dtoManageSendMessagesInModel.ClassType;
                                oracleDB.oraCmd.Parameters.Add("P_MSG_FROM", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.MsgFrom == null ? null : dtoManageSendMessagesInModel.MsgFrom;
                                oracleDB.oraCmd.Parameters.Add("P_TXN_DATE", OracleDbType.Date).Value = dtoManageSendMessagesInModel.TxnDate == null ? null : Convert.ToDateTime(dtoManageSendMessagesInModel.TxnDate);
                                oracleDB.oraCmd.Parameters.Add("P_WRK_TIME_ZONE_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.WrkTimeZoneID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.WrkTimeZoneID);
                                oracleDB.oraCmd.Parameters.Add("P_TXN_TYPE", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.TxnType == null ? null : dtoManageSendMessagesInModel.TxnType;
                                oracleDB.oraCmd.Parameters.Add("P_ALLOW_REPLY_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.AllowReplyFlag == null ? null : dtoManageSendMessagesInModel.AllowReplyFlag;
                                oracleDB.oraCmd.Parameters.Add("P_ALLOW_ACK_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.AllowAckFlag == null ? null : dtoManageSendMessagesInModel.AllowAckFlag;
                                oracleDB.oraCmd.Parameters.Add("P_SENDER_EMAIL", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.SenderEmail == null ? null : dtoManageSendMessagesInModel.SenderEmail;
                                oracleDB.oraCmd.Parameters.Add("P_SENDER_MOBILE_NUMBER", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.SenderMobileNumber == null ? null : dtoManageSendMessagesInModel.SenderMobileNumber;
                                oracleDB.oraCmd.Parameters.Add("P_PARENT_MSG_TXN_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.ParentMsgTxnID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.ParentMsgTxnID);
                                oracleDB.oraCmd.Parameters.Add("P_SELECTED_ROLE_RECP_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.SelectedRoleRecpFlag == null ? null : dtoManageSendMessagesInModel.SelectedRoleRecpFlag;
                                oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.Mode;
                                oracleDB.oraCmd.Parameters.Add("P_SUR_ALERT_FOR_PTY_ID", OracleDbType.Int64).Value = dtoManageSendMessagesInModel.SurAlertForPtyID == null ? null : aesEncrypt.ToDec(dtoManageSendMessagesInModel.SurAlertForPtyID);
                                oracleDB.oraCmd.Parameters.Add("P_CORPORATE_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.CorporateFlag == null ? null : dtoManageSendMessagesInModel.CorporateFlag;
                                oracleDB.oraCmd.Parameters.Add("P_CAMP_GRP_FLAG", OracleDbType.Varchar2).Value = dtoManageSendMessagesInModel.CampGrpFlag == null ? null : dtoManageSendMessagesInModel.CampGrpFlag;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraCmd.ExecuteNonQuery();
                                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            }
                        }
                    }
                }
                return pmsg;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageSendMessagesInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetAdminAndStaffRecipients
        public Tuple<string, IEnumerable<DtoGetAdminAndStaffRecipientsOutModel>> GetAdminAndStaffRecipients(DtoGetAdminAndStaffRecipientsInModel dtoGetAdminAndStaffRecipientsInModel)
        {
            try
            {
                string encryptKey = "";
                string message = null;
                encryptKey = AESEncrypt.getEncryptKey(dtoGetAdminAndStaffRecipientsInModel.Token);
                IEnumerable<DtoGetAdminAndStaffRecipientsOutModel> dtoGetAdminAndStaffRecipientsOutModel = new Collection<DtoGetAdminAndStaffRecipientsOutModel>();
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetAdminAndStaffRecipientsInModel.Token);

                List<string> SportIDEncList = new List<string>();
                List<string> AdminIDEncList = new List<string>();
                List<int> SportIDDecList = new List<int>();
                List<int> AdminIDDecList = new List<int>();
                int[] SelectedSportIDList;
                int[] SelectedAdminIDList;

                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {

                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetAdminAndStaffRecipientsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetAdminAndStaffRecipientsInModel.Token))
                            {
                                if (dtoGetAdminAndStaffRecipientsInModel.SportIDList == null)
                                {
                                    SportIDEncList.Add(null);
                                }
                                else
                                {
                                    SportIDEncList = dtoGetAdminAndStaffRecipientsInModel.SportIDList;
                                }
                                SportIDEncList.ForEach(d =>
                                {
                                    SportIDDecList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                });
                                SelectedSportIDList = SportIDDecList.ToArray();

                                if (dtoGetAdminAndStaffRecipientsInModel.AdminIDList == null)
                                {
                                    AdminIDEncList.Add(null);
                                }
                                else
                                {
                                    AdminIDEncList = dtoGetAdminAndStaffRecipientsInModel.AdminIDList;
                                }
                                AdminIDEncList.ForEach(d =>
                                {
                                    AdminIDDecList.Add(d == null ? 0 : Convert.ToInt32(aesEncrypt.ToDec(d.ToString())));
                                });
                                SelectedAdminIDList = AdminIDDecList.ToArray();

                                OracleParameter sportIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_SPORT_ID_LIST",
                                    Size = SelectedSportIDList.ToArray().Count(),
                                    Value = SelectedSportIDList == null ? null : SelectedSportIDList.ToArray()
                                };

                                OracleParameter adminIDList = new OracleParameter
                                {
                                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                                    Direction = ParameterDirection.Input,
                                    ParameterName = "P_ADMIN_ID_LIST",
                                    Size = SelectedAdminIDList.ToArray().Count(),
                                    Value = SelectedAdminIDList == null ? null : SelectedAdminIDList.ToArray()
                                };

                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADM_STAFF_RECIPIENTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetAdminAndStaffRecipientsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add(sportIDList);
                                oracleDB.oraCmd.Parameters.Add(adminIDList);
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
                                        dtoGetAdminAndStaffRecipientsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                 select new DtoGetAdminAndStaffRecipientsOutModel()
                                                                                 {
                                                                                     PortUserID = dr["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["port_user_id"].ToString()),
                                                                                     FullName = dr["name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["name"].ToString()),
                                                                                     FirstName = dr["first_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["first_name"].ToString()),
                                                                                     LastName = dr["last_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["last_name"].ToString()),
                                                                                     StaffName = dr["staff_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["staff_name"].ToString()),
                                                                                     AdminEmail = dr["email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["email"].ToString()),
                                                                                     AdminCell = dr["cell"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["cell"].ToString()),
                                                                                     RoleDesc = dr["role_desc"] == DBNull.Value ? null : dr["role_desc"].ToString(),
                                                                                 }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAdminAndStaffRecipientsOutModel>>(message, dtoGetAdminAndStaffRecipientsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAdminAndStaffRecipientsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetSelectRecipients
        public Tuple<string, DtoGetStudentInformationOutModel>? GetStudentInformation(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                DtoGetStudentInformationOutModel dtoGetStudentInformationOutModel = new DtoGetStudentInformationOutModel();

                ICollection<DtoGetTeamEventGrpsOutModel> dtoGetTeamEventGrpsOutModel = new Collection<DtoGetTeamEventGrpsOutModel>();
                ICollection<DtoGetCampInfoOutModel> dtoGetCampInfoOutModel = new Collection<DtoGetCampInfoOutModel>();
                ICollection<DtoGetStrGroupsOutModel> dtoGetStrGroupsOutModel = new Collection<DtoGetStrGroupsOutModel>();
                ICollection<DtoGetStuClassificationsOutModel> dtoGetStuClassificationsOutModel = new Collection<DtoGetStuClassificationsOutModel>();
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {                          
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STUDENT_INFO, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TEAM_EVNT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_CAMP_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_STR_GRP_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_STU_CLASS_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {
                                    using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoBaseInModel.Token);
                                    if (oracleDB.ds.Tables[0].Rows.Count > 0)
                                    {
                                        dtoGetTeamEventGrpsOutModel = (from DataRow dr in oracleDB.ds.Tables[0].Rows
                                                               select new DtoGetTeamEventGrpsOutModel()
                                                               {
                                                                   TeamEventGrpID = dr["team_event_grp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["team_event_grp_id"].ToString()),
                                                                   TeamEventDesc = dr["team_event_desc"] == DBNull.Value ? null : dr["team_event_desc"].ToString(),

                                                               }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[1].Rows.Count > 0)
                                    {
                                        dtoGetCampInfoOutModel = (from DataRow dr in oracleDB.ds.Tables[1].Rows
                                                               select new DtoGetCampInfoOutModel()
                                                               {
                                                                   CampInfoID = dr["camp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["camp_id"].ToString()),
                                                                   CampCode = dr["camp_code"] == DBNull.Value ? null : dr["camp_code"].ToString(),
                                                                   CampInfoDesc = dr["camp_description"] == DBNull.Value ? null : dr["camp_description"].ToString(),
                                                               }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[2].Rows.Count > 0)
                                    {
                                        dtoGetStrGroupsOutModel = (from DataRow dr in oracleDB.ds.Tables[2].Rows
                                                              select new DtoGetStrGroupsOutModel()
                                                              {
                                                                  StrTrnGrpID = dr["str_tra_grp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["str_tra_grp_id"].ToString()),
                                                                  StrTrainingDesc = dr["strength_grp_desc"] == DBNull.Value ? null : dr["strength_grp_desc"].ToString(),
                                                              }).ToList();
                                    }
                                    if (oracleDB.ds.Tables[3].Rows.Count > 0)
                                    {
                                        dtoGetStuClassificationsOutModel = (from DataRow dr in oracleDB.ds.Tables[3].Rows
                                                                   select new DtoGetStuClassificationsOutModel()
                                                                   {
                                                                       StuClassID = dr["stu_class_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_class_id"].ToString()),
                                                                       StuClassDesc = dr["stu_class_desc"] == DBNull.Value ? null : dr["stu_class_desc"].ToString(),
                                                                   }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                dtoGetStudentInformationOutModel.dtoGetTeamEventGrpsOutModel = dtoGetTeamEventGrpsOutModel.ToList();
                dtoGetStudentInformationOutModel.dtoGetCampInfoOutModel = dtoGetCampInfoOutModel.ToList();
                dtoGetStudentInformationOutModel.dtoGetStrGroupsOutModel = dtoGetStrGroupsOutModel.ToList();
                dtoGetStudentInformationOutModel.dtoGetStuClassificationsOutModel = dtoGetStuClassificationsOutModel.ToList();
                return new Tuple<string, DtoGetStudentInformationOutModel>(message, dtoGetStudentInformationOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
