/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                                 26-Feb-2025                        Initial   
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQ.AES_Services;
using DAL_KONGiQ.Helpers;
using DAL_KONGiQ.Models;
using DAL_KONGiQ.OracleConnectionServices;
using DAL_KONGiQ.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KONGiQ.Services
{
    public class CalendarDAL
    {
        #region  GetCalendar
        public Tuple<string, IEnumerable<DtoGetCalendarOutModel>> GetCalendar(DtoGetCalendarInModel dtoGetCalendarInModel, string strengthColorCode, string performanceColorCode, string nutritionColorCode, string academicColorCode)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetCalendarOutModel> dtoGetCalendarOutModel = new Collection<DtoGetCalendarOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetCalendarInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetCalendarInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_CALENDAR, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetCalendarInModel.Token ;
                            oracleDB.oraCmd.Parameters.Add("P_MONTH", OracleDbType.Varchar2).Value = dtoGetCalendarInModel.Month == null ? null : dtoGetCalendarInModel.Month;
                            oracleDB.oraCmd.Parameters.Add("P_YEAR", OracleDbType.Varchar2).Value = dtoGetCalendarInModel.Year == null ? null : dtoGetCalendarInModel.Year;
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
                                    dtoGetCalendarOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                       select new DtoGetCalendarOutModel()
                                                                       {
                                                                           StuID = dr["stu_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_id"].ToString()),                                                                           
                                                                           Source = dr["sources"].ToString(),
                                                                           ActivityDate = dr["activity_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["activity_date"]),
                                                                           ColorCode = dr["source"] == "PERFORMANCE" ? performanceColorCode : dr["source"] == "STRENGTH" ? strengthColorCode : dr["source"] == "NUTRITION" ? nutritionColorCode : dr["source"] == "ACADEMIC" ? academicColorCode : dr["color_code"].ToString(),
                                                                       }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetCalendarOutModel>>(message, dtoGetCalendarOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCalendarInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetCalendarScheduleAppointments
        public Tuple<string, IEnumerable<DtoGetCalendarScheduleAppointmentsOutModel>> GetCalendarScheduleAppointments(DtoGetCalendarScheduleAppointmentsInModel dtoGetCalendarScheduleAppointmentsInModel, string strengthColorCode, string performanceColorCode, string nutritionColorCode, string academicColorCode)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetCalendarScheduleAppointmentsOutModel> dtoGetCalendarScheduleAppointmentsOutModel = new Collection<DtoGetCalendarScheduleAppointmentsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetCalendarScheduleAppointmentsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetCalendarScheduleAppointmentsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_CALENDAR_SCH_APPOINTMENT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetCalendarScheduleAppointmentsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_SCHEDULE_DATE", OracleDbType.Date).Value = dtoGetCalendarScheduleAppointmentsInModel.ScheduleDate == null ? null : Convert.ToDateTime(dtoGetCalendarScheduleAppointmentsInModel.ScheduleDate);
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
                                    dtoGetCalendarScheduleAppointmentsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                              select new DtoGetCalendarScheduleAppointmentsOutModel()
                                                              {
                                                                  SchHdrID = dr["sch_hdr_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sch_hdr_id"].ToString()),
                                                                  Source = dr["source"].ToString(),
                                                                  FromDate = dr["from_time"] == DBNull.Value ? null : Convert.ToDateTime(dr["from_time"]),
                                                                  ToDate = dr["to_time"] == DBNull.Value ? null : Convert.ToDateTime(dr["to_time"]),
                                                                  Venue = dr["venue"].ToString(),
                                                                  ToolTip = dr["tooltip"].ToString(),
                                                                  Subject = dr["subject"].ToString(),
                                                                  ColorCode = dr["source"] == "PERFORMANCE" ? performanceColorCode : dr["source"] == "STRENGTH" ? strengthColorCode : dr["source"] == "NUTRITION" ? nutritionColorCode : dr["source"] == "ACADEMIC" ? academicColorCode : dr["color_code"].ToString(),
                                                                  ScheduleName = dr["sch_name"].ToString(),
                                                              }).ToList();

                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetCalendarScheduleAppointmentsOutModel>>(message, dtoGetCalendarScheduleAppointmentsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetCalendarScheduleAppointmentsInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetEventParticipants
        public Tuple<string, IEnumerable<DtoGetEventParticipantsOutModel>> GetEventParticipants(DtoGetEventParticipantsInModel dtoGetEventParticipantsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetEventParticipantsOutModel> dtoGetEventParticipantsOutModel = new Collection<DtoGetEventParticipantsOutModel>();
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetEventParticipantsInModel.Token);
                encryptKey = AESEncrypt.getEncryptKey(dtoGetEventParticipantsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetEventParticipantsInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetEventParticipantsInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_EVENT_PARTICIPANTS, oracleDB.oraCon);
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetEventParticipantsInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_TEAM_EVENT_APPT_ID", OracleDbType.Varchar2).Value = dtoGetEventParticipantsInModel.TeamEventApptId == "" ? null : aesEncrypt.ToDec(dtoGetEventParticipantsInModel.TeamEventApptId.ToString());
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
                                        dtoGetEventParticipantsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                           select new DtoGetEventParticipantsOutModel()
                                                                           {
                                                                               Name = pIIEncryption.ToPIIEnc(dr["name"].ToString()),
                                                                           }).ToList();

                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetEventParticipantsOutModel>>(message, dtoGetEventParticipantsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEventParticipantsInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetParentCalendar
        public Tuple<string, IEnumerable<DtoGetParentCalendarOutModel>> GetParentCalendar(DtoGetParentCalendarInModel dtoGetParentCalendarInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetParentCalendarOutModel> dtoGetParentCalendarOutModel = new Collection<DtoGetParentCalendarOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetParentCalendarInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetParentCalendarInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PARENT_CALENDAR, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetParentCalendarInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MONTH", OracleDbType.Varchar2).Value = dtoGetParentCalendarInModel.Month == null ? null : dtoGetParentCalendarInModel.Month;
                            oracleDB.oraCmd.Parameters.Add("P_YEAR", OracleDbType.Varchar2).Value = dtoGetParentCalendarInModel.Year == null ? null : dtoGetParentCalendarInModel.Year;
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
                                    dtoGetParentCalendarOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                              select new DtoGetParentCalendarOutModel()
                                                              {
                                                                  ActivityDate = dr["activity_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["activity_date"]),
                                                                  TestStrength = dr["test_strength"].ToString(),
                                                             }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetParentCalendarOutModel>>(message, dtoGetParentCalendarOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetParentCalendarInModel.Token);
                return null;
            }
        }

        #endregion

        #region  GetParentCalendarAppointments
        public Tuple<string, IEnumerable<DtoGetParentCalendarAppointmentsOutModel>> GetParentCalendarAppointments(DtoGetParentCalendarAppointmentsInModel dtoGetParentCalendarAppointmentsInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetParentCalendarAppointmentsOutModel> dtoGetParentCalendarAppointmentsOutModel = new Collection<DtoGetParentCalendarAppointmentsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetParentCalendarAppointmentsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetParentCalendarAppointmentsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_PAR_CAL_APPTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetParentCalendarAppointmentsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_ACTIVITY_DATE", OracleDbType.Date).Value = dtoGetParentCalendarAppointmentsInModel.ActivityDate == null ? null : Convert.ToDateTime(dtoGetParentCalendarAppointmentsInModel.ActivityDate);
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
                                    dtoGetParentCalendarAppointmentsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                                  select new DtoGetParentCalendarAppointmentsOutModel()
                                                                                  {
                                                                                      ActivityID = dr["activity_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["activity_id"].ToString()),
                                                                                      ActivityName = dr["activity_name"].ToString() + "(" + String.Format("{0:MM-dd-yyyy hh:mm tt}", dr["from_time"]).ToString() + ")" ,
                                                                                      ActivityDate = dr["activity_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["activity_date"]),
                                                                                      TestStrength = dr["test_strength"].ToString(),
                                                                                  }).ToList();
                                }
                            }


                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetParentCalendarAppointmentsOutModel>>(message, dtoGetParentCalendarAppointmentsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetParentCalendarAppointmentsInModel.Token);
                return null;
            }
        }

        #endregion

        #region GetTeamEventDetails Start
        public Tuple<string, DtoGetTeamEventDetailsOutModel> GetTeamEventDetails(DtoGetTeamEventDetailsInModel dtoGetTeamEventDetailsInModel)
        {
            try
            {
                string encryptKey = "";
                string message = "";
                DtoGetTeamEventDetailsOutModel dtoGetTeamEventDetailsOutModel = new DtoGetTeamEventDetailsOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoGetTeamEventDetailsInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetTeamEventDetailsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_TEAM_EVENT_DETAILS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetTeamEventDetailsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TEAM_EVENT_APPT_ID", OracleDbType.Int64).Value = dtoGetTeamEventDetailsInModel.TeamEventApptID == null ? null : aesEncrypt.ToDec(dtoGetTeamEventDetailsInModel.TeamEventApptID.ToString());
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
                                    dtoGetTeamEventDetailsOutModel.Context = oracleDB.dt.Rows[0]["context"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["context"].ToString());
                                    dtoGetTeamEventDetailsOutModel.EventType = oracleDB.dt.Rows[0]["event_type"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["event_type"].ToString());
                                    dtoGetTeamEventDetailsOutModel.EventGroup = oracleDB.dt.Rows[0]["event_group"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["event_group"].ToString());
                                    dtoGetTeamEventDetailsOutModel.Notes = oracleDB.dt.Rows[0]["notes"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["notes"].ToString());
                                    dtoGetTeamEventDetailsOutModel.Attendance = oracleDB.dt.Rows[0]["attendance"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["attendance"].ToString());
                                    dtoGetTeamEventDetailsOutModel.ParticipantNotes = oracleDB.dt.Rows[0]["participant_notes"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["participant_notes"].ToString());
                                    dtoGetTeamEventDetailsOutModel.EventNotes = oracleDB.dt.Rows[0]["appt_notes"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["appt_notes"].ToString());
                                    dtoGetTeamEventDetailsOutModel.EventFromDateTime = oracleDB.dt.Rows[0]["event_from_date_time"] == DBNull.Value ? null : Convert.ToDateTime(oracleDB.dt.Rows[0]["event_from_date_time"].ToString());
                                    dtoGetTeamEventDetailsOutModel.EventToDateTime = oracleDB.dt.Rows[0]["event_to_date_time"] == DBNull.Value ? null : Convert.ToDateTime(oracleDB.dt.Rows[0]["event_to_date_time"].ToString());
                                    dtoGetTeamEventDetailsOutModel.Venue = oracleDB.dt.Rows[0]["venue"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["venue"].ToString());
                                    dtoGetTeamEventDetailsOutModel.Activity = oracleDB.dt.Rows[0]["activity"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["activity"].ToString());
                                    dtoGetTeamEventDetailsOutModel.Organizers = oracleDB.dt.Rows[0]["organizers"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["organizers"].ToString());
                                    dtoGetTeamEventDetailsOutModel.PartCount = oracleDB.dt.Rows[0]["part_count"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["part_count"].ToString());
                                    dtoGetTeamEventDetailsOutModel.SeatNo = oracleDB.dt.Rows[0]["seat_no"] == DBNull.Value ? null : (oracleDB.dt.Rows[0]["seat_no"].ToString());
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetTeamEventDetailsOutModel>(message, dtoGetTeamEventDetailsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetTeamEventDetailsInModel.Token);
                return null;
            }
        }

        #endregion
    }
}
