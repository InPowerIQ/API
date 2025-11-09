/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             21-Apr-2025                         Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_KONGiQADMIN.Services;
using DAL_KONGiQADMIN.Helpers;
using DAL_KONGiQADMIN.Models;
using DAL_KONGiQADMIN.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BAL_KONGiQADMIN.Services
{
    public class SendScheduleBAL : ISendScheduleBAL
    {
        private SendScheduleDAL _sendScheduleDAL;

        public SendScheduleBAL()
        {
            _sendScheduleDAL = new SendScheduleDAL();
        }

        #region GetTimeZone
        public Tuple<string, DtoGetTimeZonesOutModel> GetTimeZone(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _sendScheduleDAL.GetTimeZone(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetAlertTimeZone
        public Tuple<string, DtoGetAlertTimeZoneOutModel> GetAlertTimeZone(DtoGetAlertTimeZoneInModel dtoGetAlertTimeZoneInModel)
        {
            try
            {
                return _sendScheduleDAL.GetAlertTimeZone(dtoGetAlertTimeZoneInModel);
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
                return _sendScheduleDAL.GetAdminContextInformation(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetStudentRecipients
        public Tuple<string, IEnumerable<DtoGetStudentRecipientsOutmodel>>? GetStudentRecipients(DtoGetStudentRecipientsInmodel dtoGetStudentRecipientsInmodel)
        {
            try
            {
                return _sendScheduleDAL.GetStudentRecipients(dtoGetStudentRecipientsInmodel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStudentRecipientsInmodel.Token);
                return null;
            }
        }
        #endregion

        #region GetSelectRecipients
        public Tuple<string, DtoGetSelectRecipientsOutModel>? GetSelectRecipients(DtoGetSelectRecipientsInModel dtoGetSelectRecipientsInModel)
        {
            try
            {
                return _sendScheduleDAL.GetSelectRecipients(dtoGetSelectRecipientsInModel);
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
                return _sendScheduleDAL.GetEditRecipients(dtoGetEditRecipientsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetEditRecipientsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetPersonalRecipients
        public Tuple<string, DtoGetPersonalRecipientsOutModel>? GetPersonalRecipients(DtoGetPersonalRecipientsInModel dtoGetPersonalRecipientsInModel)
        {
            try
            {
                return _sendScheduleDAL.GetPersonalRecipients(dtoGetPersonalRecipientsInModel);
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
            try
            {
                return _sendScheduleDAL.ManageSendMessages(dtoManageSendMessagesInModel);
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
                return _sendScheduleDAL.GetAdminAndStaffRecipients(dtoGetAdminAndStaffRecipientsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAdminAndStaffRecipientsInModel.Token);
                return null;
            }
        }
        #endregion

        #region GetStudentInformation
        public Tuple<string, DtoGetStudentInformationOutModel>? GetStudentInformation(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _sendScheduleDAL.GetStudentInformation(dtoBaseInModel);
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
