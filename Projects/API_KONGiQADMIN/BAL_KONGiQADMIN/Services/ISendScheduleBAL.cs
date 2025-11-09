/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Usman S                             21-Apr-2025                         Initial         
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_KONGiQADMIN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_KONGiQADMIN.Services
{
    public interface ISendScheduleBAL
    {
        Tuple<string, DtoGetTimeZonesOutModel> GetTimeZone(DtoBaseInModel dtoBaseInModel);

        Tuple<string, DtoGetAlertTimeZoneOutModel> GetAlertTimeZone(DtoGetAlertTimeZoneInModel dtoGetAlertTimeZoneInModel);

        Tuple<string, IEnumerable<DtoGetAdminContextInformationOutModel>> GetAdminContextInformation(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetStudentRecipientsOutmodel>>? GetStudentRecipients(DtoGetStudentRecipientsInmodel dtoGetStudentRecipientsInModel);

        Tuple<string, DtoGetSelectRecipientsOutModel>? GetSelectRecipients(DtoGetSelectRecipientsInModel dtoGetSelectRecipientsInModel);

        Tuple<string, DtoGetEditRecipientsOutModel> GetEditRecipients(DtoGetEditRecipientsInModel dtoGetEditRecipientsInModel);

        Tuple<string, DtoGetPersonalRecipientsOutModel>? GetPersonalRecipients(DtoGetPersonalRecipientsInModel dtoGetPersonalRecipientsInModel);

        string ManageSendMessages(DtoManageSendMessagesInModel dtoManageSendMessagesInModel);

        Tuple<string, IEnumerable<DtoGetAdminAndStaffRecipientsOutModel>> GetAdminAndStaffRecipients(DtoGetAdminAndStaffRecipientsInModel dtoGetAdminAndStaffRecipientsInModel);

        Tuple<string, DtoGetStudentInformationOutModel>? GetStudentInformation(DtoBaseInModel dtoBaseInModel);
    }
}
