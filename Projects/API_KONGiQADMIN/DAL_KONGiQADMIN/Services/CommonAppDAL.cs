/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                         09-Apr-2025              		    Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Data;
using DAL_KONGiQADMIN.Models;
using System.Drawing;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Extension;
using DAL_KONGiQADMIN.AES_Services;
using System.Drawing.Imaging;
using System.Collections.ObjectModel;
using Oracle.ManagedDataAccess.Client;
using DAL_KONGiQADMIN.OracleConnectionServices;
using System.Reflection;
using Oracle.ManagedDataAccess.Types;

namespace DAL_KONGiQADMIN.Services
{
    public class CommonAppDAL
    {
        public Tuple<string, IEnumerable<DtoGetGroupsOutModel>> GetGroups(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetGroupsOutModel> dtoGetGroupsOutModel = new Collection<DtoGetGroupsOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_APP_GROUPS, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetGroupsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetGroupsOutModel()
                                                            {
                                                                //GrpID = dr["grp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["grp_id"].ToString()),
                                                                GrpID = dr["grp_id"].ToString(),
                                                                GrpNum = dr["grp_num"].ToString(),
                                                                Name = dr["name"].ToString(),
                                                            }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetGroupsOutModel>>(message, dtoGetGroupsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public string GetGroupLogo(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string attID = "", message;
                string imageData = "";
                byte[] ExportFile = null;
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_APP_GROUP_LOGO, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    attID = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                }

                if (attID != "null" && attID != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.DOWNLOAD_BYTE_ATTACHMENT, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoBaseInModel.Token;
                        oracle.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = attID;
                        oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                        if (message == "SUCCESS")
                        {
                            Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                            AttachmentByte attachmentByte = new AttachmentByte();
                            ExportFile = attachmentByte.BufferedStream(streamFile);
                            if (ExportFile != null)
                            {
                                System.IO.MemoryStream stream = new System.IO.MemoryStream(ExportFile, true);
                                stream.Write(ExportFile, 0, ExportFile.Length);

                                // Create a bitmap from the stream
                                Bitmap bmp = new Bitmap(stream);

                                Size new_size = new Size();
                                var outputWidthSize = 150;
                                var outputHeightSize = 150;
                                double heightCnt;

                                if (bmp.Height > 150)
                                {
                                    heightCnt = bmp.Height / (double)150;
                                    new_size.Height = outputHeightSize;
                                    new_size.Width = (int)(bmp.Width / heightCnt);
                                }
                                else
                                {
                                    new_size.Height = bmp.Height;
                                    new_size.Width = bmp.Width;
                                }

                                Bitmap bmNewImage = new Bitmap((Bitmap)System.Drawing.Image.FromStream(stream, true, false));
                                Bitmap bnDispImage = new Bitmap(bmNewImage.GetThumbnailImage(new_size.Width, new_size.Height, null, IntPtr.Zero));
                                using (MemoryStream mStream = new MemoryStream())
                                {
                                    bnDispImage.Save(mStream, ImageFormat.Png);
                                    byte[] data = mStream.ToArray();
                                    imageData = Convert.ToBase64String(data);
                                    bnDispImage.Dispose();
                                    bmNewImage.Dispose();
                                    stream.Dispose();
                                    stream.Close();
                                    mStream.Dispose();
                                    mStream.Close();
                                }
                            }
                        }
                    }
                }
                return imageData;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public string SetGroup(DtoSetGroupInModel dtoSetGroupInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetGroupInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetGroupInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_APP_GROUP, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetGroupInModel.Token;
                            //oracleDB.oraCmd.Parameters.Add("P_GRP_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoSetGroupInModel.GrpID);
                            oracleDB.oraCmd.Parameters.Add("P_GRP_ID", OracleDbType.Varchar2).Value = dtoSetGroupInModel.GrpID;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetGroupInModel.Token);
                return null;
            }
        }
        public Tuple<string, string> GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetSessionValueInModel.Token);
                string message = "";
                string sessionValue = "";
                using (OracleDB OracleDB = new OracleDB())
                {
                    OracleDB.oraCmd = new OracleCommand(Procedures.GET_SESSION_VAL_APP, OracleDB.oraCon);
                    OracleDB.oraCmd.BindByName = true;
                    OracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    OracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.Token;
                    OracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.SessionName;
                    OracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.CommandTimeout = 0;
                    OracleDB.oraAdp = new OracleDataAdapter(OracleDB.oraCmd);
                    OracleDB.oraAdp.Fill(OracleDB.dt);
                    message = OracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (message == "SUCCESS")
                    {
                        if (OracleDB.dt.Rows.Count > 0)
                        {
                            sessionValue = OracleDB.dt.Rows[0]["session_value"].ToString();
                        }
                    }
                }
                return new Tuple<string, string>(message, sessionValue);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }
        public Tuple<string, string> GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetSessionValueInModel.Token);
                string message = "";
                string sessionValue = "";
                using (OracleDB OracleDB = new OracleDB())
                {
                    OracleDB.oraCmd = new OracleCommand(Procedures.GET_SESSION_VAL_APP, OracleDB.oraCon);
                    OracleDB.oraCmd.BindByName = true;
                    OracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    OracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.Token;
                    OracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.SessionName;
                    OracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.CommandTimeout = 0;
                    OracleDB.oraAdp = new OracleDataAdapter(OracleDB.oraCmd);
                    OracleDB.oraAdp.Fill(OracleDB.dt);
                    message = OracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (message == "SUCCESS")
                    {
                        if (OracleDB.dt.Rows.Count > 0)
                        {
                            //sessionValue = OracleDB.dt.Rows[0]["session_value"].ToString();
                            AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetSessionValueInModel.Token);
                            sessionValue = aesEncrypt.ToEnc(OracleDB.dt.Rows[0]["session_value"].ToString());
                        }
                    }
                }
                return new Tuple<string, string>(message, sessionValue);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }
        public string SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.SessionName;
                    oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.SessionValue;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }
        public string SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetSessionValueInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetSessionValueInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.SessionName;
                            oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoSetSessionValueInModel.SessionValue);
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }
        public Tuple<string, IEnumerable<DtoGetSportsOutModel>> GetSports(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetSportsOutModel> dtoGetSportsOutModel = new Collection<DtoGetSportsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STU_SPORTS, oracleDB.oraCon);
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
                                    dtoGetSportsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetSportsOutModel()
                                                            {
                                                                SportID = dr["sport_id"] == DBNull.Value ? null : aesObj.ToEnc(dr["sport_id"].ToString()),
                                                                SportDsc = dr["description"].ToString(),
                                                                CssClass = dr["css_class"].ToString(),
                                                            }).ToList();

                                }
                            }

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSportsOutModel>>(message, dtoGetSportsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }

        }
        public Tuple<string, IEnumerable<DtoGetStuClassOutModel>> GetStuClass(DtoGetStuClassInModel dtoGetStuClassInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetStuClassInModel.Token);
                ICollection<DtoGetStuClassOutModel> dtoGetStuClassOutModel = new Collection<DtoGetStuClassOutModel>();
                string message = "";
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetStuClassInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STU_CLASS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStuClassInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Int64).Value = dtoGetStuClassInModel.StuID == "" ? null : aesEncrypt.ToDec(dtoGetStuClassInModel.StuID);
                            oracleDB.oraCmd.Parameters.Add("P_CLASS_TYPE", OracleDbType.Varchar2).Value = dtoGetStuClassInModel.ClassType;
                            oracleDB.oraCmd.Parameters.Add("P_STU_CLASS_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetStuClassOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                              select new DtoGetStuClassOutModel()
                                                              {
                                                                  StuClassID = dr["stu_class_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_class_id"].ToString()),
                                                                  ClassDsc = dr["description"].ToString(),
                                                              }).ToList();

                                }
                            }

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStuClassOutModel>>(message, dtoGetStuClassOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuClassInModel.Token);
                return null;
            }

        }
        public string SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetSessionValueInModel.Token);
                string message = "";
                bool isValid = true;
                if (encryptKey != "")
                {

                    foreach (var det in dtoSetSessionValueInModel.dtoSetSessionValueInModel)
                    {
                        if (det.SessionName != "employee_name" && det.SessionName != "Incident_type" && det.SessionName != "EmpListStatus" && det.SessionName != "stu_name")
                        {

                            using (OracleDB oracleDB = new OracleDB())
                            {
                                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetSessionValueInModel.Token))
                                {
                                    oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                                    oracleDB.oraCmd.BindByName = true;
                                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                                    oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = det.SessionName;
                                    oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = (String.IsNullOrEmpty(det.SessionValue) ? null : aesEncrypt.ToDec(det.SessionValue));
                                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                    oracleDB.oraCmd.CommandTimeout = 0;
                                    oracleDB.oraCmd.ExecuteNonQuery();
                                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                }
                            }
                        }
                        else
                        {
                            using (OracleDB oracleDB = new OracleDB())
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = det.SessionName;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = det.SessionValue;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraCmd.ExecuteNonQuery();
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            }
                        }

                        if (message != "SUCCESS")
                        {
                            isValid = false;
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }

                if (isValid)
                {
                    return "SUCCESS";
                }
                return "FAILED";
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }
        public string SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetSessionValueForListInModel.Token);
                string message = "";
                bool isValid = true;
                if (encryptKey != "")
                {
                    foreach (var dtoSetSessionValuesListInModel in dtoSetSessionValueForListInModel.dtoSetSessionValuesListInModel)
                    {
                        using (OracleDB oracleDB = new OracleDB())
                        {
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetSessionValueForListInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueForListInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoSetSessionValuesListInModel.SessionName;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = ((dtoSetSessionValuesListInModel.Decrypt == "Y") ? aesEncrypt.ToDec(dtoSetSessionValuesListInModel.SessionValue) : dtoSetSessionValuesListInModel.SessionValue);
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraCmd.ExecuteNonQuery();
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            }
                        }

                        if (message != "SUCCESS")
                        {
                            isValid = false;
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }
                if (isValid)
                {
                    return "SUCCESS";
                }
                return "FAILED";
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueForListInModel.Token);
                return null;
            }
        }

    }
}
